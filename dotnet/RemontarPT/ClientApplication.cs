using RemontarPT.Core;

namespace RemontarPT;

internal interface IClientApplication
{
    Task<(ClientInfo[] Clients, string[] Errors)> DiscoverAsync();
    Task<RunResult> RemountAsync(ClientInfo client, Action<string, object?> observe, CancellationToken cancellation);
}

internal sealed class ClientApplication : IClientApplication
{
    public Task<(ClientInfo[] Clients, string[] Errors)> DiscoverAsync() => Task.Run(NativeGameClient.Discover);

    public Task<RunResult> RemountAsync(ClientInfo client, Action<string, object?> observe, CancellationToken cancellation) =>
        Task.Run(async () =>
        {
            // Eventos atualizam somente contexto em memória. A UI grava apenas falhas.
            using var connection = NativeGameClient.Open(client, true, observe);
            return await new RemountEngine(connection, observe).RunAsync(cancellation);
        }, cancellation);
}
