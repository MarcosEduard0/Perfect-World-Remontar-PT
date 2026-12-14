"""Exporta C#/IL para evidência estática; não carrega nem executa o bot."""
import subprocess
from pathlib import Path
root = Path(__file__).resolve().parents[1]
tool = root / 'ferramentas/bin/ilspy/ilspycmd.cmd'
sample = root / 'entradas/binarios/Bot onmyown.exe'
out = root / 'evidencias/bot'
out.mkdir(parents=True, exist_ok=True)
for name in ['Auto_Target.Form1', 'Flay_Haker.ArrayPT', 'Read_Write_ProcessMemory.Memoria64',
             'Pet_Auto_MS.EncotrarProcesso', 'Pet_Auto_MS.ClientWindow', 'PerfectWorld.PacketSender',
             'JogadorUI', 'MemFunctions', 'Auto_Target.Hook', 'Auto_Target.att']:
    result = subprocess.run([str(tool), '-t', name, str(sample)], capture_output=True)
    (out / (name + '.cs')).write_bytes(result.stdout)
    if result.stderr:
        (out / (name + '.stderr.txt')).write_bytes(result.stderr)
    print(name, result.returncode, len(result.stdout), flush=True)
    if result.returncode:
        raise SystemExit(result.returncode)
for table in ['MethodDef', 'TypeDef']:
    result = subprocess.run([str(tool), '--dump-table', table, str(sample)], capture_output=True)
    (out / (table + '.txt')).write_bytes(result.stdout)
    if result.returncode:
        raise SystemExit(result.returncode)
