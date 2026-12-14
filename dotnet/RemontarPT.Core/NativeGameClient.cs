using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.Win32.SafeHandles;

namespace RemontarPT.Core;

public sealed record ClientInfo(int Pid, long CreationTime, ulong Base, uint PlayerId, uint? LeaderId, uint[] Members, string WindowTitle, string? CharacterName = null)
{
    public override string ToString() => string.IsNullOrWhiteSpace(CharacterName) ? $"PID {Pid}" : CharacterName;
}

public sealed class NativeGameClient : IGameClient
{
    public const string SupportedHash = "64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558";
    private static readonly Dictionary<GameAction, (ulong Rva, int Length, string Hash)> Functions = new()
    {
        [GameAction.Kick] = (0xcfe630, 83, "bd7e5e6f9fe6a74855af37f1c419bb7cac1941b82f1cda086cd7307fbbcf388d"),
        [GameAction.Transfer] = (0xcfe430, 83, "db0f900436360d0d72c564c17e161faa6767d49df5462367d72b09eb6b3cd621"),
        [GameAction.Leave] = (0xcfe690, 74, "c8cc6f5abe312801d619be841d484f38b56ff0e9bbb51dcea3bd31c769cb7fe4"),
        [GameAction.Invite] = (0xcfe5c0, 111, "5718529d080cff08d62be6f82f2e3174004525cba6fa3b968159c72e06d6a855")
    };
    private readonly SafeProcessHandle _handle;
    private readonly ulong _base;
    private readonly bool _canAct;
    private readonly uint? _expectedPlayer;
    private readonly Action<string, object?> _log;
    private readonly int _pid;
    private readonly long _creation;

    private NativeGameClient(int pid, ClientInfo? expected, bool canAct, Action<string, object?>? log)
    {
        if (!Environment.Is64BitProcess) throw new PlatformNotSupportedException("Use a versão x64 do protótipo.");
        _log = log ?? ((_, _) => { });
        _pid = pid;
        _canAct = canAct;
        _expectedPlayer = expected?.PlayerId;
        _handle = Native.OpenProcess(canAct ? 0x043au : 0x1010u, false, pid);
        if (_handle.IsInvalid) { _handle.Dispose(); throw new Win32Exception(Marshal.GetLastWin32Error(), "Não foi possível acessar o cliente selecionado."); }
        try
        {
            Alive();
            if (!Native.GetProcessTimes(_handle, out var created, out _, out _, out _)) throw new Win32Exception(Marshal.GetLastWin32Error());
            _creation = created;
            using var process = Process.GetProcessById(pid);
            var module = process.MainModule ?? throw new InvalidOperationException("Módulo principal indisponível.");
            _base = (ulong)module.BaseAddress.ToInt64();
            using var stream = File.OpenRead(module.FileName);
            var hash = Convert.ToHexStringLower(SHA256.HashData(stream));
            if (hash != SupportedHash) throw new InvalidOperationException("Este executável não corresponde ao perfil beta suportado pelo protótipo.");
            if (expected is not null && (expected.CreationTime != _creation || expected.Base != _base))
                throw new InvalidOperationException("O processo foi reiniciado. Atualize a lista de clientes.");
            if (canAct) foreach (var action in Functions.Keys) VerifyCode(action);
        }
        catch { _handle.Dispose(); throw; }
    }

    public static NativeGameClient Open(ClientInfo info, bool canAct, Action<string, object?>? log = null) => new(info.Pid, info, canAct, log);

    public static (ClientInfo[] Clients, string[] Errors) Discover()
    {
        var clients = new List<ClientInfo>();
        var errors = new List<string>();
        foreach (var process in Process.GetProcessesByName("elementclient_64_beta"))
        {
            using (process)
            {
                try
                {
                    using var client = new NativeGameClient(process.Id, null, false, null);
                    var state = client.Read();
                    clients.Add(new(process.Id, client._creation, client._base, state.PlayerId, state.LeaderId, state.Members, process.MainWindowTitle,
                        client.TryReadCharacterName(state.PlayerId)));
                }
                catch (Exception ex) { errors.Add($"PID {process.Id}: {ex.Message}"); }
            }
        }
        return (clients.OrderByDescending(c => c.LeaderId == c.PlayerId).ThenBy(c => c.Pid).ToArray(), errors.ToArray());
    }

    private void Alive()
    {
        if (!Native.GetExitCodeProcess(_handle, out var code) || code != 259)
            throw new InvalidOperationException("O cliente selecionado foi encerrado.");
    }

    private byte[] Bytes(ulong address, int length)
    {
        if (address < 0x10000 || address > 0x7fffffffffff || length is <= 0 or > 4096)
            throw new InvalidDataException("Endereço de leitura inválido.");
        var data = new byte[length];
        if (!Native.ReadProcessMemory(_handle, (nint)address, data, (nuint)length, out var read) || read != (nuint)length)
            throw new InvalidOperationException("A leitura do cliente ficou indisponível. Nenhum novo comando será enviado.");
        return data;
    }
    private ulong U64(ulong address) => BitConverter.ToUInt64(Bytes(address, 8));
    private uint U32(ulong address) => BitConverter.ToUInt32(Bytes(address, 4));
    private ulong Host() => U64(U64(U64(_base + 0x1becd78) + 0x38) + 0x78);

