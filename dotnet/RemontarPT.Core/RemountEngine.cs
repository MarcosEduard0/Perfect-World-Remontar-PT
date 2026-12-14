using System.Diagnostics;

namespace RemontarPT.Core;

public sealed class RemountEngine(IGameClient client, Action<string, object?> log,
    IProgress<RunProgress>? progress = null, TimeSpan? stageTimeout = null,
    TimeSpan? joinTimeout = null, TimeSpan? interval = null)
{
    private readonly TimeSpan _stage = stageTimeout ?? TimeSpan.FromSeconds(12);
    private readonly TimeSpan _join = joinTimeout ?? TimeSpan.FromSeconds(35);
    private readonly TimeSpan _poll = interval ?? TimeSpan.FromMilliseconds(180);
    private RemountPlan? _plan;
    private int _done;
    private int _total;
    private int _started;

    private void Report(string message) => progress?.Report(new(message, _done, _total, _plan?.OriginalIds.ToArray() ?? []));

    private PartySnapshot Read()
    {
        var state = client.Read();
        if (_plan is not null && state.PlayerId != _plan.SourceId)
            throw new InvalidOperationException("O personagem selecionado mudou. A operação foi interrompida.");
        return state;
    }

    private async Task<PartySnapshot?> WaitAsync(Func<PartySnapshot, bool> predicate, string stage,
        TimeSpan timeout, CancellationToken cancellation, bool optional = false)
    {
        var watch = Stopwatch.StartNew();
        var consecutive = 0;
        while (watch.Elapsed < timeout)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                var state = Read();
                log("observation", new { stage, state });
                consecutive = predicate(state) ? consecutive + 1 : 0;
                if (consecutive >= 2) return state;
            }
            catch (SnapshotPendingException ex)
            {
                consecutive = 0;
                log("snapshot_pending", new { stage, ex.Message });
            }
            await Task.Delay(_poll, cancellation);
        }
        if (optional) return null;
        throw new OperationUncertainException($"Não foi possível confirmar {stage}. Confira o grupo no jogo antes de tentar novamente.");
    }

    private static bool PartyEquals(PartySnapshot state, IEnumerable<uint> ids, uint leader) =>
        state.HasParty && state.LeaderId == leader && state.Members.Order().SequenceEqual(ids.Order());

    private void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private void Send(GameAction action, uint target, string message, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        Report(message);
        log("request_intent", new { action = action.ToString(), target });
        client.Invoke(action, target, cancellation);
        _done++;
        log("request_returned", new { action = action.ToString(), target, note = "Retorno local não confirma efeito no servidor." });
    }

    public async Task<RunResult> RunAsync(CancellationToken cancellation)
    {
        if (Interlocked.CompareExchange(ref _started, 1, 0) != 0)
            throw new InvalidOperationException("Esta operação já foi iniciada.");
        var initial = await WaitAsync(_ => true, "a leitura inicial", _stage, cancellation)
            ?? throw new InvalidOperationException("Leitura indisponível.");
        _plan = RemountPlan.Create(initial);
        _total = _plan.KickIds.Length + 2 + _plan.InviteIds.Length;
        // Registrar antes da primeira ação preserva inclusive os integrantes expulsos.
        log("original_plan", _plan);
        Report($"Lista de {_plan.OriginalIds.Length} integrantes preservada.");
        var remaining = _plan.OriginalIds.ToHashSet();
        foreach (var id in _plan.KickIds)
        {
            Require(PartyEquals(Read(), remaining, _plan.SourceId), "O grupo mudou antes da expulsão. Operação interrompida.");
            Send(GameAction.Kick, id, $"Expulsando integrante {id}…", cancellation);
            remaining.Remove(id);
            await WaitAsync(s => PartyEquals(s, remaining, _plan.SourceId), "a expulsão", _stage, cancellation);
        }
        Require(remaining.SetEquals([_plan.SourceId, _plan.PartnerId]), "Não foi possível manter líder e parceiro.");
        Require(PartyEquals(Read(), remaining, _plan.SourceId), "O grupo mudou antes da transferência.");
        Send(GameAction.Transfer, _plan.PartnerId, $"Transferindo liderança para {_plan.PartnerId}…", cancellation);
        await WaitAsync(s => PartyEquals(s, remaining, _plan.PartnerId), "a transferência de liderança", _stage, cancellation);
        Require(PartyEquals(Read(), remaining, _plan.PartnerId), "O grupo mudou antes da saída.");
        Send(GameAction.Leave, 0, "Saindo da PT anterior…", cancellation);
        await WaitAsync(s => !s.HasParty, "a saída da PT", _stage, cancellation);
        var invited = new HashSet<uint>();
        foreach (var id in _plan.InviteIds)
        {
            var state = await WaitAsync(s => true, "a leitura antes do convite", _stage, cancellation)
                ?? throw new InvalidOperationException("Leitura indisponível.");
            var allowed = invited.Append(_plan.SourceId).ToHashSet();
            Require(!state.HasParty || state.LeaderId == _plan.SourceId && state.Members.All(allowed.Contains),
                "O grupo mudou durante os convites. Confira o estado no jogo.");
            if (state.Members.Contains(id)) continue;
            Send(GameAction.Invite, id, $"Solicitando convite para {id}…", cancellation);
            invited.Add(id);
            if (id != _plan.InviteIds[^1]) await Task.Delay(TimeSpan.FromSeconds(1), cancellation);
        }
        Report("Convites solicitados. Aguardando os integrantes aceitarem no jogo…");
        var joined = await WaitAsync(s => PartyEquals(s, _plan.OriginalIds, _plan.SourceId),
            "a nova PT", _join, cancellation, optional: true);
        var present = joined?.Members.Length ?? 0;
        log(joined is null ? "invites_pending" : "new_party_confirmed", new { invited = invited.ToArray(), state = joined });
        Report(joined is null ? "Convites solicitados; a nova PT ainda não foi confirmada por completo." : "Nova PT confirmada com todos os integrantes originais.");
        return new(joined is not null, invited.Count, present);
    }
}
