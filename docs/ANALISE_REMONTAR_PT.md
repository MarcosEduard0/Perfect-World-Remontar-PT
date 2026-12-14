# Investigação: identificação de personagens e remontagem de PT

**Data:** 13/12/2026. **Etapas:** investigação estática, captura somente leitura (seção 13), testes reais autorizados com dois (14–16) e três integrantes (17) e protótipo .NET solicitado posteriormente (18). O bot antigo não foi executado. A publicação é um protótipo, com os limites de validação descritos abaixo.

## 1. Resultado principal

A lógica de `remontarPT` foi recuperada do IL do bot. Ela captura IDs, verifica a liderança inicialmente, conserva o último ID da lista como parceiro, expulsa os demais e solicita transferência, saída e novos convites usando intervalos fixos. **A rotina não reconcilia cada solicitação com a atualização do grupo.**

O caminho de ação encontrado usa `PacketSender`, escrita de memória e execução remota no cliente. Não é automação dos controles normais da interface. Por direcionamento posterior do usuário, a arquitetura proposta prioriza investigação de interação por memória; os endereços e o transporte encontrados não constituem uma implementação validada para o beta.

**O usuário confirmou que o bot pertence a outra versão e não funciona neste cliente.** A diferença é esperada nesta investigação de adaptação: o bot é referência de comportamento e transporte; o beta é o alvo. A análise estática mostra por que não se devem transportar seus endereços: a constante antiga de envio aponta, no beta, para conversão de tipos `GNET::Rpc::Data` / `GNET::GFactionHostile` e cópia de campos. Outros acessos a campos também diferem. A seção 12 amplia a correlação com o fonte do servidor e identifica as quatro solicitações no beta.

## 2. Identidade dos arquivos e ferramentas

| Arquivo | Identidade |
| --- | --- |
| `entradas/binarios/Bot onmyown.exe` | 674.304 bytes; PE32+ AMD64; CLR/.NET Framework 4.8, WinForms; produto declarado `Bot onmyown 178`, versão `1.0.0.0`. SHA-256 `2cfb11844bde53050565c7c5009d1c92016a80ddb46c0b65d45ebdc8b7c81626`. |
| `entradas/binarios/elementclient_64_beta.exe` | 30.616.528 bytes; PE32+ AMD64 nativo; versão declarada `1,0,0,8906`; base PE preferida `0x140000000`. SHA-256 `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`. |

Inventários completos: [bot.json](../evidencias/inventario/bot.json), [cliente-beta.json](../evidencias/inventario/cliente-beta.json). As versões vêm dos recursos PE, não de teste operacional.

Ferramentas efetivamente usadas: Ghidra **11.0.3**, JDK 17, ILSpy CLI **11.3.0.10298**, Python/pefile e scripts de extração estática. O ILSpy leu metadados e IL; não foi usado `Assembly.Load` nem executado o bot. As classes C# em `evidencias/bot/` são reconstruções do decompilador, não o código-fonte original. Métodos do cliente mantêm os nomes automáticos `FUN_...`; os papéis abaixo são interpretações sustentadas pelas referências indicadas.

### Reutilização e limites do projeto Ghidra

Foi comparado o beta com a referência preservada no Conduíte (`1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795`). As **nove seções** têm os mesmos bytes e RVAs, inclusive `.text`, `.rdata`, `.data` e `.pdata`. O hash completo é diferente: igualdade de seções não equivale a identidade do arquivo nem de todas as dependências externas. Evidência: [comparacao-secoes.json](../evidencias/inventario/comparacao-secoes.json).

A consulta somente leitura ao banco anterior não resolveu as âncoras de grupo; seu log e a saída vazia foram preservados. Portanto, foi importada a própria amostra beta em **`investigacao/ghidra/PTBetaStatic.gpr`**, com sua pasta `.rep`.

A preparação foi direcionada: referências RIP-relativas a strings, RTTI/vtables e registros de início/fim/unwind de `.pdata` justificaram os alvos. Foram criadas/exportadas **55 funções na primeira passagem e 11 na segunda** no banco novo. Não houve análise automática integral do executável; `-noanalysis` foi acompanhado de preparação explícita dessas funções, e não tratado como análise completa. Candidatos sem justificativa de limites não foram promovidos arbitrariamente a funções. Há avisos de decompilação e blocos/funclets que exigem cautela; Assembly e limites estão nas exportações.

No aprofundamento de transporte, duas passagens adicionais criaram **4 e 2 funções**, totalizando **72 funções distintas** preparadas/exportadas. As novas exportações incluem funções anteriores para comparação; seus totais de 5 e 7 não devem ser somados como funções novas. Logs: `analise-transporte.log` e `analise-transporte-complemento.log`.

Evidências: [preparacao.json](../evidencias/cliente/preparacao.json), [comandos-interface.json](../evidencias/cliente/comandos-interface.json), [primeira exportação](../evidencias/cliente/ghidra/decompiled.c), [exportação de comandos](../evidencias/cliente/ghidra-comandos/decompiled.c), [log de importação/análise](../investigacao/ghidra/analise-pt-beta.log), [log da segunda passagem](../investigacao/ghidra/analise-comandos.log).

## 3. Associação entre processo e personagem — confirmado estático

`Pet_Auto_MS.EncotrarProcesso.ClientWindows` enumera janelas com a classe **`ElementClient Window`**, por `FindWindowEx`, e obtém o PID com `GetWindowThreadProcessId`. Em seguida lê o nome pela cadeia do perfil `att`; se o texto estiver vazio, usa o título da janela. O item `ClientWindow` conserva o PID e o rótulo, e `ToString()` devolve o nome para a lista da UI.

Um detalhe importante: no construtor encontrado, o parâmetro/propriedade chamado `hwnd` recebe um **handle de processo obtido por OpenProcess**, não o HWND enumerado. Não se deve reutilizar esse nome como prova do tipo de handle. `JogadorUI` obtém separadamente `ProcessoId.MainWindowHandle` para sua associação à janela.

`JogadorUI` reúne `ClientWindow`, `Process`, `Memoria64`, `ArrayInventory`, `PacketSender` e os controles de seleção. O personagem principal é aquele cujo `RadioPrincipal` está marcado; o despacho da remontagem ainda exige `CheckSecundario.Checked` nesse item. O principal escolhido na UI não é automaticamente o líder: a rotina compara os IDs lidos antes de começar.

O nome é lido em **30 bytes UTF-16LE**, isto é, um buffer de até 15 unidades UTF-16. `JogadorUI.LerNomeDoPersonagem` corta no primeiro NUL e retorna `Desconhecido` em exceção; o enumerador tem comportamento diferente, sem essa mesma normalização explícita. O nome pode ser truncado; não deve servir de identidade única. A lógica usa IDs numéricos para as operações de grupo.

Fontes locais: [EncotrarProcesso.cs](../evidencias/bot/Pet_Auto_MS.EncotrarProcesso.cs), [ClientWindow.cs](../evidencias/bot/Pet_Auto_MS.ClientWindow.cs), [JogadorUI.cs](../evidencias/bot/JogadorUI.cs), linhas 114–130; [Memoria64.cs](../evidencias/bot/Read_Write_ProcessMemory.Memoria64.cs), linhas 369–390 e 429–468.

### Perfil codificado no bot, não validado em execução

Base absoluta declarada: **`0x141c78ac8`** (`att.BaseAdr`). O leitor dereferencia um ponteiro de 64 bits a cada passo da cadeia e, ao fim, lê o campo pedido. Os números abaixo descrevem **o que o bot tenta ler**, não um perfil homologado para o beta:

| Dado | Cadeia de deslocamentos a partir de `att.BaseAdr` |
| --- | --- |
| Nome | `0x38 → 0x78 → 0xd68 → 0`; leitura final de 30 bytes UTF-16LE. |
| ID próprio | `0x38 → 0x78 → 0x958`; inteiro de 32 bits. |
| ID do líder | `0x38 → 0x78 → 0xe48 → 0x8`; inteiro de 32 bits. |
| Quantidade do grupo | `0x38 → 0x78 → 0xe48 → 0x28`; inteiro de 32 bits. |
| Vetor | `0x38 → 0x78 → 0xe48 → 0x20 → 0`; slots de ponteiros com passo de 8 bytes. |
| ID do integrante | Para cada slot, dereferencia o ponteiro e lê `+0x18`. |

