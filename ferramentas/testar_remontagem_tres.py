"""Teste autorizado, limitado a três: expulsar um, transferir, sair e reconvidar.

Somente pré-validação por padrão. Ações só com --executar, pelas rotinas existentes
do beta, sem patch/shellcode/pacotes manuais. Os destinatários aceitam no jogo.
"""
import argparse
from datetime import datetime, timezone
import hashlib
import json
import time

import pefile
from capturar_pt_leitura import ROOT, snapshot, PartySnapshotPending
from testar_transferencia_saida import c, w, k


def build_plan(rows):
    if len(rows)!=3 or len({r['pid'] for r in rows})!=3:
        raise ValueError('Este teste exige três processos de observação distintos')
    leaders = [r for r in rows if r.get('team_present') and r.get('is_leader')]
    if len(leaders)!=1:
        raise ValueError('Líder local não identificado unicamente')
    source = leaders[0]
    original = [r['id'] for r in source['members']]
    source_id = source['player_id']
    if len(original)!=3 or len(set(original))!=3 or source_id not in original or any(x<=0 for x in original):
        raise ValueError('Lista original inválida para teste de três')
    if {r['player_id'] for r in rows}!=set(original):
        raise ValueError('Observadores não correspondem aos três integrantes')
    if not all(r.get('stable_on_recheck') and r.get('ids_consistent')
               and r.get('team_present') and r.get('member_count')==3
               and r.get('leader_id')==source_id
               and {m['id'] for m in r['members']}==set(original) for r in rows):
        raise ValueError('Capturas divergentes ou instáveis')
    partner = next(x for x in reversed(original) if x!=source_id)
    kicked = [x for x in original if x not in (source_id,partner)]
    return {'source_pid':source['pid'],'source_id':source_id,'original_ids':original,
            'partner_id':partner,'kick_ids':kicked,
            'invite_ids':[x for x in original if x!=source_id]}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--snapshot',required=True)
    parser.add_argument('--registro',required=True)
    parser.add_argument('--executar',action='store_true')
    args = parser.parse_args()
    path = (ROOT/args.snapshot).resolve(); path.relative_to(ROOT)
    log_path = (ROOT/args.registro).resolve(); log_path.relative_to(ROOT)
    log = log_path.open('x',encoding='utf-8')
    handle = None

    def emit(event,**data):
        record = {'utc':datetime.now(timezone.utc).isoformat(),'event':event,**data}
        log.write(json.dumps(record,ensure_ascii=False)+'\n'); log.flush()
        # A evidência completa permanece no arquivo; o terminal mostra o andamento.
        compact = {key:value for key,value in record.items() if key!='processes'}
        print(json.dumps(compact,ensure_ascii=False),flush=True)

    try:
        raw = path.read_bytes()
        identities = json.loads(raw.decode('utf-8-sig'))['processes']
        plan = build_plan(identities)
        source = next(r for r in identities if r['pid']==plan['source_pid'])
        source_id = plan['source_id']; partner = plan['partner_id']; kicked = plan['kick_ids'][0]
        emit('plan_preserved',snapshot=args.snapshot,snapshot_sha256=hashlib.sha256(raw).hexdigest(),
             execute=args.executar,**plan)
        expected = json.loads((ROOT/'evidencias/inventario/cliente-beta.json').read_text(encoding='utf-8-sig'))['sha256']
        image = ROOT/'entradas/binarios/elementclient_64_beta.exe'
        if hashlib.sha256(image.read_bytes()).hexdigest()!=expected:
            raise RuntimeError('Amostra de referência alterada')
        base = int(source['module_base'],16)

        def observe():
            current = {}
            for identity in identities:
                row = snapshot(identity['pid'],int(identity['module_base'],16),expected)
                if row['creation_filetime']!=identity['creation_filetime'] or row['player_id']!=identity['player_id']:
                    raise RuntimeError('Instância/personagem mudou; interrompido')
                if row.get('team_present'):
                    if not row['stable_on_recheck']:
                        raise PartySnapshotPending('Campos mudaram durante a captura')
                    if not row['ids_consistent']:
                        raise RuntimeError('IDs da captura inconsistentes')
                current[row['player_id']] = row
            return current

        def party(row, members, leader):
            return bool(row.get('team_present') and row['leader_id']==leader
                        and row['member_count']==len(members)
                        and {m['id'] for m in row['members']}==set(members))

        def require(condition,message):
            if not condition:
                raise RuntimeError(message)

        def initial_ok(current):
            return all(party(r,plan['original_ids'],source_id) for r in current.values())

        current = observe(); emit('initial_state',processes=list(current.values()))
        require(initial_ok(current),'PT inicial difere da captura preservada')
        handle = k.OpenProcess(0x043a if args.executar else 0x0410,False,source['pid'])
        if not handle:
            raise c.WinError(c.get_last_error())
        created, exited, kernel, user = (w.FILETIME() for _ in range(4))
        if not k.GetProcessTimes(handle,c.byref(created),c.byref(exited),c.byref(kernel),c.byref(user)):
            raise c.WinError(c.get_last_error())
        require(((created.dwHighDateTime<<32)|created.dwLowDateTime)==source['creation_filetime'],
                'Handle pertence a outra instância')
        functions = {'kick':(0xcfe630,0x53),'transfer':(0xcfe430,0x53),
                     'leave':(0xcfe690,0x4a),'invite':(0xcfe5c0,0x6f)}
        codes = {}
        with pefile.PE(str(image)) as pe:
            for name,(rva,length) in functions.items():
                codes[name] = pe.get_data(rva,length)

        def verify_code(name):
            rva,length = functions[name]
            actual = c.create_string_buffer(length); done = c.c_size_t()
            require(k.ReadProcessMemory(handle,base+rva,actual,length,c.byref(done)) and done.value==length,
                    'Não foi possível conferir a rotina alvo')
            require(actual.raw==codes[name],'Código alvo divergente; não alterar nem contornar')
            return hashlib.sha256(actual.raw).hexdigest()

        for name,(rva,length) in functions.items():
            emit('target_code_verified',operation=name,va=hex(base+rva),bytes=length,sha256=verify_code(name))
        if not args.executar:
            emit('preflight_passed_no_actions')
            return 0
        counts = {name:0 for name in functions}
        limits = {'kick':1,'transfer':1,'leave':1,'invite':2}

        def invoke(name,target=0):
            require(counts[name]<limits[name],'Limite de solicitações atingido')
            require(name=='leave' or target in plan['original_ids'] and target!=source_id,
                    'Destinatário fora do plano original')
            verify_code(name)
            alive = w.DWORD()
            require(k.GetExitCodeProcess(handle,c.byref(alive)) and alive.value==259,'Processo terminou')
            counts[name] += 1
            address = base+functions[name][0]
            emit('request_intent',operation=name,target_id=target,source_pid=source['pid'],source_id=source_id,
                 va=hex(address),request_counts=counts.copy())
            thread_id = w.DWORD()
            thread = k.CreateRemoteThread(handle,None,0,address,target,0,c.byref(thread_id))
            if not thread:
                raise c.WinError(c.get_last_error())
            try:
                emit('remote_thread_created',operation=name,target_id=target,thread_id=thread_id.value)
                wait = k.WaitForSingleObject(thread,5000)
                require(wait==0,f'Thread pendente/erro, wait={wait}; sem repetição')
                code = w.DWORD()
                if not k.GetExitCodeThread(thread,c.byref(code)):
                    raise c.WinError(c.get_last_error())
                require(code.value not in (0xc0000005,0xc000001d,0xc0000409,0xc0000374),
                        f'Exceção na thread {code.value:#x}')
                emit('request_returned',operation=name,target_id=target,exit_code=code.value,
                     note='Função void: retorno não confirma efeito no servidor')
            finally:
                k.CloseHandle(thread)

        def await_state(stage,predicate,seconds=15):
            deadline = time.monotonic()+seconds
            consecutive = 0
            while time.monotonic()<deadline:
                try:
                    current = observe()
                except PartySnapshotPending as exc:
                    emit('snapshot_pending',stage=stage,reason=str(exc))
                    consecutive = 0; time.sleep(.25)
                    continue
                emit('state_observation',stage=stage,processes=list(current.values()))
                consecutive = consecutive+1 if predicate(current) else 0
                if consecutive>=2:
                    emit(stage,processes=list(current.values()),request_counts=counts.copy())
                    return current
                time.sleep(.25)
            raise RuntimeError(f'Estado não confirmado no prazo: {stage}; sem novo comando')

        require(initial_ok(observe()),'PT mudou antes da primeira ação')
        invoke('kick',kicked)
        remaining = [source_id,partner]
        def reduced(current,leader):
            return (party(current[source_id],remaining,leader) and party(current[partner],remaining,leader)
                    and not current[kicked].get('team_present'))
        await_state('kick_confirmed',lambda r:reduced(r,source_id))
        require(reduced(observe(),source_id),'PT mudou antes da transferência')
        invoke('transfer',partner)
        await_state('transfer_confirmed',lambda r:reduced(r,partner))
        require(reduced(observe(),partner),'PT mudou antes da saída')
        invoke('leave')
        await_state('leave_confirmed',lambda r:all(not x.get('team_present') for x in r.values()))
        invited = []

        def ready_to_invite(current):
            allowed = {source_id,*invited}
            return all(not r.get('team_present') or
                       r['leader_id']==source_id and {m['id'] for m in r['members']}.issubset(allowed)
                       for r in current.values())

        for target in plan['invite_ids']:
            current = await_state('ready_for_invite',ready_to_invite,seconds=10)
            require(not current[target].get('team_present'),'Destinatário já entrou em grupo; não repetir convite')
            invoke('invite',target)
            invited.append(target)
            if target!=plan['invite_ids'][-1]:
                time.sleep(1)
        emit('all_invites_requested',target_ids=invited,request_counts=counts.copy(),
             note='Recebimento e aceitação ainda dependem dos outros integrantes')
        def reformed(current):
            return all(party(r,plan['original_ids'],source_id) for r in current.values())
        await_state('new_party_confirmed',reformed,seconds=45)
        emit('test_completed',request_counts=counts,leader_id=source_id,member_ids=plan['original_ids'])
        return 0
    except Exception as exc:
        emit('test_stopped',error=str(exc),note='Sem repetição, rollback automático ou novos comandos')
        return 1
    finally:
        if handle:
            k.CloseHandle(handle)
        log.close()


if __name__ == '__main__':
    raise SystemExit(main())
