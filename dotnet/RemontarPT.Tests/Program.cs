using System.Text.Json;
using RemontarPT.Core;
using RemontarPT;
using System.Text;

if (args.Length == 2 && args[0] == "--probe")
{
    var discovered = NativeGameClient.Discover();
    var output = new { scope = "Somente leitura pelo leitor .NET; nenhuma rotina de ação chamada.", clients = discovered.Clients, errors = discovered.Errors };
    File.WriteAllText(args[1], JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(output));
    return;
}

var passed = new List<string>();
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("Falhou: " + name);
    passed.Add(name);
}
async Task Expect<T>(Func<Task> action, string name) where T : Exception
{
    try { await action(); }
    catch (T) { passed.Add(name); return; }
    throw new Exception("Exceção esperada não ocorreu: " + name);
}
RemountEngine Engine(FakeClient client) => new(client, (_, _) => { },
    stageTimeout: TimeSpan.FromMilliseconds(80), interval: TimeSpan.FromMilliseconds(4), inviteInterval: TimeSpan.Zero);

using (var game = new FakeClient())
{
    var result = await Engine(game).RunAsync(CancellationToken.None);
    Check(result.InvitationsRequested == 2, "fluxo de três termina após dois convites solicitados");
    Check(game.Calls.SequenceEqual(new[] { (GameAction.Kick, 2u), (GameAction.Transfer, 3u), (GameAction.Leave, 0u), (GameAction.Invite, 2u), (GameAction.Invite, 3u) }), "ordem e destinatários exatos, inclusive o expulso");
    Check(game.Initial.SequenceEqual(new uint[] { 1, 2, 3 }), "lista original preservada após mutações");
}
var reordered = RemountPlan.Create(new(1, 1, [2, 3, 1]));
Check(reordered.PartnerId != 1 && reordered.KickIds.Length == 1, "próprio ID no fim não vira parceiro");
var ten = RemountPlan.Create(new(1, 1, Enumerable.Range(1, 10).Select(i => (uint)i).ToArray()));
Check(ten.KickIds.Length == 8 && ten.InviteIds.Length == 9, "plano de dez calcula oito expulsões e nove convites, sem ação real");
await Expect<InvalidOperationException>(() => Task.FromResult(RemountPlan.Create(new(1, 1, [1, 2, 2]))), "IDs duplicados rejeitados");
await Expect<InvalidOperationException>(() => Task.FromResult(RemountPlan.Create(new(1, 2, [1, 2]))), "não líder rejeitado");
await Expect<InvalidOperationException>(() => Task.FromResult(RemountPlan.Create(new(1, 1, [1]))), "grupo de um rejeitado");

