"""Registra alvos de transporte justificados por chamadas exportadas e .pdata."""
import json
import struct
from pathlib import Path
import pefile

root = Path(__file__).resolve().parents[1]
pe = pefile.PE(str(root / 'entradas/binarios/elementclient_64_beta.exe'))
base = pe.OPTIONAL_HEADER.ImageBase
pdata = next(s for s in pe.sections if s.Name.rstrip(b'\0') == b'.pdata')
records = list(struct.iter_unpack('<III', pdata.get_data()[:pdata.Misc_VirtualSize]))
candidates = {
    0x140cfe690: 'Leave helper FUN_1407705e0 calls this target',
    0x140df6140: 'Transport FUN_140e0d010 conditionally transforms command',
    0x140e0d1c0: 'Transport FUN_140e0d010 submits wrapped request',
    0x140cfe430: 'MakeLeader handler FUN_1407701f0 calls this target',
    0x140cfe630: 'Kick handler FUN_1407700c0 calls this target',
    0x1407705e0: 'GroupLeave handler FUN_14076ffc0 calls this target',
    0x140e0d010: 'TeamInvite FUN_140cfe5c0 calls this transport target',
    0x140cfe5c0: 'Previously exported TeamInvite for comparison',
}
selected = {}
evidence = []
for va, reason in candidates.items():
    matched = next((r for r in records if r[0] <= va-base < r[1]), None)
    row = {'candidate': hex(va), 'reason': reason}
    if matched:
        start, end, unwind = (base+x for x in matched)
        selected[start] = (end, unwind)
        row.update(entry=hex(start), end=hex(end), unwind=hex(unwind))
    else:
        row['unresolved'] = 'No .pdata bounds; no function created arbitrarily'
    evidence.append(row)
(root/'evidencias/cliente/preparacao-transporte.json').write_text(json.dumps(evidence,indent=2)+'\n',encoding='utf-8')
(root/'evidencias/cliente/funcoes-pdata-transporte.tsv').write_text(''.join(f'{va:x}\t{end:x}\t{unwind:x}\n' for va,(end,unwind) in sorted(selected.items())),encoding='ascii')
(root/'investigacao/ghidra/alvos-transporte.txt').write_text(''.join(f'{va:x}\n' for va in sorted(selected)),encoding='ascii')
print(json.dumps(evidence,indent=2))
