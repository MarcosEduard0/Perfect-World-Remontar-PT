"""Convite único ao outro integrante da captura original, sem aceitar por ele.

Continua o teste de transferência/saída já concluído. Não repete essas operações.
Pré-validação por padrão; --executar envia exatamente um convite pela rotina beta.
"""
import argparse
from datetime import datetime, timezone
import hashlib
import json
import time

import pefile
from capturar_pt_leitura import ROOT, snapshot, PartySnapshotPending
# Reutiliza as declarações WinAPI do teste anterior, sem chamar seu main.
from testar_transferencia_saida import c, w, k


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--referencia',required=True)
    parser.add_argument('--registro',required=True)
    parser.add_argument('--executar',action='store_true')
    args = parser.parse_args()
    reference = (ROOT/args.referencia).resolve(); reference.relative_to(ROOT)
    path = (ROOT/args.registro).resolve(); path.relative_to(ROOT)
    log = path.open('x',encoding='utf-8')
    handle = None

    def emit(event,**data):
        row = {'utc':datetime.now(timezone.utc).isoformat(),'event':event,**data}
        log.write(json.dumps(row,ensure_ascii=False)+'\n'); log.flush()
        print(json.dumps(row,ensure_ascii=False),flush=True)

    try:
        data = reference.read_bytes()
        rows = [json.loads(line) for line in data.decode('utf-8-sig').splitlines()]
        if rows[-1]['event']!='test_completed' or any(r['event']=='test_stopped' for r in rows):
            raise RuntimeError('Referência não é um teste concluído')
        initial = next(r for r in rows if r['event']=='initial_state')['processes']
        origins = [r for r in initial if r.get('is_leader')]
        if len(initial)!=2 or len(origins)!=1:
            raise RuntimeError('Este auxiliar é limitado à captura de dois personagens')
        origin = origins[0]
        if not origin['stable_on_recheck'] or not origin['ids_consistent']:
            raise RuntimeError('Captura original inconsistente')
        original_ids = [m['id'] for m in origin['members']]
        recipients = [pid for pid in original_ids if pid!=origin['player_id']]
        if len(original_ids)!=2 or len(set(original_ids))!=2 or len(recipients)!=1:
            raise RuntimeError('Lista original não atende ao teste único')
        target_id = recipients[0]
        target = next(r for r in initial if r['player_id']==target_id)
        final = next(r for r in rows if r['event']=='leave_confirmed')['processes']
        if not all(not r['team_present'] for r in final):
            raise RuntimeError('A saída anterior não terminou na condição esperada')
        emit('original_snapshot_preserved',reference=args.referencia,
             reference_sha256=hashlib.sha256(data).hexdigest(),original_ids=original_ids,
             source_pid=origin['pid'],source_id=origin['player_id'],recipients=recipients)
        inventory = json.loads((ROOT/'evidencias/inventario/cliente-beta.json').read_text(encoding='utf-8-sig'))
        expected_hash = inventory['sha256']
        image = ROOT/'entradas/binarios/elementclient_64_beta.exe'
        if hashlib.sha256(image.read_bytes()).hexdigest()!=expected_hash:
            raise RuntimeError('Amostra de referência alterada')

        def observe():
            current = []
            for identity in [origin,target]:
                row = snapshot(identity['pid'],int(identity['module_base'],16),expected_hash)
                if row['player_id']!=identity['player_id'] or row['creation_filetime']!=identity['creation_filetime']:
                    raise RuntimeError('Instância/personagem mudou; sem novo comando')
                if row.get('team_present') and not (row['stable_on_recheck'] and row['ids_consistent']):
                    raise RuntimeError('Leitura de PT inconsistente')
                current.append(row)
            return current

        def require_solo(current):
            if any(r.get('team_present') for r in current):
                raise RuntimeError('A PT já mudou; não convidar automaticamente')

        current = observe()
        emit('initial_state',processes=current,execute=args.executar)
        require_solo(current)
        handle = k.OpenProcess(0x043a if args.executar else 0x0410,False,origin['pid'])
        if not handle:
            raise c.WinError(c.get_last_error())
        created, exited, kernel, user = (w.FILETIME() for _ in range(4))
        if not k.GetProcessTimes(handle,c.byref(created),c.byref(exited),c.byref(kernel),c.byref(user)):
            raise c.WinError(c.get_last_error())
        if ((created.dwHighDateTime<<32)|created.dwLowDateTime)!=origin['creation_filetime']:
            raise RuntimeError('Handle pertence a outra instância')
        rva, length = 0xcfe5c0, 0x6f
        address = int(origin['module_base'],16)+rva
        actual = c.create_string_buffer(length); done = c.c_size_t()
        if not k.ReadProcessMemory(handle,address,actual,length,c.byref(done)) or done.value!=length:
            raise RuntimeError('Código da rotina de convite não pôde ser conferido')
        with pefile.PE(str(image)) as pe:
            if actual.raw!=pe.get_data(rva,length):
                raise RuntimeError('Rotina difere da referência; interrompido')
        emit('target_code_verified',va=hex(address),bytes=length,
             sha256=hashlib.sha256(actual.raw).hexdigest())
        if not args.executar:
            emit('preflight_passed_no_actions')
            return 0
        require_solo(observe())
        alive = w.DWORD()
        if not k.GetExitCodeProcess(handle,c.byref(alive)) or alive.value!=259:
            raise RuntimeError('Processo de origem terminou')
        emit('invite_request_intent',source_id=origin['player_id'],target_id=target_id,va=hex(address))
        thread_id = w.DWORD()
        thread = k.CreateRemoteThread(handle,None,0,address,target_id,0,c.byref(thread_id))
        if not thread:
            raise c.WinError(c.get_last_error())
        try:
            emit('remote_thread_created',thread_id=thread_id.value)
            wait = k.WaitForSingleObject(thread,5000)
            if wait!=0:
                raise RuntimeError(f'Thread pendente/erro, wait={wait}; sem repetição')
            code = w.DWORD()
            if not k.GetExitCodeThread(thread,c.byref(code)):
                raise c.WinError(c.get_last_error())
            if code.value in (0xc0000005,0xc000001d,0xc0000409,0xc0000374):
                raise RuntimeError(f'Exceção na thread: {code.value:#x}')
            emit('invite_request_returned',exit_code=code.value,
                 note='Função void; envio/recebimento e aceitação não confirmados pelo retorno')
        finally:
            k.CloseHandle(thread)
        deadline = time.monotonic()+35
        consecutive = 0
        emit('awaiting_manual_acceptance',target_id=target_id,seconds=35)
        while time.monotonic()<deadline:
            try:
                current = observe()
            except PartySnapshotPending as exc:
                emit('snapshot_pending',reason=str(exc))
                consecutive = 0
                time.sleep(0.5)
                continue
            emit('state_observation',processes=current)
            joined = all(r.get('team_present') and r['leader_id']==origin['player_id']
                         and {m['id'] for m in r['members']}==set(original_ids)
                         for r in current)
            for row in current:
                if row.get('team_present') and (row['leader_id']!=origin['player_id'] or
                        not {m['id'] for m in row['members']}.issubset(set(original_ids))):
                    raise RuntimeError('Grupo inesperado; sem novo comando')
            consecutive = consecutive+1 if joined else 0
            if consecutive>=2:
                emit('new_party_confirmed',leader_id=origin['player_id'],members=original_ids,
                     invite_requests=1,processes=current)
                return 0
            time.sleep(0.5)
        emit('invite_requested_without_join_confirmation',invite_requests=1,
             note='Aceitação/entrada não confirmada no prazo; sem repetição do convite')
        return 0
    except Exception as exc:
        emit('test_stopped',error=str(exc),note='Sem repetir solicitação ou aceitar pelo outro cliente')
        return 1
    finally:
        if handle:
            k.CloseHandle(handle)
        log.close()


if __name__ == '__main__':
    raise SystemExit(main())
