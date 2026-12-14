# Remontar PT

Leia explicitamente o [AGENTS.md central](../../AGENTS.md) antes de alterar este repositório, mesmo aberto sozinho no VS Code. Resolva o link a partir deste arquivo, não do diretório corrente. Se não existir, use `PW_WORKSPACE_ROOT/AGENTS.md` quando a variável estiver definida, ou procure `Programas PW/AGENTS.md` entre ancestrais e seus irmãos. Informe se o catálogo estiver indisponível e continue nas partes independentes.

Para engenharia reversa e investigação de funcionalidades do executável, use a skill global `automacao-windows-ghidra`. Leia seu procedimento em `%USERPROFILE%/.codex/skills/automacao-windows-ghidra/SKILL.md`, resolvendo `%USERPROFILE%` pelo perfil do usuário. Os caminhos do Ghidra, do material PW e dos projetos de referência estão no catálogo central.

## Escopo e conhecimento do projeto

Investigação da identificação de personagens/grupos e da função “Remontar Grupo (PT)” do bot, correlacionada com o cliente beta, e protótipo próprio C#/.NET 10 WinForms x64. Comece pelo [guia do protótipo](docs/USAR_PROTOTIPO.md), [relatório](docs/ANALISE_REMONTAR_PT.md) e [README](README.md), que apresentam uso, evidências e reprodução.

- `entradas/binarios/`: amostras originais; não modificar nem executar como parte da análise estática.
- `evidencias/`: inventários, IL/C# reconstruído, Assembly e exportações Ghidra. Identifique o hash antes de reutilizar resultados.
- `investigacao/ghidra/PTBetaStatic.gpr` e `.rep`: banco de trabalho da amostra beta, preparado de forma direcionada; não representa análise integral.
- `ferramentas/`: auxiliares de investigação e teste delimitado. `python ferramentas/validar_evidencias.py` confere a integridade e a consistência das exportações; não testa comportamento ao vivo. `testar_transferencia_saida.py` executa ações reais apenas com `--executar`; não o execute automaticamente como check.

O perfil de endereços do bot apresenta incompatibilidade com o beta analisado. Consulte a seção de limitações do relatório antes de propor leitura ou automação. Preserve os pontos ainda não determinados e os requisitos da próxima etapa; não trate a análise estática como validação operacional.

O usuário confirmou que o bot é de outra versão e não funciona nesta. Trate-o como referência para adaptação ao beta. A seção 12 do relatório correlaciona os quatro comandos com o fonte e as rotinas do beta; os identificadores lógicos coincidem, mas transporte final, contextos e respostas ainda precisam de fechamento. Não confunda essa correlação com um perfil operacional pronto.

## Direcionamento específico do usuário

Para a futura remontagem, o usuário solicitou priorizar leitura e escrita de memória em vez de execução por cliques. Essa preferência específica substitui a recomendação compartilhada de ações exclusivamente pela interface neste projeto. A investigação inicial foi estática e somente leitura; o teste posterior autorizado está delimitado abaixo. Investigue o transporte e a confirmação pelo servidor; não confunda editar a lista local com efetivar uma operação. Preserve a restrição de não contornar mecanismos de proteção e os pontos ainda não validados descritos no relatório.

Após concluir a leitura inicial, o usuário autorizou avançar para um teste controlado de transferência de liderança e saída da PT nos dois processos oferecidos. Essa autorização específica substitui a limitação anterior de somente leitura para esse teste. Identifique novamente processo/personagem/grupo, execute no máximo uma solicitação de transferência, confira a mudança antes de solicitar uma única saída do líder original e interrompa diante de falha ou resultado incerto. Não inclui expulsões, convites, remontagem completa, patches de proteção ou implementação de aplicativo de uso geral. Documente o resultado real e preserve os originais.

Esse teste foi concluído com sucesso no hash beta documentado: transferência de 382720 para 667936 confirmada nos dois clientes, seguida de saída do primeiro e encerramento da PT de dois. Consulte a seção 14 do relatório e os logs antes de qualquer nova tentativa; não repita automaticamente o teste concluído. Isso não valida expulsões, convites, outras versões ou todas as condições de execução.