Não foi identificado nesse caminho ajuste por base real do módulo/ASLR, seleção por hash ou conferência de versão. `ReadMam` cria buffer zerado, solicita `PROCESS_ALL_ACCESS`, lê e devolve a contagem de bytes; os helpers mostrados não exigem leitura completa antes de converter valores. Uma leitura malsucedida pode parecer um valor zero. Evidência: [att.cs](../evidencias/bot/Auto_Target.att.cs), [ArrayInventory.cs](../evidencias/bot/inventario/Flay_Haker.ArrayInventory.decompiled.cs), linhas 29–40.

## 4. Grupo, preservação da lista e fluxo — confirmado estático

`ArrayInventory.ArrayPT` limpa sua lista auxiliar, lê a contagem, percorre os slots e cria objetos `ArrayPT` com endereço do slot e ID. Não obtém o nome de cada integrante nessa função, não impõe explicitamente o máximo de 10 e não deduplica IDs.

Em `remontarPT`, o `Select(x => x.id).ToList()` cria uma **cópia dos IDs**. Ela permanece em variáveis locais/closures durante a sequência, independente da lista auxiliar e de mudanças posteriores no grupo. Não é uma gravação durável em arquivo: fechamento/falha do processo perde essa captura.

Fluxo de [Form1.cs, linhas 3331–3360](../evidencias/bot/Auto_Target.Form1.cs):

1. Lê ID próprio e ID do líder, e captura os IDs do grupo.
2. Retorna sem prosseguir se o principal não for líder ou se houver menos de dois IDs.
3. Escolhe **`Last()`** como parceiro; preserva o próprio ID e esse último ID.
4. Solicita expulsão de cada outro ID, com **100 ms após cada solicitação**.
5. Se o parceiro for diferente do próprio ID: solicita transferência da liderança, espera **300 ms**, solicita saída e espera **300 ms**.
6. Para cada ID original diferente do próprio, espera **1.000 ms antes** de enviar o convite. O parceiro também entra nessa lista.

**Caso de borda:** se o último ID for o próprio personagem, a rotina pode expulsar todos os outros e depois pular transferência, saída e convites. Não há escolha explícita de um parceiro `!= self` antes das expulsões. A ordem do vetor não deve ser assumida como contrato estável.

Para uma captura com dez IDs únicos que inclua o próprio e tenha outro ID por último, a intenção é oito expulsões e nove convites. As esperas explícitas somam aproximadamente **10,4 s**, além do tempo de execução dos helpers, agendamento e eventuais bloqueios. Isso não é garantia de prazo nem de sucesso.

### Pseudocódigo conceitual recuperado

```text
eu = ler_id_proprio()
lider = ler_id_lider()
originais = copiar_ids_da_lista_do_grupo()
se lider != eu ou tamanho(originais) < 2: retornar

parceiro = ultimo(originais)
para id em originais, excluindo eu e parceiro:
    solicitar_expulsao(id)
    esperar(100 ms)

se parceiro != eu:
    solicitar_transferencia(parceiro)
    esperar(300 ms)
    solicitar_saida()
    esperar(300 ms)
    para id em originais, excluindo eu:
        esperar(1.000 ms)
        solicitar_convite(id)
```

Esse pseudocódigo descreve a lógica observada no IL; não implementa transporte, injeção ou pacotes e não representa uma versão robusta recomendada.

## 5. Hotkey e integração com a UI — confirmado estático

- `txt_remontarpt_KeyDown` salva `e.KeyCode` em `remontarpt` e chama `SalvarTeclas`.
- `Hotkey.ini`, relativo ao diretório de execução, usa a chave **`RemontarGrupo=`**. A leitura usa `Enum.TryParse<Keys>`.
- `Hotkey(14)` registra o código com `RegisterHotKey(Handle, 14, 0, tecla)`. O botão `Ativar Bot` chama esse registro.
- `WndProc` recebe `WM_HOTKEY` (`786`, hexadecimal `0x312`), identifica `WParam == 14` e chama `remontarPT` diretamente, após validar principal selecionado/marcado.
- **`MontarPT` é outra rotina**, ligada à chave `MontarPT=` e ao identificador 6. Não confundir seus controles com a remontagem.
- `cb_remontar` recebe o texto “Remontar Grupo (PT)” e é marcado na ativação, mas **não foi encontrado como condição no despacho de `remontarPT`**. Marcação visual não comprova bloqueio funcional.
- O retorno booleano de `RegisterHotKey` não é conferido nesse método; não há `MOD_NOREPEAT` no registro. Alterar a tecla na textbox salva a configuração, mas esse evento não mostra atualização imediata do registro já ativo.
- `DesregistrarHotkeys` percorre apenas IDs 15–23; não demonstra a liberação do ID 14 no fluxo examinado.

Fontes: `Form1.cs:1780–1823, 1866–1871, 1940–1948, 2060–2064, 2125–2130, 4038–4053, 4110–4113, 5229–5234, 5479–5491`.

## 6. Como o bot aciona o jogo e como espera resultados

A cadeia ligada à remontagem é:

```text
WndProc → remontarPT → PacketSender.{ExpulsarDoGrupo,Entregarlider,SairDoGrupo,SendGroup}
        → preparação/escrita remota → sendPacket → thread remota → espera da thread
```

`PacketSender` aloca buffers no processo, escreve argumentos e código, e usa `CreateRemoteThread`. `MemFunctions.WaitForSingleObject` espera com `uint.MaxValue` e ignora o retorno no wrapper. **Esperar a thread terminar não confirma aceitação pelo servidor, expulsão, liderança transferida, saída ou convite aceito.**

Não há no corpo recuperado de `remontarPT`:

- releitura do grupo após cada ação;
- confirmação de resposta do servidor ou reconciliação de diferenças na lista;
- tentativas adicionais explícitas, timeout de operação, cancelamento ou recuperação de falha parcial;
- proteção explícita contra IDs inválidos, duplicados e mudanças do item/PID/personagem selecionado durante a sequência.

A chamada é síncrona em `WndProc`; os `Sleep` e a espera remota podem bloquear a UI. Mensagens de hotkey repetidas podem ficar na fila; não há guardião de operação em curso nesse caminho. Não foi demonstrado em execução como o processo se comporta nesses casos.

O bot possui uma rotina separada `AceitarGrupoAutomatico`, que pode operar clientes secundários marcados: verifica ausência de grupo e um indicador de convite, solicita aceitação e dorme 100 ms. Ela não faz parte da confirmação sequencial de `remontarPT`, depende de outro checkbox e não controla personagens que não estejam nesses processos. **Enviar nove convites não equivale a reconstituir uma PT de dez membros.**

Fontes: [PacketSender.cs](../evidencias/bot/PerfectWorld.PacketSender.cs), linhas 976–994, 1062–1082 e 2074–2125; [MemFunctions.cs](../evidencias/bot/MemFunctions.cs), linhas 101–108; `Form1.cs:5711–5733`.

### Dependências e restrições do caminho analisado

- Bot gerenciado x64, WinForms/.NET Framework 4.8, APIs Windows de janelas/hotkey e acesso a processos. O acesso amplo solicitado pode falhar; não foi validado em execução.
- A leitura depende da estrutura de memória e dos endereços do perfil `att`; a ação depende de um destino interno compatível. Não basta ter um processo com o mesmo nome de arquivo.
- O estado definitivo depende das respostas do cliente/servidor e da participação dos outros integrantes. As pausas do bot não demonstram essas transições.
- Há outras funcionalidades/classes no executável. Não foi comprovada dependência de DLL externa específica para a remontagem nem investigado o funcionamento completo dessas outras funcionalidades. Isso permanece fora do escopo.

## 7. Correlação com o cliente — Ghidra efetivamente executado

Todos os VA são estáticos e pertencem ao hash beta desta investigação. RVA = VA menos `0x140000000`; não são endereços de um processo em execução.

