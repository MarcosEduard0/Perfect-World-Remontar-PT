# Remontar PT

Leia explicitamente o [AGENTS.md central](../../AGENTS.md) antes de alterar este repositório, mesmo aberto sozinho no VS Code. Resolva o link a partir deste arquivo, não do diretório corrente. Se não existir, use `PW_WORKSPACE_ROOT/AGENTS.md` quando a variável estiver definida, ou procure `Programas PW/AGENTS.md` entre ancestrais e seus irmãos. Informe se o catálogo estiver indisponível e continue nas partes independentes.

Para engenharia reversa e investigação de funcionalidades do executável, use a skill global `automacao-windows-ghidra`. Leia seu procedimento em `%USERPROFILE%/.codex/skills/automacao-windows-ghidra/SKILL.md`, resolvendo `%USERPROFILE%` pelo perfil do usuário. Os caminhos do Ghidra, do material PW e dos projetos de referência estão no catálogo central.

## Escopo e conhecimento do projeto

Investigação da identificação de personagens/grupos e da função “Remontar Grupo (PT)” do bot, correlacionada com o cliente beta, e aplicação própria 1.0.0 C#/.NET 10 WinForms x64. Comece pelo [guia de uso](docs/USAR_PROTOTIPO.md), [relatório](docs/ANALISE_REMONTAR_PT.md) e [README](README.md), que apresentam uso, evidências e reprodução.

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

## Aplicação .NET

- `RemontarPT.sln`: entrada do Visual Studio, reunindo os três projetos abaixo. Projeto de inicialização: `RemontarPT`. Build da solução: `dotnet build RemontarPT.sln -c Release`.
- `dotnet/RemontarPT.Core/`: modelo/plano, coordenador e leitor/adaptador nativo do hash beta. Não copiar offsets de outra build nem editar a lista local para simular sucesso.
- `dotnet/RemontarPT/`: UI, atalho global e persistência. `app/RemontarPT.exe` é a publicação local; preferências/logs ficam em `%LOCALAPPDATA%/RemontarPT/`.
- `dotnet/RemontarPT.Tests/`: verificações simuladas, sem comandos no jogo; modo `--probe` separado para consulta somente leitura.
- Publicação: `powershell -NoProfile -ExecutionPolicy Bypass -File ferramentas/publicar-prototipo.ps1` (fechar a aplicação antes). Testes: `dotnet run --project dotnet/RemontarPT.Tests/RemontarPT.Tests.csproj -c Release`.

Preserve a seleção por personagem, a configuração anterior se o novo atalho conflitar/cancelar e o acionamento comum do botão/hotkey. Abrir a interface apenas consulta; testes/atualização de clientes não podem iniciar remontagem. Código .NET foi verificado por simulação, leitura real e teste de interface/hotkey; os testes reais de ações até três integrantes foram feitos pelos auxiliares Python. Não confundir essas modalidades.

A atualização de nick usa o ponteiro UTF-16 em `host+0xd48` do hash beta, validado nos três clientes. Nick é opcional: manter ID/instância como identidade e fallback sem bloquear o cliente. A leitura limita buffer, exige terminador/UTF-16 válido e revalida host/ID/ponteiro. Após revisão solicitada pelo usuário, a versão rápida consulta ações a cada 40 ms e confirma expulsão com uma captura coerente do conjunto restante exato, sem esperar outra amostra idêntica. A próxima ação exige nova leitura; transferência/saída mantêm duas confirmações. Espaçamento de convites é 100 ms. O critério atual de conclusão está abaixo; a espera histórica de aceitação foi removida. Não repetir operação incerta. Meta de oito expulsões em dois segundos não é prazo medido/garantido. Evidências estão na seção 19 do relatório.

## Interface da versão inicial 1.0.0

O usuário solicitou substituir o protótipo por uma versão inicial compacta. A janela principal contém exclusivamente título, dropdown de cliente e botões de hotkey/início, com atualização automática ao abrir a lista. Sem progresso, status, lista de membros, botão Parar ou link de logs. Durante a execução, bloquear entradas concorrentes e mostrar `Remontando...`; fechar continua cancelando os próximos comandos. Preservar nick/ID/PID, seleção e hotkey persistida. Detalhes estão no guia de uso e na seção 20 do relatório.

**Política atual de registros, substituindo a gravação de sucesso dos testes históricos:** manter contexto apenas em memória; criar arquivo exclusivamente quando ocorrer falha, com horário/operação/mensagem/exceção. Não criar log vazio ou registrar sucesso. `ErrorLog` escreve o JSON completo antes de publicá-lo; falhas geram popup nativo objetivo. Registros antigos/evidências são preservados. Não modificar o núcleo da remontagem como efeito de ajustes visuais. A CLI `--smoke` usa backend simulado, sem comandos no jogo.

A apresentação atual do dropdown foi reduzida pelo usuário: somente o nick quando disponível, senão `PID <número>`. Não acrescentar ID, liderança ou contagem ao texto do item. Preservar esses campos internamente e a seleção por ID/instância, sem usar o nick como identidade.


## Critério atual de conclusão e handoff

O pedido mais recente substitui a espera de aceitação dos testes históricos: concluir quando todas as solicitações de convite retornarem, sem aguardar integrantes voltarem e sem erro por PT incompleta. Preserve confirmações de expulsão, transferência e saída, identidade, bloqueio de concorrência e parada diante de chamada incerta. Não envie novos convites automaticamente após falha.

Para continuar a implementação ou reutilizar o acesso à memória, comece pelo [handoff técnico](docs/HANDOFF_MEMORIA.md). Ele distingue ReadProcessMemory, chamadas existentes via CreateRemoteThread e escrita direta não implementada. A skill global contém o procedimento reutilizável em `references/memoria-windows.md`; endereços específicos ficam neste projeto. Testes de build/UI continuam sem comandos no jogo.