Em seguida, o usuário solicitou convidar novamente os integrantes originais. Para continuar o teste de dois personagens, use a captura preservada anterior à transferência: 382720 é o emissor e 667936 o único destinatário. Valide novamente identidade/estado e execute no máximo um convite nesse teste, sem repetir transferência/saída, sem controlar a aceitação no segundo processo e sem repetir convite incerto. Envio da solicitação e entrada efetiva são resultados distintos; aguarde a aceitação pelo outro integrante para confirmar a nova PT. Não amplie para expulsões ou operação contínua como efeito desse teste.

Posteriormente, o usuário autorizou explicitamente um novo teste da sequência transferir → sair → convidar, com a PT refeita. Esse segundo teste foi realizado uma única vez: 382720 transferiu para 667936, saiu e convidou 667936; o usuário recebeu/aceitou manualmente e três capturas posteriores confirmaram a nova PT com líder 382720. A seção 16 documenta a confirmação e a interrupção original do monitor em uma leitura transitória de contagem zero. `PartySnapshotPending` representa essa situação; aguardar nova leitura dentro do prazo, sem tratar zero como sucesso/ausência e sem reenviar ação. `verificar_transicao_pt.py` testa essa condição em memória simulada. Não repita o fluxo concluído como check de rotina.

O usuário autorizou depois um teste com três integrantes: preservar a lista original, expulsar um para restarem líder e parceiro, transferir, sair e convidar os dois integrantes originais. A expressão “sobrar 1” refere-se a um integrante além do líder, pois não há transferência possível estando sozinho. Redescubra PIDs/bases/instâncias, valide a PT de três e aja apenas pelo líder original; outros processos são observadores. No teste, no máximo uma expulsão, uma transferência, uma saída e dois convites, sem repetição de operação incerta ou automação do aceite. Preserve logs/snapshot e confira cada mudança antes da próxima ação. Não reutilize PIDs encerrados nem amplie para grupo de dez ou uso contínuo.

O teste de três foi concluído no registro `evidencias/dinamica/remontagem-tres-teste-03.jsonl` (uma expulsão, uma transferência, uma saída, dois convites, nova PT confirmada). Em seguida, o usuário solicitou explicitamente um protótipo .NET com interface básica, acionamento manual e tecla configurável. Essa solicitação autoriza implementar esse protótipo, superando a etapa anterior sem aplicativo. Use `dotnet/`, WinForms/.NET 10 x64, leitura e chamadas às rotinas existentes do perfil beta validado. Não execute remontagens automaticamente ao abrir/testar a interface. Somente o cliente escolhido recebe comandos; outros computadores não são dependências. Manter snapshot original, conferência de transições, cancelamento, bloqueio de concorrência/repetição de hotkey e logs; não contornar proteções nem tratar o protótipo como validado com dez integrantes.

## Protótipo .NET

- `dotnet/RemontarPT.Core/`: modelo/plano, coordenador e leitor/adaptador nativo do hash beta. Não copiar offsets de outra build nem editar a lista local para simular sucesso.
- `dotnet/RemontarPT/`: UI, atalho global e persistência. `app/RemontarPT.exe` é a publicação local; preferências/logs ficam em `%LOCALAPPDATA%/RemontarPT/`.
- `dotnet/RemontarPT.Tests/`: verificações simuladas, sem comandos no jogo; modo `--probe` separado para consulta somente leitura.
- Publicação: `powershell -NoProfile -ExecutionPolicy Bypass -File ferramentas/publicar-prototipo.ps1` (fechar a aplicação antes). Testes: `dotnet run --project dotnet/RemontarPT.Tests/RemontarPT.Tests.csproj -c Release`.

Preserve a seleção por personagem, a configuração anterior se o novo atalho conflitar/cancelar e o acionamento comum do botão/hotkey. Abrir a interface apenas consulta; testes/atualização de clientes não podem iniciar remontagem. Código .NET foi verificado por simulação, leitura real e teste de interface/hotkey; os testes reais de ações até três integrantes foram feitos pelos auxiliares Python. Não confundir essas modalidades.
