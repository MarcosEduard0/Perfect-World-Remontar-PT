# Implementar a automação Windows

## Componentes

Separe leitor de estado, catálogo/grafo, planejador puro, executor/entrada, UI/calibração e log. O planejador deve decidir sem Windows ou processo real. Reconfira estado antes do comando; injete entrada/observação/relógio quando isso permitir testar falhas sem clicar no alvo.

Python pode chamar APIs por ctypes; C#/.NET oferece WinForms/WPF e P/Invoke. Ambos usam ReadProcessMemory/SendInput. Mudar linguagem não corrige configuração, offsets errados ou validação do servidor. Examine projetos anteriores indicados pelo usuário antes de propor reescrita.

## Memória e interoperabilidade

- Solicite consulta/leitura compatíveis com a abordagem, como `PROCESS_QUERY_INFORMATION | PROCESS_VM_READ`. Use SafeProcessHandle/Dispose ou equivalente; confira retorno, quantidade lida e encerramento do processo.
- Ponteiros e `SIZE_T` têm tamanho nativo; `DWORD` e `BOOL` não viram 64 bits porque o alvo é x64. Confira layout/sizeof das structs.
- Descubra módulo/base, valide perfil e resolva objetos/RVAs. Não converta falha de leitura em zero válido. Confira vtable/tipo, slot, nível, contêineres e IDs no catálogo.
- Limite travessias por capacidade e conjunto de visitados. Releia identidade para detectar captura inconsistente. Proteja leitura/Dispose de concorrência; não reconecte com executor ativo.
- Registre no perfil identidade, seções, RVAs, trechos de código e invariantes. Hash geral diferente com seções iguais é evidência parcial; analise diferenças fora delas. Incompatibilidade bloqueia esse perfil.

## Interface, calibração e comandos

Prefira integração/controles acessíveis quando suficientes. Para mouse/teclado, confira PID em foco, janela visível, sobreposição, tamanho e posição do diálogo. Use coordenadas relativas à área cliente e trate DPI/monitores. Perda inesperada de foco interrompe, sem forçar a retomada.

Ctrl+A pode capturar coordenadas com RegisterHotKey/WM_HOTKEY no jogo focado. Registre só durante a calibração, use MOD_NOREPEAT, informe conflitos, valide janela sob o cursor e libere ao concluir/cancelar/fechar. Uma sequência pode capturar Exploração e depois Reset, com F9 cancelando. O atalho é uma escolha do produto, não regra universal.

Confirmação por Y só segue a ação pendente correspondente. Se escolhida sem OCR, documente que não reconhece a pergunta. Envie key-down/up, respeite parada/foco e verifique o efeito por estado/recursos. Entrada parcial exige liberar tecla/botão aceito sem repetir o comando de negócio. Não adicione OCR se a observação disponível resolve o fluxo.

Cada ação tem estado/custo esperados, estabilidade, timeout e condições de interrupção. Espere resposta e animação antes de decidir. Timeout não autoriza repetir: o servidor pode ter aceitado a operação.

## Recursos e resultado

Reconcilie débitos por item e totais conhecidos. Compras, movimento de inventário ou consumo externo não são gastos da automação; divergência encerra para conferência. Reset pode preservar o atributo anterior, portanto nó atual e efeito persistido são estados distintos.

Sem teto total, mantenha contadores e condições escolhidas. Se o pedido for parar quando **qualquer** material acabar, confira ambos. Observe o resultado da última ação antes de encerrar: o último recurso pode atingir o alvo. Priorize sucesso confirmado sem enviar outra ação. Conversão/substituição não automatizada é etapa manual, não sucesso.

## Publicar

Não bloqueie cancelamento no thread de UI. Capture valores da UI antes do worker e encaminhe callbacks corretamente. Ao fechar, cancele novos comandos e finalize o acesso antes de descartar o leitor.

Compile para a arquitetura adequada e teste a pasta publicada/runtime, além do código. Preserve logs e entradas. Não mate execução nem misture versões silenciosamente se arquivos estiverem em uso. Documente versão e reabertura.
