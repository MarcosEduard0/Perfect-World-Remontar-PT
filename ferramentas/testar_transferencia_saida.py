"""Teste único autorizado: transferir liderança, confirmar, sair e confirmar.

Chama rotinas existentes no beta por thread remota. Sem patch, shellcode,
WriteProcessMemory, pacotes construídos aqui, bypass ou repetição de solicitações.
Padrão: somente pré-validação. --executar autoriza as duas operações delimitadas.
"""
import argparse
import ctypes as c
from ctypes import wintypes as w
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import time

import pefile
from capturar_pt_leitura import ROOT, k, snapshot, PartySnapshotPending

k.CreateRemoteThread.argtypes = [w.HANDLE,c.c_void_p,c.c_size_t,c.c_void_p,c.c_void_p,w.DWORD,c.POINTER(w.DWORD)]
k.CreateRemoteThread.restype = w.HANDLE
k.WaitForSingleObject.argtypes = [w.HANDLE,w.DWORD]; k.WaitForSingleObject.restype = w.DWORD
k.GetExitCodeProcess.argtypes = [w.HANDLE,c.POINTER(w.DWORD)]; k.GetExitCodeProcess.restype = w.BOOL
k.GetExitCodeThread.argtypes = [w.HANDLE,c.POINTER(w.DWORD)]; k.GetExitCodeThread.restype = w.BOOL


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--origem-pid',type=int,required=True)
    parser.add_argument('--observador-pid',type=int,required=True)
    parser.add_argument('--origem-id',type=int,required=True)
    parser.add_argument('--destino-id',type=int,required=True)
    parser.add_argument('--registro',required=True)
    parser.add_argument('--executar',action='store_true')
    args = parser.parse_args()
    if args.origem_pid == args.observador_pid or args.origem_id == args.destino_id:
        raise ValueError('Processos e personagens devem ser distintos')
    log_path = (ROOT/args.registro).resolve(); log_path.relative_to(ROOT)
    # Nunca sobrescrever um registro nem reutilizar uma tentativa anterior.
    log = log_path.open('x',encoding='utf-8')

    def emit(event, **data):
        row = {'utc':datetime.now(timezone.utc).isoformat(),'event':event,**data}
        log.write(json.dumps(row,ensure_ascii=False)+'\n'); log.flush()
        print(json.dumps(row,ensure_ascii=False),flush=True)

    handle = None
    try:
        metadata = json.loads((ROOT/'evidencias/dinamica/processos-iniciais.json').read_text(encoding='utf-8-sig'))
        bases = {row['pid']:int(row['module_base'],16) for row in metadata['processes']}
        expected = json.loads((ROOT/'evidencias/inventario/cliente-beta.json').read_text(encoding='utf-8-sig'))['sha256']
        image = ROOT/'entradas/binarios/elementclient_64_beta.exe'
        if hashlib.sha256(image.read_bytes()).hexdigest() != expected:
            raise RuntimeError('Amostra de referência alterada')
        pids = [args.origem_pid,args.observador_pid]
        identities = {}

        def observe():
            rows = [snapshot(pid,bases[pid],expected) for pid in pids]
            for row, player in zip(rows,[args.origem_id,args.destino_id]):
                if row['player_id'] != player:
                    raise RuntimeError('Personagem mudou; interrompido')
                stamp = row['creation_filetime']
                if row['pid'] in identities and identities[row['pid']] != stamp:
                    raise RuntimeError('Instância do processo mudou; interrompido')
                identities[row['pid']] = stamp
                if row.get('team_present') and not (row['stable_on_recheck'] and row['ids_consistent']):
                    raise RuntimeError('Snapshot inconsistente; interrompido')
            return rows

        def require_party(rows, leader):
            expected_ids = {args.origem_id,args.destino_id}
            if not all(row.get('team_present') and row['leader_id']==leader
                       and row['member_count']==2 and {m['id'] for m in row['members']}==expected_ids
                       for row in rows):
                raise RuntimeError('PT/liderança difere da condição esperada; nenhum novo comando')

        initial = observe(); require_party(initial,args.origem_id)
        emit('initial_state',processes=initial,execute=args.executar)
        # VM_WRITE/VM_OPERATION são direitos documentados para CreateRemoteThread;
        # este teste não utiliza APIs de alocação, proteção ou escrita remota.
        rights = 0x043a if args.executar else 0x0410
        handle = k.OpenProcess(rights,False,args.origem_pid)
        if not handle:
            raise c.WinError(c.get_last_error())
        with pefile.PE(str(image)) as pe:
            base = bases[args.origem_pid]
            addresses = {'transfer':(0xcfe430,0x53),'leave':(0xcfe690,0x4a)}
            for name,(rva,length) in addresses.items():
                expected_code = pe.get_data(rva,length)
                actual = c.create_string_buffer(length); done = c.c_size_t()
                if not k.ReadProcessMemory(handle,base+rva,actual,length,c.byref(done)) or done.value!=length:
                    raise RuntimeError('Falha ao conferir código alvo')
                if actual.raw != expected_code:
                    raise RuntimeError('Código alvo difere da referência; não alterar nem contornar')
                emit('target_code_verified',operation=name,va=hex(base+rva),bytes=length,
                     sha256=hashlib.sha256(actual.raw).hexdigest())
        # Confere que o handle de ação e as leituras pertencem à mesma instância.
        created, exited, kernel, user = (w.FILETIME() for _ in range(4))
        if not k.GetProcessTimes(handle,c.byref(created),c.byref(exited),c.byref(kernel),c.byref(user)):
            raise c.WinError(c.get_last_error())
        if ((created.dwHighDateTime<<32)|created.dwLowDateTime) != identities[args.origem_pid]:
            raise RuntimeError('Handle pertence a outra instância do processo')
        if not args.executar:
            emit('preflight_passed_no_actions')
            return 0

        def invoke_once(operation, parameter):
            alive = w.DWORD()
            if not k.GetExitCodeProcess(handle,c.byref(alive)) or alive.value!=259:
                raise RuntimeError('Processo de origem terminou')
            # ABI Windows x64: RCX recebe o parâmetro da thread. A rotina transfer
            # recebe o ID em ECX; leave não recebe argumentos. Não usar o retorno
            # de uma função void como indicação de sucesso da operação no servidor.
            address = base+addresses[operation][0]
            emit('request_intent',operation=operation,pid=args.origem_pid,
                 character_id=args.origem_id,target_id=parameter,va=hex(address))
            thread_id = w.DWORD()
            thread = k.CreateRemoteThread(handle,None,0,address,parameter,0,c.byref(thread_id))
            if not thread:
                raise c.WinError(c.get_last_error())
            try:
                emit('remote_thread_created',operation=operation,thread_id=thread_id.value)
                wait = k.WaitForSingleObject(thread,5000)
                if wait != 0:
                    raise RuntimeError(f'Thread não concluiu normalmente, wait={wait}; sem repetição/saída')
                exit_code = w.DWORD()
                if not k.GetExitCodeThread(thread,c.byref(exit_code)):
                    raise c.WinError(c.get_last_error())
                if exit_code.value in (0xc0000005,0xc000001d,0xc0000409,0xc0000374):
                    raise RuntimeError(f'Exceção na thread: {exit_code.value:#x}')
                emit('remote_thread_completed',operation=operation,exit_code=exit_code.value,
                     note='Retorno de função void; não confirma resultado no servidor')
            finally:
                k.CloseHandle(thread)

        def await_state(event, predicate):
            deadline = time.monotonic()+10
            consecutive = 0
            while time.monotonic()<deadline:
                try:
                    rows = observe()
                except PartySnapshotPending as exc:
                    emit('snapshot_pending',stage=event,reason=str(exc))
                    consecutive = 0
                    time.sleep(0.25)
                    continue
                emit('state_observation',stage=event,processes=rows)
                consecutive = consecutive+1 if predicate(rows) else 0
                if consecutive>=2:
                    emit(event,processes=rows)
                    return rows
                time.sleep(0.25)
            raise RuntimeError('Prazo de confirmação esgotado; sem novo comando ou repetição')

        require_party(observe(),args.origem_id)
        invoke_once('transfer',args.destino_id)

        def transferred(rows):
            try:
                require_party(rows,args.destino_id)
                return True
            except RuntimeError:
                return False

        await_state('transfer_confirmed',transferred)
        require_party(observe(),args.destino_id)
        invoke_once('leave',0)
        def departed(rows):
            origin, other = rows
            if origin.get('team_present'):
                return False
            return (not other.get('team_present') or
                    (other['leader_id']==args.destino_id and
                     [m['id'] for m in other['members']]==[args.destino_id]))
        await_state('leave_confirmed',departed)
        emit('test_completed',transfer_requests=1,leave_requests=1)
        return 0
    except Exception as exc:
        emit('test_stopped',error=str(exc),note='Nenhuma repetição, rollback automático ou novo comando')
        return 1
    finally:
        if handle:
            k.CloseHandle(handle)
        log.close()


if __name__ == '__main__':
    raise SystemExit(main())
