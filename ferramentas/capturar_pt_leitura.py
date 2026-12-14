"""Snapshot limitado de PT: OpenProcess para consulta/leitura, sem ações no jogo."""
import argparse
import ctypes as c
from ctypes import wintypes as w
import hashlib
import json
import struct
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
k = c.WinDLL('kernel32', use_last_error=True)
k.OpenProcess.argtypes = [w.DWORD,w.BOOL,w.DWORD]; k.OpenProcess.restype = w.HANDLE
k.CloseHandle.argtypes = [w.HANDLE]; k.CloseHandle.restype = w.BOOL
k.ReadProcessMemory.argtypes = [w.HANDLE,c.c_void_p,c.c_void_p,c.c_size_t,c.POINTER(c.c_size_t)]
k.ReadProcessMemory.restype = w.BOOL
k.QueryFullProcessImageNameW.argtypes = [w.HANDLE,w.DWORD,w.LPWSTR,c.POINTER(w.DWORD)]
k.QueryFullProcessImageNameW.restype = w.BOOL
k.GetProcessTimes.argtypes = [w.HANDLE,c.POINTER(w.FILETIME),c.POINTER(w.FILETIME),c.POINTER(w.FILETIME),c.POINTER(w.FILETIME)]
k.GetProcessTimes.restype = w.BOOL


class PartySnapshotPending(RuntimeError):
    """Objeto de PT encontrado durante uma atualização ainda incompleta."""


def snapshot(pid, base, expected_hash):
    handle = k.OpenProcess(0x1000 | 0x10, False, pid)
    if not handle:
        raise c.WinError(c.get_last_error())
    try:
        created, exited, kernel, user = (w.FILETIME() for _ in range(4))
        if not k.GetProcessTimes(handle,c.byref(created),c.byref(exited),c.byref(kernel),c.byref(user)):
            raise c.WinError(c.get_last_error())
        creation_filetime = (created.dwHighDateTime << 32) | created.dwLowDateTime
        path = c.create_unicode_buffer(32768); size = w.DWORD(len(path))
        if not k.QueryFullProcessImageNameW(handle,0,path,c.byref(size)):
            raise c.WinError(c.get_last_error())
        digest = hashlib.sha256(Path(path.value).read_bytes()).hexdigest()
        if digest != expected_hash:
            raise ValueError('Hash diferente do beta analisado; leitura interrompida')

        def read(address, count):
            if not 0x10000 <= address < 0x7fffffffffff or not 0 < count <= 4096:
                raise ValueError(f'Leitura fora dos limites: {address:x}, {count}')
            data = c.create_string_buffer(count); done = c.c_size_t()
            if not k.ReadProcessMemory(handle,address,data,count,c.byref(done)) or done.value != count:
                raise OSError(f'ReadProcessMemory {address:x}: bytes={done.value}, erro={c.get_last_error()}')
            return data.raw

        def u64(address): return struct.unpack('<Q',read(address,8))[0]
        def u32(address): return struct.unpack('<I',read(address,4))[0]

        game = u64(base+0x1becd78)
        run = u64(game+0x38)
        host = u64(run+0x78)
        player_id = u32(host+0x948)
        team = u64(host+0xe28)
        result = {'pid':pid,'creation_filetime':creation_filetime,'image_sha256':digest,'module_base':hex(base),
                  'game':hex(game),'run':hex(run),'host':hex(host),
                  'player_id':player_id,'team':hex(team),
                  'host_vtable':hex(u64(host)),
                  'team_getter_va':hex(u64(u64(host)+0x180))}
        if not team:
            result['team_present'] = False
            return result
        leader = u32(team+8); count = u32(team+0x28); vector = u64(team+0x20)
        if count == 0:
            # Observado na aceitação de convite: objeto publicado antes dos membros.
            # Não converter em ausência de PT nem percorrer slots/confirmar sucesso.
            raise PartySnapshotPending(f'PT {team:x} ainda sem membros; aguardar nova captura')
        if not 1 <= count <= 10:
            raise ValueError(f'Contagem não validada: {count}; sem percorrer vetor')
        members = []
        for i in range(count):
            member = u64(vector+i*8)
            members.append({'index':i,'address':hex(member),'id':u32(member+0x18)})
        stable = (team == u64(host+0xe28) and player_id == u32(host+0x948)
                  and leader == u32(team+8) and count == u32(team+0x28)
                  and vector == u64(team+0x20)
                  and all(u64(vector+i*8) == int(member['address'],16)
                          and u32(int(member['address'],16)+0x18) == member['id']
                          for i,member in enumerate(members)))
        ids = [row['id'] for row in members]
        result.update(team_present=True,team_vtable=hex(u64(team)),leader_id=leader,
                      member_count=count,members=members,is_leader=player_id==leader,
                      stable_on_recheck=stable,
                      ids_consistent=player_id in ids and leader in ids
                      and len(set(ids))==count and all(x>0 for x in ids))
        return result
    finally:
        k.CloseHandle(handle)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--pids',type=int,nargs='+',required=True)
    parser.add_argument('--output',required=True)
    args = parser.parse_args()
    metadata = json.loads((ROOT/'evidencias/dinamica/processos-iniciais.json').read_text(encoding='utf-8-sig'))
    expected = json.loads((ROOT/'evidencias/inventario/cliente-beta.json').read_text(encoding='utf-8-sig'))['sha256']
    bases = {row['pid']:int(row['module_base'],16) for row in metadata['processes']}
    rows = []
    for pid in args.pids:
        try:
            rows.append(snapshot(pid,bases[pid],expected))
        except Exception as exc:
            rows.append({'pid':pid,'error':str(exc)})
    output = {'captured_utc':datetime.now(timezone.utc).isoformat(),
              'scope':'Somente consulta/leitura; sem escrita, chamada remota ou comandos de PT.',
              'processes':rows}
    target = (ROOT/args.output).resolve()
    target.relative_to(ROOT)
    target.write_text(json.dumps(output,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(output,ensure_ascii=False,indent=2))
    return int(any('error' in row for row in rows))


if __name__ == '__main__':
    raise SystemExit(main())
