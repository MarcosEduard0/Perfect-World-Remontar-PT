using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using RemontarPT.Core;

namespace RemontarPT;

internal static class InterfaceChecks
{
    public static void Run(string path)
    {
        var checks = new List<string>();
        void Check(bool condition, string name, string? details = null)
        {
            if (!condition) throw new InvalidOperationException("Falhou: " + name + (details is null ? "" : ": " + details));
            checks.Add(name);
        }
        var directory = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, "ui-falhas-" + Guid.NewGuid().ToString("N"));
        var application = new FakeApplication();
        var preferences = new MemoryPreferences();
        var popups = new List<string>();
        using var form = new MainForm(true, application, preferences, new ErrorLog(directory), popups.Add)
        { ShowInTaskbar = false, Opacity = 0 };
        form.Show();
        PumpUntil(() => application.DiscoveryCount == 1 && form.ClientSelector.Enabled);
        var initial = JsonSerializer.SerializeToElement(form.SmokeState());
        Check(!initial.GetProperty("manualEnabled").GetBoolean(), "ação desabilitada sem seleção");
        Check(initial.GetProperty("width").GetInt32() <= 500 && initial.GetProperty("height").GetInt32() <= 300, "janela compacta com barra nativa");
        Check(initial.GetProperty("buttonsEqualSize").GetBoolean() && initial.GetProperty("buttonsSideBySide").GetBoolean(), "botões iguais e lado a lado");
        var leaves = Descendants(form).Where(c => c.Controls.Count == 0).ToArray();
        Check(leaves.Count(c => c is Label) == 2 && leaves.Count(c => c is Button) == 2 && leaves.Count(c => c is ComboBox) == 1 && leaves.Length == 5,
            "somente título, rótulo, dropdown e dois botões");
        Check(!Descendants(form).Any(c => c is ProgressBar or TextBox or LinkLabel), "sem lista, status, progresso ou link de registros");
        SaveImage(form, Path.ChangeExtension(path, ".png"));

