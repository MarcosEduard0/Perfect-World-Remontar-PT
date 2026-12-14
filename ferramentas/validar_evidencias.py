"""Confere arquivos estáticos da investigação, sem executar/abrir processos do jogo."""
from __future__ import annotations

import csv
import hashlib
import io
import json
import re
from datetime import datetime, timezone
from pathlib import Path

import pefile

ROOT = Path(__file__).resolve().parents[1]


def read(relative: str) -> str:
    return (ROOT / relative).read_text(encoding="utf-8-sig")


def read_json(relative: str):
    return json.loads(read(relative))


def write_json(relative: str, value) -> None:
    (ROOT / relative).write_text(
        json.dumps(value, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
    )


def main() -> int:
    checks = []

    def check(name: str, passed: bool, **details) -> None:
        checks.append({"check": name, "passed": bool(passed), **details})

    binary_hashes = {}
    for binary, inventory in [
        ("Bot onmyown.exe", "bot.json"),
        ("elementclient_64_beta.exe", "cliente-beta.json"),
    ]:
        data = (ROOT / "entradas/binarios" / binary).read_bytes()
        digest = hashlib.sha256(data).hexdigest()
        original = read_json("evidencias/inventario/" + inventory)
        binary_hashes[binary] = digest
        check(
            "original_preservado:" + binary,
            digest == original["sha256"] and len(data) == original["file_size"],
            sha256=digest,
            bytes=len(data),
        )

    sections = read_json("evidencias/inventario/comparacao-secoes.json")["sections"]
    check(
        "comparacao_nove_secoes",
        len(sections) == 9
        and all(
            row["identical"]
            and row["sample_sha256"] == row["reference_sha256"]
            and row["sample_rva"] == row["reference_rva"]
            for row in sections
        ),
        note="Conferência do registro; igualdade de seções não prova identidade integral.",
    )

    all_entries = []
    warnings = {}
    for folder, expected in [("ghidra", 55), ("ghidra-comandos", 11),
                             ("ghidra-transporte", 5), ("ghidra-transporte-complemento", 7)]:
        prefix = "evidencias/cliente/" + folder
        metadata = dict(
            row.split("\t", 1) for row in read(prefix + "/program.tsv").splitlines()[1:]
        )
        targets = list(csv.DictReader(io.StringIO(read(prefix + "/targets.tsv")), delimiter="\t"))
        code = read(prefix + "/decompiled.c")
        entries = re.findall(r"/\* FUNCTION ([0-9a-f]+) ", code)
        all_entries.extend(entries)
        check(
            "exportacao:" + folder,
            metadata["imported_executable_sha256"]
            == binary_hashes["elementclient_64_beta.exe"]
            and metadata["language"] == "x86:LE:64:default"
            and len(targets) == expected
            and all(row["resolution"] == "EXACT" for row in targets)
            and set(entries) == {row["function_entry"] for row in targets}
            and "DECOMPILE_ERROR" not in code,
            targets=len(targets),
            functions=len(entries),
        )
        warnings[folder] = code.count("WARNING:")
    check("72_funcoes_distintas", len(set(all_entries)) == 72)

    methods = read_json("evidencias/bot/metodos-foco.json")
    check(
        "extracoes_il_auxiliares",
        all(row["exit_code"] == 0 for row in methods),
        methods=len(methods),
    )
    main_il = read("evidencias/bot/il-remontar/Bot_onmyown.il")
    check(
        "il_principal_remontarPT",
        "instance void remontarPT" in main_il
        and "RVA 0xb968" in main_il
        and "Code size: 299" in main_il,
    )

    for log, count, exported in [("analise-pt-beta.log", 55, 55), ("analise-comandos.log", 11, 11),
                                 ("analise-transporte.log", 4, 5), ("analise-transporte-complemento.log", 2, 7)]:
        raw = (ROOT / "investigacao/ghidra" / log).read_bytes()
        text = raw.decode("utf-16" if raw[:2] in (b"\xff\xfe", b"\xfe\xff") else "utf-8-sig")
        check(
            "log:" + log,
            f"PDATA_JUSTIFIED_FUNCTIONS_CREATED={count}" in text
            and f"EXPORTED {exported} existing functions" in text
            and "Save succeeded" in text,
        )

    # Cruza a constante do bot com a própria amostra e os operandos exportados.
    # São endereços estáticos; não se lê memória de processo nem se chama o destino.
    att = read("evidencias/bot/Auto_Target.att.cs")
    packet_va = int(re.search(r"long packet = (\d+)L", att).group(1))
    body = read("evidencias/cliente/ghidra/decompiled.c").split(
        f"/* FUNCTION {packet_va:x} ", 1
    )[1].split("/* FUNCTION ", 1)[0]
    operands = re.search(
        r"func_0x[0-9a-f]+\(param_2,0,(0x[0-9a-f]+),(0x[0-9a-f]+),0\)", body
    )
    descriptors = []
    with pefile.PE(str(ROOT / "entradas/binarios/elementclient_64_beta.exe")) as pe:
        for value in operands.groups():
            va = int(value, 16)
            rva = va - pe.OPTIONAL_HEADER.ImageBase
            name = pe.get_data(rva + 16, 256).split(b"\0", 1)[0].decode("ascii")
            descriptors.append({"type_descriptor_va": value, "name": name})
    check(
        "destino_bot_cruzado_com_rtti_beta",
        packet_va == 0x140E76630
        and [row["name"] for row in descriptors]
        == [".?AUData@Rpc@GNET@@", ".?AVGFactionHostile@GNET@@"],
    )
    write_json(
        "evidencias/cliente/compatibilidade-bot-beta.json",
        {
            "binary_sha256": binary_hashes,
            "bot_packet_target_va": hex(packet_va),
            "beta_function": f"FUN_{packet_va:x}",
            "evidence": "ghidra/decompiled.c e bytes RTTI no PE beta, TypeDescriptor+16",
            "type_descriptors": descriptors,
            "interpretation": "Rotina de conversão de tipos/cópia de campos; forte evidência de perfil incompatível.",
            "runtime_compatibility": "Não testada; origem do perfil e eventuais componentes externos não determinados.",
        },
    )

    correlation = read_json("evidencias/cliente/correlacao-protocolo.json")
    source_root = ROOT / correlation["source_root_relative"]
    check("correlacao_quatro_comandos", len(correlation["commands"]) == 4
          and all(row["identifiers_match"] for row in correlation["commands"]))
    check("fontes_de_referencia_preservados", all(
        hashlib.sha256((source_root / row["path"]).read_bytes()).hexdigest() == row["sha256"]
        for row in correlation["source_files"]))

    for relative in ["AGENTS.md", "README.md", "docs/ANALISE_REMONTAR_PT.md", "docs/USAR_PROTOTIPO.md"]:
        missing = []
        for target in re.findall(r"\[[^\]]*\]\(([^)]+)\)", read(relative)):
            target = target.strip("<>").split("#", 1)[0]
            if target and "://" not in target:
                resolved = ((ROOT / relative).parent / target).resolve()
                # Este próprio manifesto será escrito depois de reunir os checks.
                if resolved == ROOT / "evidencias/validacao-estatica.json":
                    continue
                if not resolved.exists():
                    missing.append(target)
        check("links:" + relative, not missing, missing=missing)

    output = {
        "checked_utc": datetime.now(timezone.utc).isoformat(),
        "scope": "Validação de arquivos estáticos; não comprova comportamento operacional.",
        "checks": checks,
        "decompiler_warning_counts": warnings,
        "passed": all(item["passed"] for item in checks),
    }
    write_json("evidencias/validacao-estatica.json", output)
    print(json.dumps({"passed": output["passed"], "checks": len(checks), "decompiler_warnings": warnings}))
    for item in checks:
        if not item["passed"]:
            print(json.dumps(item, ensure_ascii=False))
    return 0 if output["passed"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