| VA / RVA | Achado e sustentação |
| --- | --- |
| `0x14008e720` / `0x08e720` | Inicialização de registros de comandos. Associa strings a ponteiros de handlers; permite relacionar `GroupLeave`, `MakeLeader` e `Kick` sem inventar nomes originais das funções. |
| `0x14076ffc0` / `0x76ffc0` | Handler registrado para **`GroupLeave` e `GroupDisband`**. Há caminho direto e caminho condicionado de confirmação. |
| `0x1407701f0` / `0x7701f0` | Handler de **`MakeLeader`**. Obtém o ID do contexto e segue para solicitação ou diálogo de confirmação. |
| `0x1407700c0` / `0x7700c0` | Handler de **`Kick`**, também com caminho de confirmação condicionado. |
| `0x140cfe5c0` / `0xcfe5c0` | String `c2s_SendCmdTeamInvite, host = %d, id = %d`; constrói a solicitação e chama a rotina interna em `0x140e0d010`. A exportação documenta o caminho; não foi chamado remotamente. |
| `0x140aa3e20` / `0xaa3e20` | String `CECHostPlayer::OnMsgHstTeamInvite`; processamento de convite recebido. O ID do host aparece em `+0x948`, diferente do `+0x958` codificado no bot. |
| `0x140a9f0c0` / `0xa9f0c0` | Referência `CECTeamMan::OnMsgHstJoinTeam`; resolve/cria objeto de equipe e grava ponteiro em `param_1+0xe28`, contra `+0xe48` do perfil do bot. O encadeamento até host/PT foi posteriormente validado em processos reais nas seções 13 e 17. |
| `0x140d4fb30` / `0xd4fb30` | String `CECTeam::UpdateTeamData`; atualização da coleção de membros. |
| `0x140774970` / `0x774970` | Referência `CDlgTeamStateHint::OnTick`; percorre a coleção com contagem `+0x28`, vetor `+0x20`, passo de 8 e ID de membro `+0x18`. Corrobora o formato local do vetor descrito no bot, sem validar sua raiz. |
| `0x140d4eff0` / `0xd4eff0` | Construtor candidato de membro, confirmado pela vtable RTTI `CECTeamMember`; grava o ID recebido em `+0x18`. |
| `0x140e76630` / `0xe76630` | Destino codificado em `att.packet`. Neste beta faz conversão de tipos e cópia de campos; referências RTTI são `.?AUData@Rpc@GNET@@` e `.?AVGFactionHostile@GNET@@`. **Não sustenta a hipótese de ser o emissor de pacotes desse cliente.** |

Os campos `+0x20/+0x28/+0x18` representam a estrutura local em memória; não são um layout de pacote de rede. Sem tipos completos, nomes/assinaturas inferidos pelo decompilador e blocos `.pdata` secundários não devem ser tratados como API pronta.

Fontes: `evidencias/cliente/ghidra/{targets.tsv,assembly.txt,decompiled.c,calls.tsv}` e a pasta equivalente `ghidra-comandos/`. A associação entre nome do comando e handler está separada em [comandos-interface.json](../evidencias/cliente/comandos-interface.json), derivada de `FUN_14008e720`. RTTI e justificativas dos alvos estão em `preparacao.json`. O cruzamento entre a constante do bot e os descritores RTTI lidos diretamente do PE está registrado em [compatibilidade-bot-beta.json](../evidencias/cliente/compatibilidade-bot-beta.json).

### Endereços IL relevantes do bot

São **tokens e RVAs de corpos CIL no arquivo**, não endereços nativos JIT. A base PE preferida é `0x140000000`, mas não se deve chamar esses corpos como funções nativas.

| Método | Token | RVA |
| --- | --- | --- |
| `Form1.remontarPT` | `0x060001d2` | `0xb968` |
| `Form1.WndProc` | `0x06000181` | `0x91dc` |
| `Form1.Hotkey` | `0x0600017c` | `0x8dfc` |
| `Form1.txt_remontarpt_KeyDown` | `0x0600024d` | `0xeb94` |
| `Form1.SalvarTeclas` | `0x06000219` | `0xd784` |
| `Form1.CarregarTeclas` | `0x0600021a` | `0xd970` |
| `ArrayInventory.ArrayPT` | `0x060002bb` | `0x1840c` |
| `Memoria64.ReadMultPointAddres` | `0x0600011c` | `0x6f7c` |
| `PacketSender.sendPacket` | `0x060000bd` | `0x5bac` |

Tabela original: [MethodDef.txt](../evidencias/bot/MethodDef.txt). IL principal: [Bot_onmyown.il](../evidencias/bot/il-remontar/Bot_onmyown.il), corpo com 299 bytes. Os helpers/closures relevantes também foram exportados em `evidencias/bot/il/`; índice em [metodos-foco.json](../evidencias/bot/metodos-foco.json).

## 8. Fonte de referência do workspace

Foram consultados `Codigos PW/codigo_fonte/source/cgame/gs/`:

- `config.h:54`: `TEAM_MEMBER_CAPACITY` é 10 **nessa fonte**.
- `playerteam.h:108–133`: distingue solicitações locais de convite, saída, expulsão e mudança de líder das mensagens recebidas de confirmação/alteração do estado.
- `playerteam.cpp:898–916`: saída do líder escolhe comportamentos diferentes conforme quantidade de membros.
- `playerteam.cpp:916–945`: expulsão remove membro e pode encerrar o grupo quando sobra um.
- `playerteam.cpp:1225–1255`: mudança de líder tem estado/timeout próprios, aguarda notificação e envolve `RebuildInstanceKey` nessa fonte.

Essas referências ajudam a entender por que a sequência depende do servidor e pode afetar instâncias. **Não comprovam reset da dungeon, tempos, regras ou capacidade do servidor em produção.** O fonte fornecido não foi identificado como o fonte exato dos dois executáveis. O limite de dez também foi informado pelo usuário; a rotina do bot não o valida explicitamente.

## 9. Classificação das conclusões

| Classe de evidência | Resultado |
| --- | --- |
| **Comprovado estático** | Classes/métodos, associação janela→PID, leitura de nomes/IDs, snapshot dos IDs, escolha de `Last()`, hotkey 14, sequência e esperas, uso de memória remota/threads, handlers nativos e descompasso do destino de envio. |
| **Observado em execução** | Captura de identidade/líder/integrantes (13), transferência/saída (14), reconvite e nova PT de dois (16), expulsão e nova PT de três (17), todos com evidências de estado. Protótipo .NET: leitura real e UI/hotkeys verificados sem disparar ações (18). Sem execução do bot antigo, patches ou automação do aceite. |
| **Contexto informado pelo usuário** | O bot é de outra versão e não funciona nesta. O objetivo é compreender e adaptar o mecanismo para o beta, não demonstrar compatibilidade entre as amostras. Não foi feita reprodução operacional desse relato. |
| **Não determinado** | Build original exata do bot, compatibilidade completa entre fonte e servidor em uso, atualizações de perfil em outros componentes, nomes dos integrantes remotos na apresentação, PTs maiores que três em execução real, recusas/expiração/desconexões, reset da instância e cobertura de todas as condições de erro. O nick local foi fechado na seção 19. |

## 10. Viabilidade e arquitetura proposta

**Direção solicitada pelo usuário: leitura e escrita de memória, priorizando rapidez e independência dos cliques. As quatro operações foram demonstradas no beta nos testes de dois/três integrantes (14–17), e há um protótipo .NET (18).** Isso não homologa PTs de dez, outras versões ou todas as condições de falha. O fluxo de IDs/snapshot e o transporte do bot são referências de investigação; seus endereços não devem ser transplantados para esse beta.

Escrever na coleção local do grupo não equivale a expulsar um integrante no servidor. No bot, as escritas preparam dados/código para executar solicitações internas; não são uma simples edição da lista. A investigação precisa separar leitura do estado, preparação de solicitações, execução no cliente e aplicação da resposta do servidor. Menor sobrecarga da interface é plausível; latência, ordenação e confirmação do servidor continuam existindo. Não houve benchmark comparativo.

Esta direção substitui, neste projeto, a recomendação anterior de executor por cliques. A etapa inicial foi de análise e leitura; testes e protótipo foram autorizados pelo usuário em seguida. Não foi autorizado contornar mecanismos de proteção. A implementação permanece um protótipo, sem homologação para todas as condições de uso.

Uma implementação Windows pode aproveitar os padrões de leitura, identidade e reconciliação dos projetos Conduíte/Astrolábio, preservando as diferenças desta funcionalidade. C#/WinForms ou WPF é uma opção coerente com o ecossistema, não uma imposição de linguagem.

