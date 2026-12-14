"""Regressão simulada da leitura transitória observada ao aceitar convite.

Substitui todas as APIs do leitor por memória simulada. Não abre processos reais.
"""
import ctypes as c
import hashlib
import json

import capturar_pt_leitura as reader


class FakeKernel:
    def __init__(self, count):
        self.count = count
        self.member_reads = 0
        self.memory = {}
        self.put(0x141becd78,0x20000)
        self.put(0x20038,0x30000)
        self.put(0x30078,0x40000)
        self.put(0x40948,382720,4)
        self.put(0x40e28,0x50000)
        self.put(0x40000,0x60000)
        self.put(0x60180,0x140ac47b0)
        self.put(0x50000,0x1415bd840)
        self.put(0x50008,382720,4)
        self.put(0x50028,count,4)
        self.put(0x50020,0x70000)
        self.put(0x70000,0x80000)
        self.put(0x70008,0x90000)
        self.put(0x80018,382720,4)
        self.put(0x90018,667936,4)

    def put(self,address,value,size=8):
        self.memory[address] = value.to_bytes(size,'little')

    def OpenProcess(self,*args): return 1
    def CloseHandle(self,*args): return 1

    def GetProcessTimes(self,handle,created,*args):
        created._obj.dwLowDateTime = 123
        created._obj.dwHighDateTime = 1
        return 1

    def QueryFullProcessImageNameW(self,handle,flags,path,size):
        path.value = str(reader.ROOT/'entradas/binarios/elementclient_64_beta.exe')
        size._obj.value = len(path.value)
        return 1

    def ReadProcessMemory(self,handle,address,data,count,done):
        if address in (0x70000,0x70008,0x80018,0x90018):
            self.member_reads += 1
        raw = self.memory[address]
        if len(raw)!=count:
            raise AssertionError('Leitura com tamanho incorreto')
        c.memmove(data,raw,count)
        done._obj.value = count
        return 1


def main():
    image = reader.ROOT/'entradas/binarios/elementclient_64_beta.exe'
    expected = hashlib.sha256(image.read_bytes()).hexdigest()
    original = reader.k
    checks = []
    try:
        fake = FakeKernel(0); reader.k = fake
        try:
            reader.snapshot(123,0x140000000,expected)
            raise AssertionError('Contagem zero tratada como confirmação')
        except reader.PartySnapshotPending:
            checks.append({'check':'zero_membros_pendente_sem_percorrer_vetor','passed':fake.member_reads==0})
        fake = FakeKernel(11); reader.k = fake
        try:
            reader.snapshot(123,0x140000000,expected)
            raise AssertionError('Contagem inválida aceita')
        except ValueError:
            checks.append({'check':'acima_da_capacidade_rejeitado_sem_percorrer_vetor','passed':fake.member_reads==0})
        reader.k = FakeKernel(2)
        row = reader.snapshot(123,0x140000000,expected)
        checks.append({'check':'estado_estabilizado_preserva_lider_e_integrantes',
                       'passed':row['stable_on_recheck'] and row['ids_consistent']
                       and row['leader_id']==382720
                       and [m['id'] for m in row['members']]==[382720,667936]})
    finally:
        reader.k = original
    output = {'scope':'Teste simulado do leitor; APIs de processo substituídas, sem comandos.',
              'checks':checks,'passed':all(row['passed'] for row in checks)}
    (reader.ROOT/'evidencias/dinamica/validacao-leitura-transitoria.json').write_text(
        json.dumps(output,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(output,ensure_ascii=False))
    return 0 if output['passed'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
