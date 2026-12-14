namespace RemontarPT.Core;

public enum GameAction { Kick, Transfer, Leave, Invite }
public sealed class SnapshotPendingException(string message) : Exception(message);
public sealed class OperationUncertainException(string message) : Exception(message);
public sealed record PartySnapshot(uint PlayerId, uint? LeaderId, uint[] Members)
{
    public bool HasParty => LeaderId.HasValue;
    public bool IsLeader => LeaderId == PlayerId;
}
public sealed record RemountPlan(uint SourceId, uint PartnerId, uint[] OriginalIds, uint[] KickIds, uint[] InviteIds)
{
    public static RemountPlan Create(PartySnapshot state)
    {
        if (!state.HasParty || !state.IsLeader)
            throw new InvalidOperationException("Selecione o personagem líder da PT.");
        var ids = state.Members.ToArray();
        if (ids.Length is < 2 or > 10 || ids.Any(id => id == 0) || ids.Distinct().Count() != ids.Length || !ids.Contains(state.PlayerId))
            throw new InvalidOperationException("A lista de integrantes não está válida. Atualize os clientes.");
        var partner = ids.Last(id => id != state.PlayerId);
        return new(state.PlayerId, partner, ids,
            ids.Where(id => id != state.PlayerId && id != partner).ToArray(),
            ids.Where(id => id != state.PlayerId).ToArray());
    }
}
public interface IGameClient : IDisposable
{
    PartySnapshot Read();
    void Invoke(GameAction action, uint target, CancellationToken cancellation);
}
public sealed record RunProgress(string Message, int Done, int Total, uint[] OriginalIds);
public sealed record RunResult(bool Reformed, int InvitationsRequested, int MembersPresent);