```mermaid
flowchart TD
    Entrada[Interface, hotkey e parada] --> Coordenador[Coordenador: uma operação por vez]
    Leitor[Leitor de estado: perfil por hash] --> Snapshot[Snapshot imutável dos IDs]
    Snapshot --> Coordenador
    Coordenador --> Plano[Planejador de etapas e condições]
    Plano --> Coordenador
    Coordenador --> Executor[Adaptador de chamadas internas do perfil beta]
    Executor --> Cliente[Cliente do jogo]
    Cliente --> Leitor
    Coordenador --> Registro[Eventos e motivos de parada]
```

Responsabilidades:

1. **Identidade:** PID escolhido, horário de início, módulo/base real, arquitetura/hash e identidade estável do personagem. Não escolher silenciosamente outro processo e não usar o nome como chave única.
2. **Leitura:** obter snapshot coerente de ID, líder e membros; validar leituras completas, ponteiros, contagens e IDs únicos. Ajustar RVAs à base real. Esses campos foram validados no hash beta; nomes, outras builds e estados adicionais continuam pendentes.
3. **Planejamento:** escolher um parceiro explicitamente diferente do líder; preservar lista de IDs e nomes apenas para apresentação; detectar grupo alterado antes de qualquer ação.
4. **Adaptador de interação por memória:** usar o caminho de solicitações identificado no perfil, verificando versão, contexto e argumentos. Escrita de dados, chamada de função e envio são mecanismos distintos. As quatro rotinas foram exercitadas pelos auxiliares; a implementação .NET está no protótipo da seção 18. Isso não constitui uma API oficial nem homologa chamadas concorrentes/contínuas.
5. **Reconciliação:** após cada expulsão, aguardar remoção do ID; após transferência, confirmar líder esperado; após saída, confirmar ausência do grupo no cliente principal; distinguir convite enviado de integrante efetivamente reunido. Aceitação pode exigir ação dos demais usuários.
6. **Parada:** cancelamento, janela/PID/personagem alterado, leitura inválida, tempo de operação esgotado ou estado inesperado impedem novos comandos. Não reenviar automaticamente uma operação incerta. Exibir o estado parcial e a lista original para recuperação manual.
7. **Configuração/registro:** hotkey registrada e liberada explicitamente, tratamento de conflito, supressão de repetição e bloqueio de nova execução enquanto houver operação ativa. Logs sem bloquear a UI e sem acesso amplo desnecessário ao processo.

A preferência por leitura/escrita não elimina a validação de identidade, estado e respostas. Os handlers internos encontrados ainda não constituem pontos de chamada homologados. Não se propõe modificar verificações de proteção ou editar o estado local para simular sucesso.

### Etapas de validação e pontos pendentes

1. Fechar estaticamente a raiz do host, o ponteiro do grupo, o líder e os nomes no hash beta; comparar com perfis existentes sem transplantar constantes.
2. A validação inicial **somente leitura** dos dois PIDs oferecidos foi realizada e está na seção 13. Continuam pendentes troca de personagem, nomes longos, diferentes ordens e reinício do cliente.
3. Prosseguir na correlação estática entre o transporte do bot e as rotinas do beta, fechando o destino correto e as transições de estado. Se posteriormente for necessária análise dinâmica, definir separadamente sua finalidade, requisitos, participantes de teste e operações exatas antes de executar escritas ou chamadas. Não executar o bot desconhecido em produção como instrumento de medição.
4. Validar o efeito no ciclo da dungeon separadamente da simples remontagem. O cliente e a fonte fornecida não bastam para provar a regra do servidor em uso.
5. Só depois, com autorização para automatizar, implementar máquina de estados e testes simulados de falha/timeout/reordenação. Esta etapa não construiu um aplicativo.

## 11. Reprodutibilidade e alcance

- `ferramentas/exportar_bot.py`: lê o bot com ILSpy e exporta tipos/tabelas. As classes grandes hospedam vários eventos; as conclusões deste documento foram limitadas ao caminho de grupo.
- `ferramentas/alvos_cliente.py`: registra strings, referências e candidatos `.pdata` em JSON/TSV.
- `ferramentas/analisar-cliente.ps1`: importação inicial em banco novo. Não sobrescreve banco existente. A segunda passagem está documentada nos alvos e no log próprios; novas consultas a esse banco devem usar somente leitura quando não houver alteração de análise justificada.
- `ferramentas/PrepareParty.java`: preparação direcionada no banco de trabalho, não usada para modificar os executáveis.
- `python ferramentas/validar_evidencias.py`: confere os hashes atuais, identidade e resolução das 72 funções distintas exportadas, extração de IL, logs e links, e cruza o destino codificado com os descritores RTTI. Também confere o registro de correlação dos quatro comandos e os hashes dos fontes consultados. Resultado em [validacao-estatica.json](../evidencias/validacao-estatica.json); os avisos do decompilador são contabilizados, não interpretados como validação operacional.
- Exportações guardam funções, VA/RVA, Assembly, chamadas e descompilação; sua presença não significa análise completa ou homologação de comportamento do servidor.

Os hashes dos executáveis foram conferidos novamente ao concluir. As entradas originais foram preservadas. Nenhuma regra de jogo/proteção foi alterada e nenhuma nova aplicação foi implementada.

## 12. Aprofundamento: bot antigo → fonte do servidor → cliente beta

**Contexto confirmado pelo usuário em 13/12/2026:** o bot pertence a outra versão e não funciona nesta. A incompatibilidade de endereços é uma premissa de adaptação. O mecanismo pode ser compreendido e correlacionado sem executar o bot antigo.

### Solicitações lógicas correlacionadas — comprovado estático

| Operação | Bot antigo / enum no fonte / código lógico no beta | Rotina do beta (VA / RVA) | Despacho no fonte `cgame/gs/playercmd.cpp` |
| --- | --- | --- | --- |
| Convidar | `TEAM_INVITE`, 27 (`0x1b`) | `0x140cfe5c0` / `0xcfe5c0` | 1969–1999: valida tamanho, impede autoconvite, exige jogador no plano e chama `_team.CliInviteOther`. |
| Expulsar | `TEAM_KICK_MEMBER`, 31 (`0x1f`) | `0x140cfe630` / `0xcfe630` | 2060–2074: valida tamanho, obtém ID e chama `_team.CliKickMember`. |
| Transferir liderança | `TEAM_CHANGE_LEADER`, 72 (`0x48`) | `0x140cfe430` / `0xcfe430` | 3146–3160: valida tamanho e chama `TeamChangeLeader`; `player_imp.h:3027` encaminha para `_team.CliChangeLeader`. |
| Sair | `TEAM_LEAVE_PARTY`, 30 (`0x1e`) | `0x140cfe690` / `0xcfe690` | 2036–2049: valida tamanho e chama `_team.CliLeaveParty`. |

O fonte define cabeçalho de comando com `unsigned short` em `common/types.h:360–366` e estruturas sem padding em `common/protocol/c2s_source.h:7,269–297,589–593`: ID inteiro para convite/expulsão/transferência e apenas cabeçalho para saída. Os tamanhos observados nas solicitações do bot e nas rotinas do beta são 6, 6, 6 e 2 bytes, respectivamente. Isso descreve o comando lógico antes do encapsulamento, não o datagrama completo.

`playercmd.cpp` inclui `<common/protocol.h>`; esse arquivo inclui `protocol/c2s_header.h` e `protocol/c2s_source.h`. A correlação usa essa cadeia, não a cópia de cabeçalhos em `gs/instance/protocol/`. Os handlers consultados verificam também a configuração Lua `PATTY_DISTABLE_TAGS`; mensagens de rejeição e restrições do servidor continuam fazendo parte do comportamento. Não se propõe removê-las.

Evidências: [correlacao-protocolo.json](../evidencias/cliente/correlacao-protocolo.json), com hashes dos fontes e comparação automática dos quatro identificadores; [exportação ampliada](../evidencias/cliente/ghidra-transporte-complemento/decompiled.c) e respectivos `assembly.txt`, `targets.tsv`, `calls.tsv`. O script [correlacionar_protocolo.py](../ferramentas/correlacionar_protocolo.py) reproduz a comparação a partir dos arquivos.

### Caminho de envio no beta — comprovado estático, alcance parcial

