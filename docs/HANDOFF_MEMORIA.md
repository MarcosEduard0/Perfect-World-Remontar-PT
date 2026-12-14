# Handoff — memória e remontagem de PT

## Objetivo e estado atual

Manter a aplicação C#/.NET 10 WinForms x64 que identifica o personagem, preserva os integrantes da PT, expulsa até restarem líder e parceiro, transfere liderança, sai e convida os demais integrantes originais. O resultado exigido atualmente termina nas solicitações de convite: não aguardar aceitação, não exigir PT completa nem exibir erro por falta de aceitação.

A aplicação usa **ReadProcessMemory para leitura e CreateRemoteThread para chamar rotinas já existentes no cliente**. Não há WriteProcessMemory, VirtualAllocEx, shellcode, carregamento de DLL ou patch de executável no adaptador .NET. CreateRemoteThread constitui execução remota; as rotinas do cliente criam as próprias solicitações. Portanto, “escrever na memória” neste projeto descreve informalmente a atuação pelo cliente, e não uma implementação de escrita direta de bytes pela ferramenta.

O procedimento geral de leitura/escrita/chamadas está na skill `automacao-windows-ghidra`, em `%USERPROFILE%/.codex/skills/automacao-windows-ghidra/references/memoria-windows.md`. Este documento guarda exclusivamente o perfil e as decisões deste projeto. Leia também [AGENTS.md local](../AGENTS.md) e [central](../../../AGENTS.md).

## Pontos de entrada

| Arquivo | Responsabilidade |
| --- | --- |
| [NativeGameClient.cs](../dotnet/RemontarPT.Core/NativeGameClient.cs) | Perfil, descoberta, handles, leitura, identidade, verificação de código e chamadas. |
| [CharacterNames.cs](../dotnet/RemontarPT.Core/CharacterNames.cs) | Decodificação UTF-16 delimitada do nick. |
| [Model.cs](../dotnet/RemontarPT.Core/Model.cs) | Snapshots, plano original, interface IGameClient e resultado com InvitationsRequested. |
| [RemountEngine.cs](../dotnet/RemontarPT.Core/RemountEngine.cs) | Sequência, precondições, confirmações, timeouts e cancelamento. |
| [ClientApplication.cs](../dotnet/RemontarPT/ClientApplication.cs) | Integração do serviço com a UI, trabalho em segundo plano e contexto de erro. |
| [MainForm.cs](../dotnet/RemontarPT/MainForm.cs) | Dropdown, botões, seleção, estado ocupado e popup de falhas. |
| [Testes](../dotnet/RemontarPT.Tests/Program.cs) | Adaptador simulado; não emite ações reais no modo padrão. |

## Identidade e acesso

Amostra suportada: `entradas/binarios/elementclient_64_beta.exe`, AMD64, SHA-256 `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`. O bot antigo pertence a outra versão: serve de referência funcional, não de perfil de endereços.

A base preferencial de análise é `0x140000000`; a base real `B` vem de `Process.MainModule.BaseAddress`. Sempre resolver `B + RVA`. O adaptador confere o hash do executável, a criação do processo via GetProcessTimes, base e ID do personagem. Nick não é identidade e PID antigo não deve ser reutilizado como constante.

Consulta abre o processo com máscara `0x1010` (consulta limitada + leitura). Ação usa `0x043A` (consulta, leitura, escrita/operação de memória e criação de thread), seguindo os requisitos do mecanismo utilizado. Esses direitos não significam que WriteProcessMemory seja chamada. Handles são SafeProcessHandle/SafeWaitHandle e precisam ser descartados. Não contornar negativas de acesso ou mecanismos de proteção.

## Perfil de leitura confirmado nesta build

U64/U32 indicam leitura little endian sem sinal de 8/4 bytes. Todos os offsets abaixo são hexadecimais; cada U64 é uma dereferência real via ReadProcessMemory.

```text
game = U64(B + 0x1BECD78)
run = U64(game + 0x38)
host = U64(run + 0x78)
selfId = U32(host + 0x948)
namePointer = U64(host + 0xD48)
name = UTF16LE(namePointer, máximo 128 bytes, terminado em NUL)
team = U64(host + 0xE28)
leaderId = U32(team + 0x08)
vector = U64(team + 0x20)
count = U32(team + 0x28)
memberPointer[i] = U64(vector + i * 8)
memberId[i] = U32(memberPointer[i] + 0x18)
```

Verificações de tipo: vtable do host `B+0x156E440`, da PT `B+0x15BD840`. Ausência de team pode representar personagem sem grupo, mas precisa de captura consistente. Team presente com contagem zero é atualização pendente, não ausência confirmada. Contagem válida: 1–10, IDs positivos/únicos, incluindo personagem e líder.

O leitor exige quantidade exata de bytes, valida intervalos, relê host/ID/team/líder/vetor/contagem e cada slot/ID para detectar mudanças durante a captura. Nick é opcional: falha no nome tem fallback para PID, com buffer delimitado e revalidação de host/ID/ponteiro. Não use nome para endereçar convites.

## Como as ações são executadas

O adaptador verifica o hash do trecho da função em memória, calcula B+RVA e chama CreateRemoteThread com lpParameter igual ao ID de destino; saída recebe zero. Em Windows x64, o argumento chega em RCX. As rotinas deste perfil foram correlacionadas por assembly/decompilação e teste controlado; isso não torna qualquer método C++ compatível com uma entrada de thread.

