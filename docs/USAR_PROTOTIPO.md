# Usar o protótipo Remontar PT

## Abrir e operar

1. Abra [RemontarPT.exe](../app/RemontarPT.exe). Abrir a janela apenas consulta os clientes.
2. Use **Atualizar clientes** e selecione o **ID do personagem líder**. A lista mostra também PID, liderança e quantidade de integrantes. A identificação por nome ainda não foi implementada.
3. Clique em **Remontar PT** ou escolha uma tecla em **Definir atalho…**. Teclas simples e combinações com Ctrl/Alt/Shift são aceitas; Esc cancela a escolha, e **Remover atalho** desativa o registro.
4. O programa preserva os IDs originais, expulsa até restarem líder e parceiro, transfere a liderança, sai e solicita os convites aos demais integrantes originais. Espera a mudança de estado após as operações, sem repeti-las automaticamente.
5. Os convidados aceitam pelos próprios clientes. O programa só informa PT completa depois de ler todos os IDs originais reunidos, com o líder original.

O atalho é global e atua no cliente selecionado, inclusive em segundo plano. Se estiver ocupado, a configuração anterior permanece válida. Não há tecla padrão na primeira execução. O último personagem escolhido e o atalho são salvos para as próximas aberturas; trocar de seleção durante uma execução é bloqueado.

**Parar** impede os próximos comandos; ações já solicitadas não são desfeitas. Fechar a janela durante uma execução solicita cancelamento e aguarda o término da chamada pendente. Em falha, cancelamento ou formação incompleta, confira a situação no jogo e use **Atualizar clientes** antes de iniciar outra operação. Não há reversão ou reenvio automático.

Se **Remontar PT** estiver desabilitado, selecione um líder com pelo menos dois integrantes e atualize a leitura. Não depende de acessar os computadores dos convidados: somente o cliente local escolhido recebe comandos.

## Requisitos e arquivos

- Windows x64 com **.NET Desktop Runtime 10 x64**. O runtime já está instalado no computador usado nesta entrega.
- Executável beta com SHA-256 `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`. Outra build é bloqueada até a criação de um perfil correspondente.
- Copie a pasta **`app/` inteira**, mantendo EXE, DLLs e arquivos de configuração de runtime juntos. O protótipo não depende de Python, Ghidra, ILSpy, bot antigo ou do workspace para funcionar.
- Preferências: `%LOCALAPPDATA%/RemontarPT/config.json`.
- Registros: `%LOCALAPPDATA%/RemontarPT/logs/`, acessíveis por **Ver registros**. O snapshot original e cada solicitação são registrados antes das ações.

O programa não inicia o jogo, não aceita convites pelos outros participantes e não modifica os executáveis originais ou mecanismos de proteção.

## Compilar e verificar

Na raiz do projeto, com SDK capaz de compilar .NET 10 e os componentes Desktop Windows:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File ferramentas/publicar-prototipo.ps1
dotnet run --project dotnet/RemontarPT.Tests/RemontarPT.Tests.csproj -c Release
```

O primeiro comando publica em `app/` e exige fechar o protótipo antes de substituir seus arquivos. O segundo executa verificações simuladas, sem abrir processos do jogo. O modo `--probe` do projeto de testes faz consulta somente leitura e deve ser usado separadamente dos testes simulados.

## Alcance da validação

O fluxo real foi validado pelos auxiliares Python com dois e três integrantes, incluindo expulsão e reconvites. A implementação .NET foi validada por **25 verificações simuladas**, leitura dos processos reais, comparação com o leitor Python e conferência visual da janela. O registro, conflito e liberação de hotkeys foram exercitados numa janela de teste sem conexão com ações do jogo. O acionamento físico do atalho para executar uma remontagem .NET ainda depende de teste manual; nenhuma nova remontagem foi disparada automaticamente ao testar/abrir a interface.

O planejamento aceita PTs de 2 a 10, mas testes reais desta entrega chegaram até três integrantes. Nove convites, outras versões, desconexões reais e o efeito no reset de dungeon continuam sem homologação. Detalhes e evidências estão no [relatório técnico](ANALISE_REMONTAR_PT.md), seções 17 e 18.