As quatro rotinas encaminham suas solicitações para `FUN_140e0d010` (RVA `0xe0d010`), com contexto lido de `global[0x141becd78]+0x40`. Esse contexto não foi validado em processo real. A rotina copia os dados para um objeto temporário; quando o byte do contexto em `+0x4e0` está ativo, chama o alvo `0x140df6140` com o identificador de 16 bits e substitui esse campo pelo retorno. Em seguida encaminha o objeto a `FUN_140e0d1c0` (RVA `0xe0d1c0`).

**Não concluir que os quatro números acima são necessariamente os identificadores finais transmitidos na rede.** A finalidade e a tabela/algoritmo da transformação condicional não foram fechados. Esse alvo não tinha limites `.pdata` encontrados e não foi promovido arbitrariamente a função. Não houve alteração dessa condição ou de mecanismos de proteção.

`FUN_140e0d1c0` contém verificações de estado e filtros cujos significados ainda não estão fechados; no caminho de envio consulta contexto `+0x148` e identificador `+0x150`, então chama `0x140e0c090`. Não foram rastreados integralmente serialização, sessão, criptografia, socket e recepção correspondente. Sua resposta local não demonstra execução da operação no servidor.

O handler de interface de saída passa por `FUN_1407705e0`: compara o líder do grupo em `+0x8` com o ID próprio em `+0x948`. No ramo de igualdade abre mensagem e retorna; no outro ramo chega à solicitação `FUN_140cfe690`. Isso reforça a necessidade de confirmar a transferência antes de solicitar saída. Não foi determinada a tradução exata da mensagem apresentada.

### Respostas no fonte e limites da adaptação

O fonte separa solicitações de notificações: `player_dispatcher.cpp:783–801` constrói `team_member_leave`/`team_leave_party` e chama `send_ls_msg`; `2343–2349` faz o mesmo para `change_team_leader`. Os enums em `common/protocol/s2c_header.h:106–113,247` incluem convite, entrada, saída de membro, saída do grupo, novo membro e mudança de líder. O ID de uma resposta não deve ser inferido do ID da solicitação.

A lógica de liderança/expulsão/saída em `playerteam.cpp`, descrita na seção 8, conecta essas operações ao estado do servidor. Entretanto, a correspondência completa entre **cada resposta**, seu dispatch no beta e os campos finais atualizados continua pendente. A igualdade dos quatro comandos lógicos não prova que todo o protocolo ou toda a versão do fonte corresponda à produção.

O avanço permite separar o trabalho de adaptação: reaproveitar a sequência e os significados das quatro ações; redescobrir leitura de objetos/contextos e transporte na versão alvo; fechar aplicação das respostas; então avaliar um protótipo por memória. Até este aprofundamento estático não houve comandos reais. O teste posterior autorizado de duas operações está na seção 14.

## 13. Validação inicial em processos reais — somente leitura

Em 13/12/2026, o usuário ofereceu dois clientes próprios na mesma PT. O hash do executável em disco correspondeu ao beta analisado, e a base dos dois módulos era `0x140000000`. Foram usados apenas direitos de consulta limitada e leitura (`PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_VM_READ`), com verificação de quantidade lida, limites da contagem e releitura dos campos/slots/IDs para detectar alterações durante a captura. Nenhum comando foi enviado.

| PID | ID do personagem lido | ID do líder lido | IDs da PT | É líder? |
| --- | --- | --- | --- | --- |
| 42916 | 382720 | 382720 | 382720, 667936 | Sim |
| 77504 | 667936 | 382720 | 382720, 667936 | Não |

Em ambos, a contagem foi 2, os IDs foram únicos e incluíram o próprio personagem e o líder; os campos relidos permaneceram iguais. Trata-se de consistência observada numa captura, não de uma leitura atômica nem de validação de todas as situações.

A cadeia observada foi: global em `module_base+0x1becd78` → objeto game → ponteiro `+0x38` → run → ponteiro `+0x78` → host. No host: ID próprio `+0x948`, ponteiro da PT `+0xe28`. Na PT: líder `+0x8`, vetor `+0x20`, contagem `+0x28`; slots de 8 bytes, com ID do membro `+0x18`. A vtable da PT lida foi `0x1415bd840`, compatível com o RTTI CECTeam já identificado estaticamente.

Os acessores estáticos `0x1403a2e50`, `0x1403a2e60` e `0x1403a2ed0` corroboram a cadeia até o host. O alvo virtual lido de `host.vtable+0x180` foi `0x140ac47b0`; sua desmontagem limitada também foi preservada. Essas consultas foram feitas com Capstone sobre o arquivo e não por execução de código do cliente.

Evidências: [metadados dos processos](../evidencias/dinamica/processos-iniciais.json), [snapshot dos dois clientes](../evidencias/dinamica/pt-snapshot-01.json), [acessores estáticos](../evidencias/dinamica/acessores-estaticos.json) e [script de captura somente leitura](../ferramentas/capturar_pt_leitura.py). PIDs, ponteiros e endereços de objetos desta captura são temporários, não constantes de perfil.

Não foi necessário informar qual processo era o líder: ele foi identificado comparando o ID próprio de cada cliente com o líder lido da PT. Os nomes dos personagens ainda não foram confirmados nesta captura. Não houve teste de transferência, saída ou expulsão.

A futura aplicação deve controlar apenas o processo local escolhido. Os demais integrantes podem estar em outros computadores; não depende de abrir/ler seus processos. O segundo cliente neste teste fornece uma conferência independente do mesmo estado. Com dois integrantes validam-se as leituras básicas; a sequência de expulsões requer posteriormente uma PT de pelo menos três, em teste apropriado.

## 14. Teste real autorizado: transferir liderança e sair

Após a leitura, o usuário solicitou avançar para transferência e saída. Em 13/12/2026 foi executado **um teste, com exatamente uma solicitação de cada operação**, no PID 42916, personagem 382720. O PID 77504, personagem 667936, foi apenas observado como conferência independente; nenhum comando foi executado nele.

| Etapa | Ação e condição observada |
| --- | --- |
| Inicial | Ambos exibiam dois membros, IDs 382720 e 667936, com líder 382720. Hash, instância do processo e bytes das duas rotinas conferidos. |
| Transferência | Chamada a `base+0xcfe430` (`0x140cfe430`), ID 667936 no primeiro argumento. Ambos passaram a informar líder 667936, preservando os dois integrantes. |
| Confirmação | Exigidas duas capturas consecutivas consistentes nos dois processos. Nenhuma saída enviada antes disso. |
| Saída | Nova conferência da PT/liderança, seguida de chamada a `base+0xcfe690` (`0x140cfe690`) no cliente de 382720. |
| Final | Ponteiro de PT zerado nos dois clientes, confirmado em duas capturas consecutivas. O grupo de dois foi encerrado após a saída. |

### Mecanismo e checagens

O script [testar_transferencia_saida.py](../ferramentas/testar_transferencia_saida.py) chamou as **rotinas já existentes no módulo** por `CreateRemoteThread`. Na ABI Windows x64, o argumento de início da thread chega em RCX; a função de transferência recebe o ID em ECX e a de saída não requer argumento. Não houve alocação de shellcode, alteração de instruções, edição direta da coleção de membros, `WriteProcessMemory` ou construção manual de pacotes neste script. As próprias rotinas do cliente prepararam e enviaram suas solicitações pelo caminho normal interno.

Foram comparados os 83 bytes da rotina de transferência e os 74 da rotina de saída com o arquivo beta de referência. O processo de ação e os snapshots tiveram a mesma identidade por PID, horário de criação e ID de personagem. O acesso solicitou os direitos necessários ao mecanismo de thread remota, sem `PROCESS_ALL_ACCESS`. Não houve alteração de mecanismos de proteção.

Cada thread concluiu com retorno 0; isso **não foi usado como confirmação de negócio**, pois são rotinas void. A confirmação veio das mudanças dos campos de liderança e PT. Os dois clientes atualizaram em instantes diferentes, inclusive na saída: a primeira observação ainda mostrava a PT em um deles. Portanto, a espera por estado foi relevante mesmo neste caso simples.

Limites do script: pré-validação é o padrão; ações só com `--executar`, parâmetros explícitos e log novo. Thread pendente por mais de 5 s, estado sem confirmação em 10 s, código divergente, processo/personagem alterado ou leitura inválida interrompem novos comandos. Não há repetição automática nem reversão. Não executar esse script como teste de integridade ou reutilizar os parâmetros históricos sem nova preparação/autorização aplicável.