| Ação | RVA | Bytes verificados | SHA-256 do trecho |
| --- | --- | --- | --- |
| Expulsar | 0xCFE630 | 83 | bd7e5e6f9fe6a74855af37f1c419bb7cac1941b82f1cda086cd7307fbbcf388d |
| Transferir líder | 0xCFE430 | 83 | db0f900436360d0d72c564c17e161faa6767d49df5462367d72b09eb6b3cd621 |
| Sair | 0xCFE690 | 74 | c8cc6f5abe312801d619be841d484f38b56ff0e9bbb51dcea3bd31c769cb7fe4 |
| Convidar | 0xCFE5C0 | 111 | 5718529d080cff08d62be6f82f2e3174004525cba6fa3b968159c72e06d6a855 |

O cliente constrói e encaminha a solicitação pelo próprio transporte. Os comandos lógicos correlacionados são convite 27, expulsão 31, transferência 72 e saída 30, antes da transformação condicional do beta. Não são instruções para fabricar pacotes. O fonte em `../../../Codigos PW/codigo_fonte/source/cgame` é referência, sem comprovação de que corresponda exatamente ao servidor atual.

A espera pela thread tem limite de 5 s. Término local/retorno de função void não comprova efeito no servidor. Timeout ou exceção interrompem novos comandos, sem retry e sem TerminateThread; a solicitação pode ter sido enviada. Também não se deve considerar todos os códigos não listados como garantia de execução correta.

## Fluxo atual

```text
validar personagem selecionado e liderança; capturar IDs originais (2..10)
escolher parceiro diferente do líder
para cada outro integrante:
    conferir grupo/líder esperado; expulsar uma vez
    confirmar conjunto restante exato em captura coerente
conferir líder+parceiro; transferir uma vez
confirmar novo líder em duas capturas
conferir grupo; sair uma vez
confirmar ausência de PT em duas capturas
para cada ID original diferente do próprio:
    validar identidade e grupo atual compatível com convites anteriores
    se já presente, não convidar novamente
    solicitar convite uma vez; espaçar solicitações em 100 ms
retornar quantidade de convites solicitados, sem esperar aceitação
```

Consulta de transições: 40 ms; prazo por etapa: 12 s. Próxima ação exige nova leitura. Snapshot original é imutável no plano, inclusive para os expulsos. Apenas o cliente selecionado recebe ações; outros jogadores podem estar em outros computadores. A UI não bloqueia a thread principal e impede simultaneidade entre botão/hotkey. Fechamento cancela os próximos comandos, sem desfazer o que já foi solicitado.

Não reduzir confirmações de transferência/saída para ganhar tempo sem nova evidência. O atraso anterior de até 35 s esperando aceitação foi removido; não reintroduzi-lo como validação obrigatória. A meta de oito expulsões em dois segundos ainda não foi medida com PT cheia.

## Evidências e reprodução

- [Relatório cronológico](ANALISE_REMONTAR_PT.md), seções 12–22: correlação, perfil, leituras/testes reais, temporização, interface e conclusão por convite.
- [Correlação do protocolo](../evidencias/cliente/correlacao-protocolo.json) e [funções Ghidra](../evidencias/cliente/ghidra-comandos/decompiled.c): análise estática. Banco próprio em `investigacao/ghidra/PTBetaStatic.gpr` junto de `.rep`; preparação direcionada, sem análise integral presumida.
- [Teste real de três](../evidencias/dinamica/remontagem-tres-teste-03.jsonl): auxiliares Python executaram uma expulsão, transferência, saída e dois convites; aceitações foram manuais. Não executar novamente como check de rotina.
- [44 testes atuais do núcleo](../evidencias/prototipo/testes-conclusao-convites.json) e [19 da interface](../evidencias/prototipo/interface-conclusao-convites.json): simulados, incluindo conclusão sem aceite e sem ler após o último convite. Não demonstram desempenho de rede ou teste real de dez integrantes.

Na raiz do projeto:

```powershell
dotnet build RemontarPT.sln -c Release
dotnet run --project dotnet/RemontarPT.Tests/RemontarPT.Tests.csproj -c Release
powershell -NoProfile -ExecutionPolicy Bypass -File ferramentas/publicar-prototipo.ps1
```

Publicação: `app/RemontarPT.exe`, copiar pasta inteira; requer .NET Desktop Runtime 10 x64. Não depende de Python, bot ou Ghidra em execução. Preferências: `%LOCALAPPDATA%/RemontarPT/config.json`; arquivos de erro, criados só na falha: `%LOCALAPPDATA%/RemontarPT/logs/`. Sucesso não produz logs/popups. Evidências históricas permanecem preservadas. A interface simulada pode ser validada com `--smoke <arquivo.json>`.

## Próximos passos e limites

1. Teste de PT cheia com acionamento do usuário: conferir oito expulsões, transferência, saída e até nove solicitações, sem obrigar aceites. Medir tempo por etapa antes de otimizar novamente.
2. Diferenciar entrega/rejeição pelo servidor de retorno local se essa confirmação passar a fazer parte do objetivo. A versão atual não comprova entrega de todos os convites.
3. Se o executável mudar, criar novo perfil com evidências próprias; revalidar ponteiros, funções, assinatura/contexto e hashes, preservando o anterior.
4. Escrita direta via WriteProcessMemory é uma capacidade geral documentada na skill, não um recurso implementado/testado neste projeto. Não introduzi-la para editar membros locais ou simular resultado do servidor.
5. Chamadas em threads remotas podem ter dependências de contexto não cobertas pelos testes atuais. Testes reais anteriores até três integrantes não validam toda condição de concorrência ou outra build. Não contornar proteções nem modificar originais.