    private string? TryReadCharacterName(uint expectedId)
    {
        // Campo sustentado pelo handler de convite e validado nos três clientes.
        // O nome é opcional e nunca substitui ID/instância como identidade.
        try
        {
            var host = Host();
            if (U32(host + 0x948) != expectedId) return null;
            var pointer = U64(host + 0xd48);
            var bytes = new List<byte>(128);
            for (var index = 0; index < 64; index++)
            {
                var unit = Bytes(pointer + (ulong)index * 2, 2);
                bytes.AddRange(unit);
                if (unit[0] == 0 && unit[1] == 0) break;
            }
            if (Host() != host || U32(host + 0x948) != expectedId || U64(host + 0xd48) != pointer) return null;
            return CharacterNames.Decode(bytes.ToArray());
        }
        catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException)
        {
            return null;
        }
    }

    public PartySnapshot Read()
    {
        Alive();
        var host = Host();
        if (U64(host) != _base + 0x156e440) throw new InvalidDataException("Tipo do personagem incompatível com o perfil.");
        var player = U32(host + 0x948);
        if (player == 0 || _expectedPlayer.HasValue && player != _expectedPlayer)
            throw new InvalidOperationException("O personagem mudou. Atualize a seleção de cliente.");
        var team = U64(host + 0xe28);
        if (team == 0)
        {
            if (Host() != host || U64(host + 0xe28) != 0 || U32(host + 0x948) != player)
                throw new SnapshotPendingException("A PT está sendo atualizada.");
            return new(player, null, []);
        }
        if (U64(team) != _base + 0x15bd840) throw new InvalidDataException("Estrutura de PT incompatível com o perfil.");
        var leader = U32(team + 8);
        var count = U32(team + 0x28);
        var vector = U64(team + 0x20);
        if (count == 0) throw new SnapshotPendingException("A PT ainda está sendo formada.");
        if (count > 10) throw new InvalidDataException("Quantidade de integrantes fora do perfil suportado.");
        var members = new uint[count];
        var addresses = new ulong[count];
        for (var index = 0; index < count; index++)
        {
            addresses[index] = U64(vector + (ulong)index * 8);
            members[index] = U32(addresses[index] + 0x18);
        }
        if (Host() != host || U64(host + 0xe28) != team || U32(host + 0x948) != player
            || U32(team + 8) != leader || U32(team + 0x28) != count || U64(team + 0x20) != vector)
            throw new SnapshotPendingException("O grupo mudou durante a leitura.");
        for (var index = 0; index < count; index++)
            if (U64(vector + (ulong)index * 8) != addresses[index] || U32(addresses[index] + 0x18) != members[index])
                throw new SnapshotPendingException("Os integrantes estão sendo atualizados.");
        if (members.Any(id => id == 0) || members.Distinct().Count() != count || !members.Contains(player) || !members.Contains(leader))
            throw new InvalidDataException("Os IDs do grupo estão inconsistentes.");
        return new(player, leader, members);
    }

    private void VerifyCode(GameAction action)
    {
        var code = Functions[action];
        if (Convert.ToHexStringLower(SHA256.HashData(Bytes(_base + code.Rva, code.Length))) != code.Hash)
            throw new InvalidOperationException("Uma rotina do cliente difere do perfil validado. Operação bloqueada.");
    }

    public void Invoke(GameAction action, uint target, CancellationToken cancellation)
    {
        if (!_canAct) throw new InvalidOperationException("Esta conexão é somente leitura.");
        cancellation.ThrowIfCancellationRequested();
        Alive();
        Read();
        if (action != GameAction.Leave && (target == 0 || target == _expectedPlayer))
            throw new InvalidOperationException("Destinatário inválido.");
        VerifyCode(action);
        var address = _base + Functions[action].Rva;
        _log("native_request", new { pid = _pid, action = action.ToString(), target, address = $"0x{address:x}" });
        using var thread = Native.CreateRemoteThread(_handle, 0, 0, (nint)address, (nint)target, 0, out var id);
        if (thread.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error(), "A chamada no cliente não foi iniciada.");
        var wait = Native.WaitForSingleObject(thread, 5000);
        if (wait != 0) throw new OperationUncertainException("A chamada ficou pendente. Não será repetida; confira o jogo.");
        if (!Native.GetExitCodeThread(thread, out var code)) throw new Win32Exception(Marshal.GetLastWin32Error());
        if (code is 0xc0000005 or 0xc000001d or 0xc0000409 or 0xc0000374)
            throw new OperationUncertainException($"A chamada terminou com exceção ({code:x}). Operação interrompida.");
        _log("native_return", new { action = action.ToString(), threadId = id, code, note = "Função void; confirmar por estado." });
    }

    public void Dispose() => _handle.Dispose();

    private static class Native
    {
        [DllImport("kernel32.dll", SetLastError = true)] internal static extern SafeProcessHandle OpenProcess(uint access, [MarshalAs(UnmanagedType.Bool)] bool inherit, int pid);
        [DllImport("kernel32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] internal static extern bool ReadProcessMemory(SafeProcessHandle process, nint address, [Out] byte[] data, nuint size, out nuint read);
        [DllImport("kernel32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] internal static extern bool GetProcessTimes(SafeProcessHandle process, out long created, out long exited, out long kernel, out long user);
        [DllImport("kernel32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] internal static extern bool GetExitCodeProcess(SafeProcessHandle process, out uint code);
        [DllImport("kernel32.dll", SetLastError = true)] internal static extern SafeWaitHandle CreateRemoteThread(SafeProcessHandle process, nint attributes, nuint stackSize, nint start, nint parameter, uint flags, out uint id);
        [DllImport("kernel32.dll", SetLastError = true)] internal static extern uint WaitForSingleObject(SafeWaitHandle handle, uint milliseconds);
        [DllImport("kernel32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] internal static extern bool GetExitCodeThread(SafeWaitHandle thread, out uint code);
    }
}