### Evidências e alcance

- [Pré-validação sem ações](../evidencias/dinamica/transferencia-saida-preflight-01.jsonl).
- [Registro completo do teste real](../evidencias/dinamica/transferencia-saida-teste-01.jsonl), de `initial_state` até `test_completed`.
- [Conferência offline do registro](../evidencias/dinamica/validacao-transferencia-saida-01.json): oito verificações aprovadas, incluindo contagem das solicitações, ordem, identidade, líder nos dois clientes e ausência de PT ao final.

Tempos observados até duas confirmações consistentes: aproximadamente **0,71 s para transferência** e **0,71 s para saída**; do primeiro comando até a confirmação final, aproximadamente **1,48 s**. Incluem polling/leitura e refletem uma única amostra; não são benchmark, latência de rede ou garantia para outra sessão.

**Comprovado neste teste:** liderança transferida de 382720 para 667936 e saída posterior de 382720, solicitadas pelo cliente local, com alterações compatíveis nos dois processos. O segundo processo foi apenas observador; não é uma dependência para controlar o líder em uso normal.

**Pendentes ao concluir esse primeiro teste:** nomes, expulsões, convites, remontagem completa, PT com mais participantes, cenários de recusa/desconexão/timeout, outras builds e efeito no ciclo da dungeon. O reconvite foi posteriormente testado na seção 16. O teste não resolve toda a semântica dos filtros/transformação do transporte nem valida segurança de chamadas concorrentes ou uso contínuo em produção.

## 15. Preparação do reconvite a partir da captura original

O próximo passo solicitado pelo usuário é convidar novamente os integrantes preservados antes das alterações. A origem da lista deve ser o snapshot anterior à primeira expulsão, mantendo todos os IDs originais, inclusive os expulsos e o parceiro que recebeu a liderança. O líder original exclui apenas o próprio ID da lista de destinatários. Não reconstruir essa lista lendo o grupo reduzido ou o estado vazio após a saída.

No teste de dois, a captura preservada no registro da seção 14 contém `[382720, 667936]`; o emissor é 382720 e o único destinatário é 667936. Foi preparado [testar_convite_original.py](../ferramentas/testar_convite_original.py), limitado a esse teste: verifica a referência e sua conclusão, hash/instância/personagem, exige ambos sem PT, confere os bytes de `base+0xcfe5c0` e, somente com `--executar`, solicita um convite pela rotina já identificada. Não repete transferência/saída e não opera a aceitação no segundo processo.

O retorno da rotina não confirma recebimento nem aceitação. O auxiliar observa a formação da nova PT nos dois processos por até 35 s; somente dois snapshots consecutivos com os dois IDs e líder 382720 confirmam esse resultado. Se não observar a entrada, registra ausência de confirmação e não reenvia o convite. Esse intervalo de observação não altera o prazo de convite definido pelo servidor. No uso futuro, os convidados em outros computadores precisarão aceitar pelos próprios clientes, salvo mecanismo separado oferecido pelo jogo e posteriormente validado.

A primeira [pré-validação](../evidencias/dinamica/convite-original-preflight-01.jsonl) interrompeu **sem enviar convite**: os personagens já estavam novamente juntos. A [captura de conferência](../evidencias/dinamica/pt-antes-convite-01.json) mostrou os dois IDs na PT, com líder 382720. A origem dessa nova formação não foi atribuída à nossa automação. Foi solicitado esclarecimento sobre um novo teste completo; nenhuma transferência/saída anterior foi repetida automaticamente.

**Situação ao fim da preparação inicial:** lista original e destinatário definidos; auxiliar preparado; convite e entrada ainda não demonstrados naquele momento. O usuário depois autorizou novo teste completo, registrado na seção 16. Isso não valida convite de nove jogadores, aceitação automática ou jogadores em outro mapa.

## 16. Novo teste autorizado: transferência, saída, reconvite e nova PT

O usuário solicitou explicitamente testar a troca de líder e o convite para o novo grupo. A [captura inicial](../evidencias/dinamica/pt-antes-fluxo-02.json) confirmou que a PT estava refeita com IDs 382720 e 667936 e líder 382720. Foram executadas **uma transferência, uma saída e um convite**, nesta ordem, sempre pelo processo do líder original (PID 42916).

1. A liderança foi transferida de 382720 para 667936 e confirmada nos dois clientes.
2. O personagem 382720 saiu; ambos passaram a informar ausência de PT.
3. A lista original foi carregada do próprio registro anterior à transferência, com hash do registro preservado. Excluindo o emissor, restou exatamente 667936 como destinatário.
4. A rotina `base+0xcfe5c0` foi conferida no processo contra os 111 bytes da amostra e chamada uma vez com ID 667936. O retorno da thread não foi tratado como prova de recebimento.
5. O usuário confirmou: **“O convite apareceu e aceitei no jogo”**. A aceitação foi manual no destinatário; a automação não executou comandos no PID 77504.
6. Três capturas posteriores somente leitura confirmaram os dois IDs na nova PT, com **líder 382720**, mesmas instâncias dos processos e campos consistentes.

### Interrupção do monitor e confirmação independente

O auxiliar do convite **não terminou com sucesso**: durante a formação, encontrou ponteiro de PT já publicado, mas contagem de membros ainda zero, e interrompeu com `Contagem não validada: 0; sem percorrer vetor`. O registro original permanece intacto. Isso não impediu o recebimento/aceite: uma nova captura e três verificações subsequentes confirmaram a PT formada, sem reenviar convite ou executar outras ações.

O leitor foi ajustado para representar especificamente a contagem zero como `PartySnapshotPending`. Os monitores aguardam nova captura dentro do prazo, zerando a contagem de observações consecutivas; não interpretam esse estado como PT ausente, não percorrem o vetor e não enviam novos comandos por causa dele. Leituras inválidas e contagens acima da capacidade continuam sendo erros. A correção não amplia prazos nem inclui repetição de solicitações.

O teste simulado [verificar_transicao_pt.py](../ferramentas/verificar_transicao_pt.py) substitui as APIs de processo por memória simulada e passou em três condições: contagem zero pendente sem percorrer membros; contagem 11 rejeitada; estado estabilizado de dois integrantes com IDs/líder preservados. Não foram repetidas ações reais para testar a correção, e esse teste do leitor não valida todos os casos de concorrência do monitor.

### Evidências e limites

- [Transferência e saída — segundo teste](../evidencias/dinamica/transferencia-saida-teste-02.jsonl).
- [Convite único e interrupção original do monitor](../evidencias/dinamica/convite-original-teste-02.jsonl).
- [Primeira captura após o aceite](../evidencias/dinamica/pt-apos-reconvite-02.json).
- [Três capturas independentes de confirmação](../evidencias/dinamica/reconvite-confirmacao-leitura-02.json).
- [Conferência offline do fluxo](../evidencias/dinamica/validacao-fluxo-reconvite-02.json): dez verificações aprovadas, com o erro original do monitor identificado separadamente.
- [Regressão simulada da leitura transitória](../evidencias/dinamica/validacao-leitura-transitoria.json).

**Comprovado no teste:** o cliente local do líder original conseguiu transferir, sair e convidar o integrante preservado; o usuário recebeu/aceitou e ambos os clientes passaram a mostrar a nova PT com o líder original. A permanência do segundo cliente como observador não implica necessidade de acessar computadores dos convidados.

**Pendentes ao concluir esse segundo teste:** expulsões e PT maior que dois, nove reconvites, nomes, recusas/expiração, perda de conexão, coordenação de chamadas em uso contínuo, outras versões e efeito na dungeon. A seção 17 posteriormente cobre três integrantes/expulsão e a seção 18 introduz o protótipo. Não há aceitação automática. Não repetir o fluxo como teste de integridade.

## 17. Teste autorizado com três integrantes

Os clientes haviam sido reiniciados. Os PIDs históricos falharam numa consulta sem ações; foram redescobertos os processos atuais e preservados os [metadados novos](../evidencias/dinamica/processos-teste-tres-03.json) e a [captura inicial](../evidencias/dinamica/pt-inicial-tres-03.json):

