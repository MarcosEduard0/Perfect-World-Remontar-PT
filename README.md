# Perfect World — Remontar PT

Versão inicial **1.0.0** em C#/.NET 10 WinForms x64. Janela compacta com título **Remontar grupo**, dropdown **Cliente do jogo**, botão **Configurar hotkey** e ação azul **Iniciar remontagem**. A lista se atualiza ao abrir o dropdown; a tecla configurada aparece no próprio botão. Registros são criados somente quando ocorre erro, acompanhado de popup nativo. A execução termina após solicitar os convites, sem esperar aceitação; as confirmações das etapas anteriores são mantidas.

Abra [app/RemontarPT.exe](app/RemontarPT.exe). O dropdown mostra apenas o nick do personagem ou, quando indisponível, seu PID. Selecione o líder; configure a hotkey ou clique em **Iniciar remontagem**. Durante a operação, o botão mostra **Remontando...** e impede duplicação. A aceitação dos convites ocorre no jogo e não bloqueia a conclusão da ferramenta. A validação inclui 44 verificações do núcleo e 19 da interface, sem disparar ações reais na refatoração. Consulte o [guia de uso](docs/USAR_PROTOTIPO.md) para requisitos, compilação e limites.

```powershell
# Compilar/publicar em app/ (feche o protótipo antes).
powershell -NoProfile -ExecutionPolicy Bypass -File ferramentas/publicar-prototipo.ps1

# Verificações simuladas .NET, sem ações no jogo.
dotnet run --project dotnet/RemontarPT.Tests/RemontarPT.Tests.csproj -c Release
```

O projeto também preserva a análise de `Bot onmyown.exe` e `elementclient_64_beta.exe`, limitada à identificação de personagens, leitura do grupo, hotkey e remontagem. O bot antigo não é executado pelo protótipo.

Para desenvolver no Visual Studio, abra [RemontarPT.sln](RemontarPT.sln), na raiz. A solução reúne interface, núcleo e testes. Defina **RemontarPT** como projeto de inicialização e use F5. O Visual Studio precisa oferecer suporte a .NET 10 e desenvolvimento Desktop .NET. Para compilar tudo pela linha de comando: `dotnet build RemontarPT.sln -c Release`.

Leia o [relatório técnico](docs/ANALISE_REMONTAR_PT.md) para as descobertas, pseudocódigo conceitual, funções/endereços, limitações e proposta de arquitetura. [AGENTS.md](AGENTS.md) direciona o agente ao [catálogo central](../../AGENTS.md) e à skill utilizada.

Para continuar o desenvolvimento, consulte o [handoff de memória e chamadas nativas](docs/HANDOFF_MEMORIA.md), com perfil, fluxo, evidências e limites.

## Estrutura

- `entradas/binarios/`: executáveis originais, preservados.
- `docs/`: relatório e referências às evidências.
- `evidencias/inventario/`: hashes e identidade dos arquivos.
- `evidencias/bot/`: classes reconstruídas por ILSpy, metadados e IL.
- `evidencias/cliente/`: âncoras, limites `.pdata`, comandos e exportações Ghidra.
- `investigacao/ghidra/`: banco próprio `PTBetaStatic.gpr`/`.rep`, alvos e logs.
- `ferramentas/`: scripts auxiliares; instalações locais em `bin/` e `python_libs/` são caches ignorados pelo Git.
- `dotnet/RemontarPT.Core/`: perfil beta, leitor e coordenador da remontagem.
- `dotnet/RemontarPT/`: interface, seleção de cliente, atalho e configuração.
- `dotnet/RemontarPT.Tests/`: verificações simuladas e modo de consulta somente leitura.
- `app/`: publicação local, ignorada pelo Git; copie a pasta inteira para executar.

## Ferramentas e conferência

Foram usados Ghidra 11.0.3 com JDK 17, ILSpy CLI 11.3.0.10298 e Python com `pefile`. Os caminhos do Ghidra/Java estão no catálogo central e em `ferramentas/analisar-cliente.ps1`; a skill é global, em `%USERPROFILE%/.codex/skills/automacao-windows-ghidra/`. Consulte os pré-requisitos de cada ferramenta antes de reproduzir.

