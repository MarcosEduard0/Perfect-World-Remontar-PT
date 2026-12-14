"""Candidatos estáticos: strings, RIP-relative e vtables; limites justificados por .pdata."""
import bisect, json, re, struct
from pathlib import Path
import pefile
root=Path(__file__).resolve().parents[1]
pe=pefile.PE(str(root/'entradas/binarios/elementclient_64_beta.exe'))
base=pe.OPTIONAL_HEADER.ImageBase
sections={s.Name.rstrip(b'\0').decode():s for s in pe.sections}
text=sections['.text']; raw=text.get_data(); rdata=sections['.rdata']; rr=rdata.get_data()
records=list(struct.iter_unpack('<III',sections['.pdata'].get_data()[:sections['.pdata'].Misc_VirtualSize]))
records=[r for r in records if r[0] and r[1]>r[0]];starts=[r[0] for r in records]
chosen={}; reasons=[]
def add(va,why):
    rva=va-base;i=bisect.bisect_right(starts,rva)-1
    if i<0 or not records[i][0]<=rva<records[i][1]:return
    a,b,u=records[i];chosen[base+a]=(base+b,base+u)
    reasons.append({'candidate':hex(va),'entry':hex(base+a),'end':hex(base+b),'unwind':hex(base+u),'reason':why})
anchors={}
for section in [sections['.rdata'],sections['.data']]:
    for m in re.finditer(rb'[\x20-\x7e]{4,}',section.get_data()):
        s=m.group().decode()
        if re.search(r'CECTeam|DlgTeam|TeamInvite|GroupLeave|MakeLeader|^Kick$|^Invite$|^GroupKick$|^TeamLeave$',s):
            anchors[base+section.VirtualAddress+m.start()]=s
for m in re.finditer(rb'[\x48-\x4f]\x8d[\x05\x0d\x15\x1d\x25\x2d\x35\x3d](....)',raw,re.S):
    va=base+text.VirtualAddress+m.start();target=va+7+struct.unpack('<i',m[1])[0]
    if target in anchors:add(va,'RIP LEA -> '+anchors[target])
# Static command tables can contain adjacent string and function pointers.
for va,s in anchors.items():
    for m in re.finditer(re.escape(struct.pack('<Q',va)),rr):
        for delta in [8,16]:
            o=m.start()+delta
            if o+8<=len(rr):add(struct.unpack_from('<Q',rr,o)[0],'table after string '+s)
# RTTI complete-object-locator -> vtable. Restrict to team context/member presentation.
vtables=[]
for string_va,s in anchors.items():
    if not re.fullmatch(r'\.\?AV(?:CDlgTeamContext|CDlgTeamMate|CDlgTeamMain|CECTeam|CECTeamMember|CECTeamMan)@@',s):continue
    descriptor=string_va-base-16
    for m in re.finditer(re.escape(struct.pack('<I',descriptor)),rr):
        o=m.start()-12
        if o<0 or o+24>len(rr):continue
        values=struct.unpack_from('<6I',rr,o);locator_rva=rdata.VirtualAddress+o
        if values[0]!=1 or values[5]!=locator_rva:continue
        for pointer in re.finditer(re.escape(struct.pack('<Q',base+locator_rva)),rr):
            table=pointer.start()+8;items=[]
            for index in range(32):
                entry=struct.unpack_from('<Q',rr,table+index*8)[0]
                if not base+text.VirtualAddress<=entry<base+text.VirtualAddress+text.Misc_VirtualSize:break
                items.append(hex(entry));add(entry,'RTTI vtable '+s+' slot '+str(index))
            vtables.append({'class':s,'vtable':hex(base+rdata.VirtualAddress+table),'functions':items})
add(5383874096,'Bot att.packet (constant; compatibility not assumed)')
out=root/'evidencias/cliente';out.mkdir(exist_ok=True,parents=True)
(out/'preparacao.json').write_text(json.dumps({'anchors':{hex(k):v for k,v in anchors.items()},'vtables':vtables,'reasons':reasons},indent=2),encoding='utf-8')
(out/'funcoes-pdata.tsv').write_text('\n'.join(f'{a:x}\t{b:x}\t{u:x}' for a,(b,u) in sorted(chosen.items()))+'\n',encoding='utf-8')
print('Funções justificadas por pdata:',len(chosen))