| PID | ID próprio | Líder inicial | Integrantes |
| --- | --- | --- | --- |
| 624 | 382720 | 382720 | 382720, 667936, 718128 |
| 44356 | 667936 | 382720 | Mesmos três |
| 81944 | 718128 | 382720 | Mesmos três |

“Sobrar 1” foi interpretado como um integrante além do líder, mantendo duas pessoas para transferir. A lista de três IDs foi persistida antes das ações. O plano preservou 718128 como parceiro e executou, apenas pelo PID 624:

1. Uma expulsão de **667936**, confirmando sua ausência e a PT restante de 382720/718128.
2. Uma transferência para **718128**, confirmada nos dois clientes ainda agrupados.
3. Uma saída de **382720**, confirmando ausência de PT nos três.
4. Dois convites, para **667936 e 718128**, usando a lista original; portanto, o expulso também foi reconvidado.
5. Espera da nova PT. Após os aceites externos à automação, todos os três processos mostraram os IDs originais reunidos e **382720 como líder** em duas capturas consecutivas.

As leituras transitórias de contagem zero ocorreram novamente e foram aguardadas pelo monitor corrigido, sem interromper nem repetir comandos. O registro terminou em `test_completed`, com contadores `kick=1`, `transfer=1`, `leave=1`, `invite=2`.

Evidências: [pré-validação](../evidencias/dinamica/remontagem-tres-preflight-03.jsonl), [registro real completo](../evidencias/dinamica/remontagem-tres-teste-03.jsonl) e [conferência offline](../evidencias/dinamica/validacao-remontagem-tres-03.json), com oito verificações aprovadas. O auxiliar [testar_remontagem_tres.py](../ferramentas/testar_remontagem_tres.py) tem modo de pré-validação padrão e limite exato de três participantes. Os [seis testes do planejamento](../tests/test_plano_remontagem.py) cobrem destinatários, própria identidade no fim do vetor, duplicação, divergência de líder, captura instável e observador fora da PT.

Isso demonstra expulsão e reconvite no beta deste ambiente, sem acessar outro computador nem executar comandos nos clientes observadores. Não prova nove convites, escala para dez, reset da dungeon ou operação contínua.

## 18. Protótipo .NET solicitado pelo usuário

Implementado em **C#/.NET 10 WinForms x64**. Publicação: [app/RemontarPT.exe](../app/RemontarPT.exe); uso/build/limites no [guia](USAR_PROTOTIPO.md). A pasta `app/` contém a publicação local, não os fontes; copiar a pasta inteira e manter o Desktop Runtime 10 x64 instalado.

### Organização e comportamento

- `dotnet/RemontarPT.Core/`: snapshot/plano, `RemountEngine`, leitor/adaptador `NativeGameClient`. Modelo/plano são separados do acesso Windows por `IGameClient`, permitindo simulação sem processo real.
- `dotnet/RemontarPT/`: seleção de cliente por ID/PID, botão manual, escolha/remoção de hotkey global, progresso, cancelamento e preferências/logs em `%LOCALAPPDATA%/RemontarPT/`.
- `dotnet/RemontarPT.Tests/`: verificações simuladas do fluxo e das configurações; opção `--probe` separada para leitura real.

O perfil suporta exclusivamente o hash beta desta investigação. A cada abertura de conexão verifica arquivo, base real, instância e personagem; antes das ações confere os hashes dos trechos das quatro rotinas. O leitor valida tipos, contagens, IDs e campos relidos, distinguindo atualização transitória de leitura inválida. Apenas o processo escolhido recebe as chamadas; não há necessidade de ler os clientes dos convidados.

O plano aceita 2–10 IDs únicos e escolhe explicitamente um parceiro diferente do líder. Preserva os IDs antes da primeira expulsão, espera cada mudança antes de prosseguir e usa essa lista para os convites. Não aceita pelos outros jogadores nem declara PT completa por simples retorno da thread. A aceitação é acompanhada por leitura do próprio cliente.

A UI usa uma operação por vez e a coordenação também impede reutilizar a mesma operação. Hotkey usa `MOD_NOREPEAT`, confere falha de registro e preserva a combinação anterior se a nova estiver ocupada. Esc cancela a escolha, remover libera o registro e fechar libera o atalho. Uma instância por sessão Windows evita dois protótipos concorrentes.

Cancelamento impede os próximos comandos; chamada pendente pode levar até 5 s para encerrar a espera local. Confirmações têm prazo e não ocasionam reenvio. Em erro/cancelamento/PT incompleta, a UI bloqueia novo acionamento até atualização explícita dos clientes, para conferência. Não há rollback automático. Toda operação registra seleção, plano original, solicitações e observações em JSONL antes das ações pertinentes.

### Validação realizada, sem nova remontagem automática

- Compilação e publicação concluídas, sem avisos/erros.
- [25 verificações simuladas](../evidencias/prototipo/testes-simulados.json): fluxo de três, plano de dez sem ação real, preservação do expulso, autoidentidade no fim, IDs inválidos, timeout sem repetição, cancelamento, grupo alterado, leitura transitória, aceite ausente, concorrência e serialização/formatação de atalhos.
- [Leitura real .NET](../evidencias/prototipo/leitura-dotnet.json) identificou os três processos/personagens, sem comandos. Nesse instante estavam sem PT; não foi atribuída à aplicação a mudança em relação ao teste anterior.
- [Comparação com o leitor Python](../evidencias/prototipo/comparacao-leitores.json) concordou em IDs, instâncias e ausência de PT. Não é um novo teste de ações .NET nem demonstra leitura .NET de uma PT não vazia nesse instante.
- [Conferência da UI e hotkeys](../evidencias/prototipo/interface-smoke.json), com [imagem](../evidencias/prototipo/interface-smoke.png): controles visíveis, operação desabilitada sem seleção, nenhuma tecla padrão/ação automática, registro, conflito preservando a tecla anterior e liberação de hotkey. Usou janelas de teste invisíveis e combinações temporárias Ctrl+Alt+Shift+F23/F24, liberadas ao finalizar; não acionou funções do jogo.
- [Manifesto da publicação](../evidencias/prototipo/publicacao.json) identifica os arquivos distribuídos e seus hashes.

**Limites:** o fluxo real de ações foi validado pelos auxiliares Python com até três integrantes. O acionamento físico de botão/hotkey para efetuar uma remontagem .NET não foi disparado automaticamente nesta entrega. O protótipo ainda requer esse teste manual; nomes dos personagens, nove convites, outras versões, falhas reais de rede, uso contínuo e efeito na dungeon continuam sem homologação. Os originais foram preservados e não houve bypass de mecanismos de proteção.

## 19. Identificação por nick e redução de esperas

Após o protótipo inicial, o usuário solicitou mostrar o nick quando disponível e acelerar a remontagem. A análise reutilizou o handler `FUN_140aa3e20`: o fluxo de convite utiliza o campo de nome `+0xd48` do objeto de jogador. A consulta limitada ao host dos três clientes corroborou esse campo como ponteiro para UTF-16LE terminado em NUL. Não foram transplantados os campos antigos `+0xd68` do bot ou inferidos nomes a partir do título da janela.

| PID observado | ID | Nick lido |
| --- | --- | --- |
| 624 | 382720 | KNT_Raizon_ |
| 44356 | 667936 | Jozao |
| 81944 | 718128 | Adorador |

Evidências: [consulta limitada dos campos candidatos](../evidencias/prototipo/nicks-candidatos.json) e [leitura .NET com nicks e PT de três](../evidencias/prototipo/leitura-nicks-dotnet.json). Em `NativeGameClient`, a leitura opcional revalida host, ID e ponteiro, limita-se a 128 bytes e exige terminador/UTF-16 válido. Falha de nome mantém o cliente com fallback ID/PID. O nome não substitui a identidade numérica nem altera a escolha dos alvos das operações. Os nomes dos integrantes remotos ainda não foram adicionados à apresentação da lista original.

### Registro do uso real da primeira versão .NET

Foi encontrado um registro já existente de uso do protótipo, com uma expulsão, transferência, saída, dois convites e confirmação da nova PT de três. Não foi acionada uma operação adicional para obter esse registro. A [cópia preservada](../evidencias/prototipo/desempenho-baseline-v1.jsonl) complementa os testes anteriores: demonstra um fluxo real da primeira implementação .NET, incluindo retorno das rotinas e confirmação pelo próprio cliente local.