using (var game = new FakeClient { IgnoreKick = true })
{
    await Expect<OperationUncertainException>(() => Engine(game).RunAsync(CancellationToken.None), "expulsão sem resposta encerra por timeout");
    Check(game.Calls.Count == 1 && game.Calls[0].Item1 == GameAction.Kick, "timeout não repete nem transfere/sai/convida");
}
using (var cancellation = new CancellationTokenSource())
using (var game = new FakeClient { CancelOnTransfer = cancellation })
{
    await Expect<OperationCanceledException>(() => Engine(game).RunAsync(cancellation.Token), "cancelamento após transferência interrompe");
    Check(game.Calls.Select(c => c.Item1).SequenceEqual(new[] { GameAction.Kick, GameAction.Transfer }), "cancelamento impede saída e convites");
}
using (var game = new FakeClient { PendingAfterInvite = true })
{
    var result = await Engine(game).RunAsync(CancellationToken.None);
    Check(result.InvitationsRequested == 2 && game.PendingReads == 2 && game.Calls.Count == 5, "leitura transitória anterior ao convite é aguardada sem ler após o último");
}
using (var game = new FakeClient { AddUnexpectedMember = true })
{
    await Expect<InvalidOperationException>(() => Engine(game).RunAsync(CancellationToken.None), "grupo alterado externamente interrompe convites");
    Check(game.Calls.Count(c => c.Item1 == GameAction.Invite) == 1, "nenhum segundo convite após alteração inesperada");
}
using (var game = new FakeClient { IgnoreInvites = true, FailReadAfterLastInvite = true })
{
    var result = await Engine(game).RunAsync(CancellationToken.None);
    Check(result.InvitationsRequested == 2 && game.Calls.Count == 5, "convites sem nenhum aceite concluem sem aguardar retorno ao grupo");
}
using (var game = new FakeClient())
{
    var engine = Engine(game);
    var first = engine.RunAsync(CancellationToken.None);
    await Expect<InvalidOperationException>(() => engine.RunAsync(CancellationToken.None), "mesma operação não inicia duas vezes");
    await first;
    Check(game.Calls.Count == 5, "acionamento concorrente não duplica comandos");
}
using (var game = new FakeClient())
using (var cancellation = new CancellationTokenSource())
{
    cancellation.Cancel();
    await Expect<OperationCanceledException>(() => Engine(game).RunAsync(cancellation.Token), "cancelamento inicial respeitado");
    Check(game.Calls.Count == 0, "nenhum comando após cancelamento inicial");
}
var chord = new HotkeyChord((uint)Keys.F8, 0);
Check(chord.IsValid && chord.ToString() == "F8", "atalho de tecla simples");
var modified = new HotkeyChord((uint)Keys.F9, 3);
Check(modified.IsValid && modified.ToString() == "Ctrl + Alt + F9", "atalho com modificadores");
Check(!new HotkeyChord((uint)Keys.ControlKey, 0).IsValid && !new HotkeyChord(0, 0).IsValid, "modificador isolado e tecla vazia rejeitados");
Check(!new HotkeyChord((uint)Keys.F8, 0x80).IsValid, "modificador desconhecido rejeitado");
var restored = JsonSerializer.Deserialize<Preferences>(JsonSerializer.Serialize(new Preferences { Hotkey = modified, CharacterId = 1 }));
Check(restored?.Hotkey == modified && restored.CharacterId == 1, "configuração de tecla e seleção preservadas em JSON");
Check(CharacterNames.Decode(Encoding.Unicode.GetBytes("KNT_Raizon_\0")) == "KNT_Raizon_", "nick UTF-16 com terminador");
Check(CharacterNames.Decode(Encoding.Unicode.GetBytes("Herói英雄😀\0")) == "Herói英雄😀", "nick Unicode preserva acentos, CJK e pares substitutos");
Check(CharacterNames.Decode(Encoding.Unicode.GetBytes("Jozao\0outro texto")) == "Jozao", "nick termina no primeiro NUL");
Check(CharacterNames.Decode(Encoding.Unicode.GetBytes("Adorador")) is null, "nick sem terminador não é apresentado");
Check(CharacterNames.Decode([0, 0]) is null && CharacterNames.Decode([]) is null, "nick vazio indisponível");
Check(CharacterNames.Decode(Encoding.Unicode.GetBytes(" \0")) is null, "nick só de espaço indisponível");
Check(CharacterNames.Decode(Encoding.Unicode.GetBytes("Nick\nFalso\0")) is null, "caractere de controle não entra no seletor");
Check(CharacterNames.Decode([0x41, 0, 0]) is null, "buffer UTF-16 incompleto rejeitado");
Check(CharacterNames.Decode([0, 0xd8, 0, 0]) is null, "par substituto incompleto rejeitado");
Check(CharacterNames.Decode(new byte[130]) is null, "leitura de nome limitada a 128 bytes");
var namedClient = new ClientInfo(123, 0, 0, 42, 42, [42, 43], "Janela", "Jozao");
Check(namedClient.ToString() == "Jozao", "seletor mostra somente o nick disponível");
Check((namedClient with { CharacterName = null }).ToString() == "PID 123"
    && (namedClient with { CharacterName = " " }).ToString() == "PID 123", "cliente sem nick mostra somente o PID");