        form.ClientSelector.SelectedIndex = 0;
        Check(JsonSerializer.SerializeToElement(form.SmokeState()).GetProperty("manualEnabled").GetBoolean(), "seleção habilita ação");
        SaveImage(form, Path.Combine(Path.GetDirectoryName(path)!, "interface-selecionado.png"));
        var discoveryBefore = application.DiscoveryCount;
        typeof(ComboBox).GetMethod("OnDropDown", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(form.ClientSelector, [EventArgs.Empty]);
        PumpUntil(() => application.DiscoveryCount == discoveryBefore + 1 && form.ClientSelector.Enabled);
        Check((form.ClientSelector.SelectedItem as ClientInfo)?.PlayerId == 1, "abrir dropdown atualiza e preserva personagem");
        PumpUntil(() => JsonSerializer.SerializeToElement(form.SmokeState()).GetProperty("manualEnabled").GetBoolean());

        var first = form.StartAsync();
        var busy = JsonSerializer.SerializeToElement(form.SmokeState());
        Check(busy.GetProperty("manualButton").GetString() == "Remontando..." && !busy.GetProperty("manualEnabled").GetBoolean() && !form.ClientSelector.Enabled,
            "execução altera texto e bloqueia controles", busy.GetRawText() + $"; chamadas={application.RunCount}; popup={string.Join(";", popups)}");
        var second = form.StartAsync();
        PumpUntil(() => second.IsCompleted);
        Check(application.RunCount == 1, "acionamento simultâneo não duplica execução");
        application.Complete(new(1));
        PumpUntil(() => first.IsCompleted);
        Check(!Directory.Exists(directory) && popups.Count == 0, "sucesso não cria log, arquivo vazio ou popup");
        Check(JsonSerializer.SerializeToElement(form.SmokeState()).GetProperty("manualButton").GetString() == "Iniciar remontagem", "conclusão restaura botão");

        var failed = form.StartAsync();
        application.Fail(new InvalidOperationException("Falha simulada do cliente."));
        PumpUntil(() => failed.IsCompleted);
        Check(popups.Count == 1, "falha solicita um popup nativo");
        var files = Directory.GetFiles(directory);
        Check(files.Length == 1 && new FileInfo(files[0]).Length > 0 && !files[0].EndsWith(".tmp"), "log criado somente na falha e nunca vazio");
        using (var error = JsonDocument.Parse(File.ReadAllText(files[0])))
        {
            Check(error.RootElement.GetProperty("operation").GetString() == "Transferir liderança"
                && error.RootElement.GetProperty("timestamp").GetString() is not null
                && error.RootElement.GetProperty("message").GetString()!.Contains("Falha simulada")
                && error.RootElement.GetProperty("exception").GetString()!.Contains("InvalidOperationException"),
                "erro contém horário, operação, mensagem e detalhes técnicos");
        }
        var refresh = form.RefreshClientsAsync();
        PumpUntil(() => refresh.IsCompleted && form.ClientSelector.Enabled);
        var invited = form.StartAsync();
        application.Complete(new(1));
        PumpUntil(() => invited.IsCompleted);
        Check(popups.Count == 1 && Directory.GetFiles(directory, "*.json").Length == 1,
            "convites solicitados concluem sem popup ou erro de aceite ausente");
        refresh = form.RefreshClientsAsync();
        PumpUntil(() => refresh.IsCompleted && form.ClientSelector.Enabled);
        var closing = form.StartAsync();
        form.Close();
        PumpUntil(() => closing.IsCompleted && !form.Visible);
        Check(popups.Count == 1 && Directory.GetFiles(directory, "*.json").Length == 1, "fechar durante execução cancela sem erro artificial");
        files = Directory.GetFiles(directory);
        Check(files.Length == 1 && files.All(file => file.EndsWith(".json") && new FileInfo(file).Length > 0), "somente falhas persistidas, sem temporários ou arquivos vazios");
        foreach (var file in files) File.Delete(file);
        Directory.Delete(directory);

        var configuredApplication = new FakeApplication();
        using var configured = new MainForm(true, configuredApplication, new MemoryPreferences
        { Value = new() { Hotkey = new((uint)Keys.F8, 0) } }, new ErrorLog(directory), popups.Add)
        { ShowInTaskbar = false, Opacity = 0 };
        configured.Show();
        PumpUntil(() => configuredApplication.DiscoveryCount == 1 && configured.ClientSelector.Enabled);
        var configuredState = JsonSerializer.SerializeToElement(configured.SmokeState());
        Check(configuredState.GetProperty("hotkeyButton").GetString() == "Hotkey: F8", "tecla persistida aparece diretamente no botão");
        SaveImage(configured, Path.Combine(Path.GetDirectoryName(path)!, "interface-hotkey.png"));
        configured.Close();
        Check(!Directory.Exists(directory), "fechamento sem erro não cria log");
        File.WriteAllText(path, JsonSerializer.Serialize(new { scope = "Interface simulada: nenhum acesso ao jogo ou comando real.", passed = checks.Count, checks, initial, configured = configuredState },
            new JsonSerializerOptions { WriteIndented = true }));
    }

    private static IEnumerable<Control> Descendants(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (var descendant in Descendants(child)) yield return descendant;
        }
    }
    private static void SaveImage(Form form, string path)
    {
        form.PerformLayout();
        using var image = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        image.Save(path);
    }
    private static void PumpUntil(Func<bool> ready)
    {
        var watch = Stopwatch.StartNew();
        while (true)
        {
            if (watch.Elapsed > TimeSpan.FromSeconds(4)) throw new TimeoutException("A interface simulada não respondeu.");
            Application.DoEvents();
            if (ready()) return;
            Thread.Sleep(5);
        }
    }
    private sealed class MemoryPreferences : IPreferencesStore
    {
        public Preferences Value { get; set; } = new();
        public Preferences Load() => Value;
        public void Save(Preferences settings) => Value = settings;
    }
    private sealed class FakeApplication : IClientApplication
    {
        public int DiscoveryCount { get; private set; }
        public int RunCount { get; private set; }
        private TaskCompletionSource<RunResult>? _pending;
        public async Task<(ClientInfo[] Clients, string[] Errors)> DiscoverAsync()
        {
            DiscoveryCount++;
            await Task.Delay(10);
            return ([new(101, 1, 0, 1, 1, [1, 2], "Teste", "Cliente de teste"),
                new(102, 2, 0, 2, 1, [1, 2], "Teste", "Outro cliente de teste")], []);
        }
        public Task<RunResult> RemountAsync(ClientInfo client, Action<string, object?> observe, CancellationToken cancellation)
        {
            RunCount++;
            observe("original_plan", RemountPlan.Create(new(1, 1, [1, 2])));
            observe("request_intent", new { action = "Transfer", target = 2 });
            _pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
            return _pending.Task.WaitAsync(cancellation);
        }
        public void Complete(RunResult result) => _pending!.SetResult(result);
        public void Fail(Exception exception) => _pending!.SetException(exception);
    }
}