Nesse registro, do primeiro comando ao retorno do último convite transcorreram **3,131 s**. Até a confirmação final transcorreram mais **7,705 s**, totalizando **10,836 s**. A parte final inclui a aceitação e a propagação do estado, não apenas a execução da automação. Métricas e hash do registro estão em [analise-tempos-v1-v2.json](../evidencias/prototipo/analise-tempos-v1-v2.json). É uma amostra, não um benchmark controlado.

### Alterações na temporização

| Espera | Primeira versão | Atualização |
| --- | --- | --- |
| Poll de estado durante ações | 180 ms | 40 ms |
| Pausa explícita entre convites | 1.000 ms | 100 ms |
| Leitura inicial e antes de cada convite | Duas amostras separadas por poll | Uma captura consistente, com repetição somente se transitória |
| Confirmação após expulsão | Duas amostras | Uma captura consistente com o conjunto restante exato; nova leitura antes da próxima ação |
| Confirmação após transferência e saída | Duas amostras | Duas amostras, preservadas |
| Poll durante espera de aceitação | 180 ms | 180 ms, para evitar consulta intensa durante espera humana |

O leitor já confere campos/slots antes de devolver uma captura. Após revisão solicitada pelo usuário, a expulsão também deixou de esperar uma segunda captura idêntica: precisa observar exatamente os IDs restantes, sem o expulso, com líder preservado; a próxima ação confere novamente esse conjunto. Isso remove uma espera de estabilização duplicada sem declarar sucesso pelo simples retorno da rotina. Transferência/saída continuam com duas amostras. Os timeouts e a interrupção diante de falha/incerteza foram preservados. `all_invites_requested` registra o tempo antes da aceitação, e o progresso informa quantos convites foram solicitados.

No registro anterior, o comando de expulsão começou em `00:21:22.3021701Z`, a primeira captura com a lista correta ocorreu em `00:21:22.6225788Z` e uma segunda captura igual em `00:21:22.8104632Z`. Foram aproximadamente **188 ms adicionais** após a remoção já observada, e **510 ms** do pedido de expulsão ao pedido de transferência. Isso não é um segundo por integrante: os 3,131 s citados acima abrangem o fluxo inteiro de três, incluindo dois convites. Para oito expulsões em dois segundos, a média por remoção deve ficar em até 250 ms. A revisão elimina espera artificial, mas ainda exige resposta do servidor; não acrescenta pausa fixa entre expulsões nem promete esse prazo sem teste real.

Nos métodos de convite consultados do fonte de referência (`playerteam.cpp:160–185,822–847`), há controle de capacidade e duplicação, sem espera fixa de um segundo nesses trechos. Isso não comprova ausência de limite de frequência no servidor em uso. A nova temporização não modifica transporte/proteções nem inclui repetição para contornar recusas.

### Validação e pontos não medidos

[44 verificações simuladas](../evidencias/prototipo/testes-nicks-rapidez.json) passaram: Unicode, terminador, fallback, expulsão sem espera duplicada, confirmações de liderança/saída, preparação sem espera extra e separação entre solicitação/aceitação. Incluem fluxo simulado de dez com oito expulsões/nove convites e parada na terceira expulsão sem resposta, sem emitir a quarta ou transferir. Isso valida a decisão, não o desempenho em rede. A leitura .NET real confirmou os três nicks e a PT. Nenhum novo comando no jogo foi executado automaticamente para testar esta atualização.

**Confirmado:** identificação por nick e remoção/redução das esperas configuradas, sem perder os checks cobertos. **Ainda não medido:** tempo real do novo fluxo, comportamento de múltiplos convites a 100 ms no servidor atual e escala para nove convites. O tempo humano de aceitação e a latência do servidor continuam existindo; não há promessa de duração fixa.


## 20. Versão inicial 1.0.0 — interface compacta e erros sob demanda

Por solicitação do usuário, a janela principal passou a conter somente título centralizado, dropdown de cliente e dois botões com ícones vetoriais: configuração de hotkey e início da remontagem. A moldura é nativa e a dimensão observada foi **460 × 260 pixels**. A lista é consultada ao abrir o dropdown, preservando a seleção por personagem/instância quando disponível. O botão de hotkey apresenta a combinação salva; o de início mostra `Remontando...` e bloqueia entradas concorrentes até o término.

Foram removidos botões de atualizar/parar, listagem de membros, textos explicativos, progresso, status e link de registros. Fechar a janela continua solicitando cancelamento dos próximos comandos. A aplicação permanece WinForms/.NET 10 x64, sem novas dependências.

`ClientApplication` conecta a interface ao mesmo coordenador/leitor nativo. Seus callbacks atualizam apenas contexto em memória. **Nenhum dos cinco arquivos de fontes/projeto do núcleo foi alterado**, conforme [comparação de integridade](../evidencias/prototipo/core-preservado-interface-inicial.json). Isso inclui algoritmo, perfil, temporizações e validações já implementadas.

A política atual substitui o registro contínuo de operações da fase de investigação: `ErrorLog` não cria arquivo/pasta no construtor, prepara o conteúdo completo e publica um JSON somente quando ocorre falha. Registra timestamp com fuso, operação, mensagem, exceção/stack quando disponível e contexto pertinente. Sucesso permanece silencioso; não cria arquivo vazio ou popup. Falha de formação da PT gera erro objetivo; cancelamento por fechamento é esperado e não gera erro artificial. Os logs históricos foram preservados.

Evidências: [19 verificações da interface](../evidencias/prototipo/interface-inicial-minimalista.json), [imagem inicial](../evidencias/prototipo/interface-inicial-minimalista.png), [cliente selecionado/ação azul](../evidencias/prototipo/interface-selecionado.png), [hotkey no botão](../evidencias/prototipo/interface-hotkey.png) e [44 verificações do núcleo](../evidencias/prototipo/testes-versao-inicial.json). Os testes da UI usam serviço simulado, preferências em memória e mensagens interceptadas, sem comandos no jogo; o modo normal apresenta popup nativo nas falhas. A compilação terminou sem erros/avisos.

O teste real de PT cheia permanece pendente. A remoção dos componentes visuais não é uma validação adicional do transporte no jogo. A publicação e o guia atuais estão em `app/` e [USAR_PROTOTIPO.md](USAR_PROTOTIPO.md).


## 21. Texto reduzido do dropdown

Por solicitação do usuário, a apresentação de cada cliente passou a ser somente o nick, quando disponível, ou `PID <número>` se o nick estiver ausente/vazio. Foram alterados apenas a formatação de `ClientInfo.ToString`, as expectativas dos testes e a documentação; os campos de ID, PID, instância, liderança e membros continuam internos. Nenhuma lógica de remontagem foi alterada. As 44 verificações passaram, incluindo nick exato e fallback PID para nome nulo ou em branco. A publicação foi atualizada sem iniciar operações no jogo.


## 22. Conclusão após solicitar os convites e handoff

O usuário relatou a janela ocupada seguida da mensagem de nova PT não confirmada. O coordenador aguardava até 35 segundos pela formação da PT, apesar de já ter solicitado os convites. Pelo critério atualizado do usuário, a execução termina após retornar a última solicitação; não é necessário aguardar aceitação ou reunião do grupo. Retorno local não é confirmação de entrega/aceitação pelo servidor.

Removidos a espera final, o resultado `Reformed/MembersPresent` e o popup associado à falta de aceitação. Preservadas as confirmações de expulsão, transferência/saída, snapshot original, verificações antes dos convites, identidade, intervalo de 100 ms e proteção contra simultaneidade. Falhas reais de execução continuam produzindo popup/log; conclusão normal permanece silenciosa.

Validação: [44 verificações simuladas do núcleo](../evidencias/prototipo/testes-conclusao-convites.json) e [19 da interface](../evidencias/prototipo/interface-conclusao-convites.json), com build sem erros/avisos. O cenário sem aceitação também falha deliberadamente se houver nova leitura após o último convite, comprovando a retirada da espera. Nenhuma ação real foi disparada nesta correção. O teste com PT cheia continua pendente.

O [handoff de memória](HANDOFF_MEMORIA.md) consolida perfil, código, fluxo e limitações para continuidade. A orientação geral foi extraída para `references/memoria-windows.md` da skill global, sem universalizar os offsets beta. As seções anteriores preservam o comportamento e as evidências históricos.
