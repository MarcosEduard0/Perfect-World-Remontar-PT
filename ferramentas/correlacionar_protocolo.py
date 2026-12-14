"""Compara evidências estáticas do bot, fonte de referência e cliente beta."""
import hashlib
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
source = (root / '../../Codigos PW/codigo_fonte/source/cgame').resolve()
header = (source/'common/protocol/c2s_header.h').read_bytes().decode('latin1')
bot = (root/'evidencias/bot/PerfectWorld.PacketSender.cs').read_text(encoding='utf-8-sig')
native = (root/'evidencias/cliente/ghidra-transporte-complemento/decompiled.c').read_text(encoding='utf-8')
rows = []
for operation, symbol, field, va, handler in [
    ('Convidar','TEAM_INVITE','sendgrouppkt',0x140cfe5c0,'gs/playercmd.cpp:1969-1999'),
    ('Expulsar','TEAM_KICK_MEMBER','kilarplayergrouppkt',0x140cfe630,'gs/playercmd.cpp:2060-2074'),
    ('Transferir liderança','TEAM_CHANGE_LEADER','entregarliderpkt',0x140cfe430,'gs/playercmd.cpp:3146-3160'),
    ('Sair','TEAM_LEAVE_PARTY','sairdaptpkt',0x140cfe690,'gs/playercmd.cpp:2036-2049'),
]:
    enum_match = re.search(r'\b'+symbol+r'\s*=\s*(\d+)',header)
    bot_match = re.search(r'\b'+field+r' = new byte\[(\d+)\] \{ (\d+), (\d+)',bot)
    body = native.split(f'/* FUNCTION {va:x} ',1)[1].split('/* FUNCTION ',1)[0]
    native_match = re.search(r'\*puVar\d+ = (0x[0-9a-f]+);',body)
    source_code = int(enum_match[1])
    bot_code = int(bot_match[2]) + 256*int(bot_match[3])
    native_code = int(native_match[1],16)
    row = dict(operation=operation,symbol=symbol,source_code=source_code,
               bot_code=bot_code,beta_logical_code=native_code,beta_function_va=hex(va),
               bot_request_size=int(bot_match[1]),server_handler=handler,
               identifiers_match=source_code==bot_code==native_code)
    rows.append(row)

files = ['common/types.h','common/protocol.h','common/protocol/c2s_header.h',
         'common/protocol/c2s_source.h','common/protocol/s2c_header.h',
         'common/protocol/s2c_source.h','gs/playercmd.cpp','gs/playerteam.cpp',
         'gs/playerteam.h','gs/player_imp.h','gs/player_dispatcher.cpp']
output = {
    'scope':'Comandos lógicos estáticos; não comprova bytes finais no fio nem versão do servidor em uso.',
    'version_context':'Usuário confirmou que o bot é de outra versão e não funciona nesta.',
    'source_root_relative':'../../Codigos PW/codigo_fonte/source/cgame',
    'source_files':[{'path':p,'sha256':hashlib.sha256((source/p).read_bytes()).hexdigest()} for p in files],
    'commands':rows,
    'transport':{'wrapper_va':'0x140e0d010','conditional_command_transform_va':'0x140df6140',
                 'submission_va':'0x140e0d1c0','lower_send_candidate_va':'0x140e0c090',
                 'status':'Sem validação dinâmica; transformação e fluxo até socket não fechados.'},
}
(root/'evidencias/cliente/correlacao-protocolo.json').write_text(json.dumps(output,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'commands':len(rows),'all_logical_ids_match':all(r['identifiers_match'] for r in rows)}))
if not all(r['identifiers_match'] for r in rows):
    raise SystemExit(1)
