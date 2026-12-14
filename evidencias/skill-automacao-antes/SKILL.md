---
name: automacao-windows-ghidra
description: Investigar funcionalidades de executáveis Windows com Ghidra, identificar funções, estruturas, estados e fluxos cliente-servidor, e avaliar ou implementar sua automação. Use para analisar qualquer funcionalidade do elementclient ou de outro aplicativo nativo, com evidências estáticas e validação de estado.
---

# Automação Windows com evidências

Esta é uma skill investigativa genérica. A funcionalidade, o executável e a versão vêm do pedido atual: inventário, equipamento, interface, progressão ou outro sistema não precisam se parecer com um grafo. Nenhum endereço, estrutura ou regra de um caso anterior vale para o novo sem evidência. Ela também atende investigação sem implementação de automação.

Transforme um fluxo manual em uma automação observável, respeitando a etapa solicitada: investigação, protótipo, implementação ou diagnóstico. Investigar não autoriza iniciar tentativas no aplicativo. Use integrações oficiais ou controles acessíveis quando suficientes; reserve engenharia reversa e memória para estados que realmente precisam delas.

## Recursos locais do Perfect World

Para investigações e leitura de dados do PW, localize o workspace `Programas PW` pelo link central do `AGENTS.md` do projeto ou por `PW_WORKSPACE_ROOT`, quando definido. Na instalação local, a pasta fica na Área de Trabalho do usuário; em PowerShell, obtenha essa base com `[Environment]::GetFolderPath('Desktop')`, sem fixar o nome do usuário. Leia o `AGENTS.md` central e consulte apenas as referências pertinentes à tarefa, mesmo quando a aplicação estiver aberta em outro workspace.

Os caminhos abaixo são relativos à raiz de `Programas PW`:

- **Código-fonte de referência:** `Codigos PW/codigo_fonte/source`.
- **Material fornecido do jogo:** `Codigos PW/` (fonte, interfaces/configurações, `elements.data` e executável de referência; confirme a versão de cada entrada antes de interpretar seus registros).
- **Investigações e evidências históricas:** `Ferramentas/Ghidra/investigation`.
- **Banco e integração mantidos pelo Conduíte:** `Projetos/ConduiteDoCosmo/ferramentas/ghidra.psd1` e `Projetos/ConduiteDoCosmo/docs/USAR_GHIDRA.md`. Outros projetos conservam seus próprios bancos e evidências.

Antes de implementar leitores, interpretar campos ou reproduzir fórmulas do jogo, consulte nesse fonte as estruturas, os carregadores e as funções pertinentes. Ele é a referência para as leituras de dados deste trabalho, incluindo funcionalidades além do Conduíte. Reutilize as ferramentas e evidências existentes quando compatíveis com a tarefa; não é necessário compilar o Ghidra para consultar o fonte.

Confirme a existência dos caminhos e leia as instruções `AGENTS.md` aplicáveis aos arquivos consultados. Se o material estiver indisponível, informe a dependência em vez de inventar layouts ou regras. Cite arquivo/linha dos achados e diferencie o comportamento do fonte fornecido daquele confirmado no cliente ou servidor em uso. Preserve os materiais originais e mantenha os artefatos da nova aplicação no workspace da tarefa.

## Selecionar o trabalho necessário

- **Executável, formato ou estado desconhecido:** leia [investigacao-ghidra.md](references/investigacao-ghidra.md). Use Ghidra efetivamente quando solicitado; buscar strings isoladamente não equivale a analisar funções.
- **Implementação Windows:** leia [implementacao-windows.md](references/implementacao-windows.md). Respeite a linguagem existente/escolhida; C# WinForms é uma opção para aplicativo dedicado ao Windows, não um requisito universal.
- **Falha ou teste operacional:** leia [diagnostico-e-validacao.md](references/diagnostico-e-validacao.md). Examine o log atual antes de explicar a parada ou alterar o código.
- **Somente se a tarefa for especificamente o Conduíte:** consulte [caso-conduite.md](references/caso-conduite.md). Para outras funcionalidades, investigue suas próprias evidências; não carregue esse caso como perfil do elementclient inteiro.
- **O usuário pedir agentes especializados:** use [papeis-de-agentes.md](references/papeis-de-agentes.md). A skill não exige delegação nem altera configurações de agentes por conta própria.

## Invariantes que mudam decisões

1. **Identidade antes de offsets.** Registre hash, arquitetura, versão, seções e base de análise. Descubra a base real e aplique RVAs; não trate `0x140000000` como ponteiro do objeto. Revalide o perfil após atualizar o executável.
2. **Preservar os originais.** Separe entradas, evidências, código e logs em pasta própria. Não modifique o executável analisado. O processo desta abordagem é aberto para consulta/leitura; ações usam controles normais da interface. Não acrescente escrita de memória, injeção, pacotes fabricados, alteração de probabilidades ou contorno de proteções.
3. **Separar comando e efeito.** Clique ou Y enviado não confirma sucesso. Defina a mudança esperada de estado/recursos e aguarde sua reconciliação. Diferencie alcançar um nó de ativar/persistir seu efeito.
4. **Não repetir operação incerta.** Uma ação pendente por vez. Timeout, foco perdido, identidade alterada, débito inesperado ou entrada parcial encerram novos comandos; registre o que ficou pendente.
5. **Exibir probabilidades não implica sortear.** Rastreie solicitação, resposta e aplicação do estado. Diferencie fonte fornecida de comportamento confirmado no servidor em execução.
6. **Limites pertencem ao pedido.** Não imponha teto total quando o usuário escolheu executar até esgotar recursos; não retire limites existentes sem autorização. Mesmo sem teto, mantenha parada manual e timeout por operação incerta. Especifique se para quando qualquer recurso acaba ou só quando falta o próximo necessário.
7. **Validar sem gasto primeiro.** Compilação e testes simulados não provam cliques reais. Testes de leitura/UI não iniciam ações. Se houver autorização para consumir recursos, respeite a operação e o orçamento autorizados.

## Conduzir e entregar

Registre precondições, estado observável, ações disponíveis, transições, efeitos persistidos, custos e condições de cancelamento. Para grafos, identifique IDs/arestas e calcule alcançabilidade; ramo inviável só pode ser reiniciado quando a interface permitir.

Separe **comprovado estático**, **observado em execução**, **hipótese** e **não determinado**. Aponte função/VA/RVA e versão, arquivo/linha ou evento de log para cada conclusão. Não invente nomes originais para `FUN_...`, limites de função, estruturas ou comportamento do servidor.

Entregue a etapa solicitada, artefato quando autorizado, instruções de abrir/calibrar/parar, validação realizada e pontos sem teste. Preserve logs nas atualizações e confira se o executável publicado corresponde ao código testado. Esta skill não autoriza ações externas, gastos ou mudanças de configuração além do pedido.