Para conferir os originais, as 72 funções nativas distintas exportadas (66 iniciais e 6 adicionais), metadados, IL, correlação de comandos e links locais, na raiz deste projeto:

```powershell
python ferramentas/validar_evidencias.py
```

O comando grava `evidencias/validacao-estatica.json` e `evidencias/cliente/compatibilidade-bot-beta.json`, usando apenas arquivos. Não inicia executáveis analisados nem testa a aplicação .NET; o comando de testes do protótipo está acima.

A seção 13 do relatório documenta a captura inicial somente leitura dos dois clientes oferecidos pelo usuário. Os dados estão em `evidencias/dinamica/`. Ela confirmou IDs, líder e integrantes nessa captura; não testou comandos. `ferramentas/capturar_pt_leitura.py` exige PIDs explícitos e os metadados de base previamente identificados; não reutilize os PIDs/bases de uma execução anterior sem atualizar a identidade dos processos.

A seção 14 registra o teste posterior autorizado: uma transferência de liderança e uma saída, feitas pelas rotinas internas do beta e confirmadas nos dois clientes. O script `ferramentas/testar_transferencia_saida.py` faz apenas pré-validação por padrão; com `--executar` aplica ações reais. Esse teste já foi concluído: não repeti-lo como check de rotina. Logs e conferência offline estão em `evidencias/dinamica/transferencia-saida-*` e `validacao-transferencia-saida-01.json`.

A seção 15 documenta a preparação de `ferramentas/testar_convite_original.py`: preserva a lista anterior às alterações e prepara um único reconvite no teste de dois. O auxiliar não aceita pelo outro jogador, não repete etapas anteriores e aplica ação apenas com `--executar`. A primeira pré-validação interrompeu porque a PT já estava formada novamente; nenhum convite foi enviado nessa tentativa.

A seção 16 registra o novo teste explicitamente autorizado: transferência, saída e um reconvite, recebido/aceito manualmente pelo usuário. Três capturas posteriores confirmaram a nova PT com o líder original. O monitor original interrompeu ao ler contagem zero durante a formação; esse erro foi preservado e a confirmação veio de novas leituras, sem reenviar convite. `python ferramentas/verificar_transicao_pt.py` testa a correção dessa condição com memória simulada, sem abrir processos reais nem executar ações. A expulsão e a PT de três foram posteriormente testadas na seção 17; a seção 18 documenta o protótipo .NET.

`python ferramentas/correlacionar_protocolo.py` reproduz a comparação dos quatro comandos entre bot, fonte e beta e registra os hashes dos fontes consultados em `evidencias/cliente/correlacao-protocolo.json`. Consulte a seção 12 do relatório: o bot é de outra versão, conforme confirmado pelo usuário; a investigação serve à adaptação ao beta. Os identificadores lógicos encontrados ainda passam por encapsulamento e transformação condicional no cliente.

Para reinstalar o decompilador local, se necessário:

```powershell
dotnet tool install ilspycmd --version 11.3.0.10298 --tool-path ferramentas/bin/ilspy
```

O comando `python ferramentas/exportar_bot.py` exporta os tipos selecionados com ILSpy. `python ferramentas/alvos_cliente.py` regenera candidatos a partir de strings, RTTI e `.pdata`. As exportações existentes já permitem consultar as evidências sem repetir a análise.

`ferramentas/analisar-cliente.ps1` faz a importação inicial com preparação direcionada e recusa sobrescrever o banco existente. A segunda passagem está registrada em `investigacao/ghidra/analise-comandos.log`, `alvos-pt-segunda.txt` e `evidencias/cliente/funcoes-pdata-segunda.tsv`. Consultas futuras devem preservar o banco, usar somente leitura quando aplicável e não concorrer com outra sessão Ghidra sobre o mesmo projeto.

Os bancos `.rep` não são versionados por este `.gitignore`: **inclua o par `.gpr`/`.rep` no backup**. As entradas, exportações e logs permanecem no projeto; os arquivos C# recuperados não são o fonte original. A comparação estática não comprova funcionamento no jogo nem reset de dungeon.