using (var game = new FakeClient())
{
    var counts = new Dictionary<string, int>();
    var events = new List<string>();
    var engine = new RemountEngine(game, (name, data) =>
    {
        events.Add(name);
        if (name == "observation")
        {
            var stage = JsonSerializer.SerializeToElement(data).GetProperty("stage").GetString()!;
            counts[stage] = counts.GetValueOrDefault(stage) + 1;
        }
    }, stageTimeout: TimeSpan.FromMilliseconds(80), interval: TimeSpan.FromMilliseconds(4));
    await engine.RunAsync(CancellationToken.None);
    Check(counts["a expulsão"] == 1 && new[] { "a transferência de liderança", "a saída da PT" }.All(stage => counts[stage] >= 2), "expulsão confirmada por conjunto exato sem espera duplicada; liderança e saída preservam duas amostras");
    Check(counts["a leitura inicial"] == 1 && counts["a leitura antes do convite"] == 2, "leituras prontas não acrescentam espera duplicada por convite");
    Check(events.Last() == "all_invites_requested" && !counts.ContainsKey("a nova PT"), "nenhuma observação ou espera de aceitação depois do último convite");
}
using (var game = new FakeClient(Enumerable.Range(1,10).Select(i => (uint)i).ToArray()))
{
    var result = await Engine(game).RunAsync(CancellationToken.None);
    Check(result.InvitationsRequested == 9 && game.Calls.Count(c => c.Item1 == GameAction.Kick) == 8 && game.Calls.Count(c => c.Item1 == GameAction.Invite) == 9,
        "simulação de dez executa oito expulsões e nove convites sem duplicação");
    Check(game.Calls.Where(c => c.Item1 == GameAction.Kick).All(c => c.Item2 != 1 && c.Item2 != 10),
        "expulsões rápidas preservam líder e parceiro");
}
using (var game = new FakeClient(Enumerable.Range(1,10).Select(i => (uint)i).ToArray()) { IgnoreKickNumber = 3 })
{
    await Expect<OperationUncertainException>(() => Engine(game).RunAsync(CancellationToken.None), "expulsão intermediária sem resposta interrompe o lote");
    Check(game.Calls.Count == 3 && game.Calls.All(c => c.Item1 == GameAction.Kick), "nenhuma quarta expulsão ou transferência após remoção não confirmada");
}
var testOutput = JsonSerializer.Serialize(new { scope = "Testes simulados, sem abrir processos do jogo.", passed = passed.Count, checks = passed }, new JsonSerializerOptions { WriteIndented = true });
if (args.Length == 2 && args[0] == "--output") File.WriteAllText(args[1], testOutput);
Console.WriteLine(testOutput);

sealed class FakeClient(uint[]? initial = null) : IGameClient
{
    public uint[] Initial { get; } = initial?.ToArray() ?? [1, 2, 3];
    private PartySnapshot _state = new(1, 1, initial?.ToArray() ?? [1, 2, 3]);
    private int _pending;
    public int PendingReads { get; private set; }
    public List<(GameAction, uint)> Calls { get; } = [];
    public bool IgnoreKick { get; init; }
    public int IgnoreKickNumber { get; init; }
    public bool IgnoreInvites { get; init; }
    public bool FailReadAfterLastInvite { get; init; }
    public bool PendingAfterInvite { get; init; }
    public bool AddUnexpectedMember { get; init; }
    public CancellationTokenSource? CancelOnTransfer { get; init; }
    public PartySnapshot Read()
    {
        if (FailReadAfterLastInvite && Calls.Count(call => call.Item1 == GameAction.Invite) == Initial.Length - 1)
            throw new InvalidOperationException("Não deveria haver leitura após o último convite.");
        if (_pending > 0) { _pending--; PendingReads++; throw new SnapshotPendingException("PT em formação"); }
        return _state with { Members = _state.Members.ToArray() };
    }
    public void Invoke(GameAction action, uint target, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        Calls.Add((action, target));
        switch (action)
        {
            case GameAction.Kick:
                if (!IgnoreKick && (IgnoreKickNumber == 0 || Calls.Count(c => c.Item1 == GameAction.Kick) != IgnoreKickNumber))
                    _state = _state with { Members = _state.Members.Where(id => id != target).ToArray() };
                break;
            case GameAction.Transfer:
                _state = _state with { LeaderId = target };
                CancelOnTransfer?.Cancel();
                break;
            case GameAction.Leave: _state = new(1, null, []); break;
            case GameAction.Invite:
                if (!IgnoreInvites)
                {
                    var members = (_state.HasParty ? _state.Members : new uint[] { 1 }).Append(target).ToArray();
                    if (AddUnexpectedMember) members = members.Append(99u).ToArray();
                    _state = new(1, 1, members);
                }
                if (PendingAfterInvite) _pending = 2;
                break;
        }
    }
    public void Dispose() { }
}
