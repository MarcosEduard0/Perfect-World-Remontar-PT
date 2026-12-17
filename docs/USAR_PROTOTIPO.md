# Remontar PT — versão inicial 1.0.0

O arquivo `remontar.ico`, na raiz do projeto, é incorporado como ícone do executável e da janela durante a compilação.

## Utilização

1. Abra [RemontarPT.exe](../app/RemontarPT.exe).
2. Abra o dropdown **Cliente do jogo**: a lista é atualizada automaticamente. Cada item mostra somente o nick do personagem, quando disponível, ou `PID 12345` como alternativa. Selecione seu personagem líder.
3. Clique em **Configurar hotkey** para escolher uma tecla ou combinação com Ctrl/Alt/Shift. A configuração é persistida e passa a aparecer no próprio botão, como **Hotkey: F8**. Esc cancela a escolha; o diálogo também permite remover o atalho.
4. Clique em **Iniciar remontagem** ou use a hotkey. O botão mostra **Remontando...**, e as entradas ficam bloqueadas até o término.
5. Após solicitar os convites, a janela retorna ao estado inicial, sem esperar os integrantes aceitarem e sem popup ou mensagem de sucesso. Cada convidado decide quando aceitar no próprio jogo.

O atalho é global e age no cliente selecionado, inclusive em segundo plano. A seleção e a configuração anterior são preservadas quando possível; se a nova tecla estiver ocupada, a combinação anterior continua válida.

O fluxo mantém a lista original, expulsa até restarem você e um parceiro, transfere a liderança, sai e solicita os convites. As confirmações de expulsão, transferência e saída continuam ativas; a espera final pela aceitação dos convites foi removida por solicitação do usuário. A janela não precisa acessar computadores dos convidados.

Fechar a janela durante uma execução cancela os próximos comandos e aguarda a chamada pendente; não desfaz ações já enviadas. Não há mais botão Parar. A aplicação apenas consulta clientes ao abrir; não inicia remontagem automaticamente.

## Falhas e registros

Uma falha gera **popup nativo objetivo** e um arquivo de erro JSON em `%LOCALAPPDATA%/RemontarPT/logs/`, contendo horário com fuso, operação, mensagem e detalhes técnicos quando disponíveis. Contexto de personagem/lista original pode acompanhar o erro para diagnóstico.

Operações bem-sucedidas não geram logs, arquivos vazios ou mensagens de sucesso. O arquivo é criado somente na falha. Os registros antigos e as evidências de investigação foram preservados.

A ausência de aceitação ou de PT completa não gera falha. O resultado confirma as solicitações locais de convite, sem garantir entrega/aceitação pelo servidor. Falhas de chamada ou de confirmação das etapas anteriores continuam interrompendo a operação. Confira o jogo e reabra o dropdown antes de tentar novamente; não há repetição ou reversão automática.

Preferências continuam em `%LOCALAPPDATA%/RemontarPT/config.json`. Falha ao salvar/registrar uma hotkey é informada, preservando a anterior quando possível.

## Requisitos e desenvolvimento

- Windows x64 e .NET Desktop Runtime 10 x64.
- Cliente beta suportado: SHA-256 `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`.
- Copie a pasta `app/` inteira, mantendo EXE, DLLs e arquivos de runtime juntos. Não depende de Python, Ghidra ou bot antigo para executar.
- Abra [RemontarPT.sln](../RemontarPT.sln) no Visual Studio e defina **RemontarPT** como projeto de inicialização.

Na raiz do projeto:

```powershell
dotnet build RemontarPT.sln -c Release
dotnet run --project dotnet/RemontarPT.Tests/RemontarPT.Tests.csproj -c Release
powershell -NoProfile -ExecutionPolicy Bypass -File ferramentas/publicar-prototipo.ps1
```

Feche a aplicação antes de substituir a publicação. O comando de testes é simulado e não inicia operações no jogo. O modo de teste de interface `--smoke <arquivo.json>` também usa backend simulado e exporta imagens/evidências; não usa clientes reais.

## Validação e limites

A versão compacta passou em **44 verificações do núcleo e 19 da interface**. Foram conferidos atualização ao abrir o dropdown, preservação da seleção, estado ocupado, prevenção de duplicação, retorno ao estado inicial, configuração persistida, sucesso sem registros, falha com popup/registro não vazio, conclusão sem aguardar aceitação e cancelamento por fechamento. A preservação integral do núcleo refere-se ao ajuste visual histórico; o critério de conclusão foi alterado posteriormente, conforme a seção 22 do relatório.

Testes reais anteriores cobriram PTs de dois e três integrantes. A PT cheia ainda precisa do teste planejado pelo usuário. Nenhuma remontagem real foi disparada para validar o novo visual. Histórico técnico e evidências: [relatório](ANALISE_REMONTAR_PT.md), seção 20.

O núcleo mantém consulta de ações a cada 40 ms, confirmação coerente da expulsão e duas amostras para transferência/saída, com 100 ms entre convites. Isso não garante oito expulsões em dois segundos; a meta depende do cliente/servidor e não foi medida com dez integrantes.
