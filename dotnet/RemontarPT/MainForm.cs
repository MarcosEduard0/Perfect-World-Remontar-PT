using System.Text.Json;
using RemontarPT.Core;

namespace RemontarPT;

internal sealed class MainForm : Form
{
    private readonly ComboBox _clients = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill,
        FlatStyle = FlatStyle.Flat, BackColor = Color.White, Name = "Clients", DropDownWidth = 760
    };
    private readonly ActionButton _chooseKey = new()
    {
        Text = "Configurar hotkey", Glyph = ButtonGlyph.Gear, Dock = DockStyle.Fill, Name = "ChooseHotkey"
    };
    private readonly ActionButton _remount = new()
    {
        Text = "Iniciar remontagem", Glyph = ButtonGlyph.Play, Primary = true,
        Dock = DockStyle.Fill, Name = "Remount", Enabled = false
    };
    private readonly bool _testMode;
    private readonly IClientApplication _application;
    private readonly IPreferencesStore _store;
    private readonly ErrorLog _errors;
    private readonly Action<string> _showError;
    private Preferences _settings;
    private readonly Exception? _startupError;
    private HotkeyBinding? _hotkeys;
    private CancellationTokenSource? _cancellation;
    private int _running;
    private bool _refreshing;
    private bool _openingRefreshedList;
    private bool _needsReview;
    private bool _closeAfterStop;
    private bool _closing;

    public MainForm(bool testMode = false, IClientApplication? application = null,
        IPreferencesStore? preferences = null, ErrorLog? errors = null, Action<string>? showError = null)
    {
        if (testMode && application is null) throw new ArgumentException("O teste da interface exige um backend simulado.");
        _testMode = testMode;
        _application = application ?? new ClientApplication();
        _store = preferences ?? new PreferencesStore();
        _errors = errors ?? new ErrorLog(LocalFiles.Logs);
        _showError = showError ?? (message => MessageBox.Show(this, message, "Remontar PT", MessageBoxButtons.OK, MessageBoxIcon.Error));
        try { _settings = _store.Load(); }
        catch (Exception ex) { _settings = new(); _startupError = ex; }

        Text = "Remontar PT";
        using (var iconStream = typeof(MainForm).Assembly.GetManifestResourceStream("RemontarPT.ApplicationIcon.ico")
            ?? throw new InvalidOperationException("Ícone da aplicação não encontrado."))
        {
            Icon = new Icon(iconStream);
        }
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(247, 248, 250);
        ClientSize = new Size(444, 221);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(20, 14, 20, 18), ColumnCount = 1, RowCount = 7
        };
        foreach (var height in new[] { 40, 8, 24, 30, 22, 44 }) root.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(new Label
        {
            Text = "Remontar grupo", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 18, FontStyle.Bold), Margin = Padding.Empty, ForeColor = Color.FromArgb(25, 29, 36)
        }, 0, 0);
        root.Controls.Add(new Label
        {
            Text = "Cliente do jogo", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty
        }, 0, 2);
        _clients.Margin = Padding.Empty;
        _clients.AccessibleName = "Cliente do jogo";
        root.Controls.Add(new ClientField(_clients), 0, 3);
        var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Margin = Padding.Empty };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 12));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.Controls.Add(_chooseKey, 0, 0);
        actions.Controls.Add(_remount, 2, 0);
        root.Controls.Add(actions, 0, 5);
        Controls.Add(root);

        _clients.DropDown += async (_, _) =>
        {
            if (_openingRefreshedList || _refreshing || _running != 0) return;
            _clients.DroppedDown = false;
            await RefreshClientsAsync(reopen: true);
        };
        _clients.SelectedIndexChanged += (_, _) => SetEnabled();
        _clients.SelectionChangeCommitted += (_, _) =>
        {
            if (_clients.SelectedItem is not ClientInfo selected) return;
            _settings.CharacterId = selected.PlayerId;
            try { _store.Save(_settings); }
            catch (Exception ex) { ReportFailure("Salvar seleção", "Não foi possível salvar o cliente escolhido.", ex); }
        };
        _chooseKey.Click += (_, _) => ChooseHotkey();
        _remount.Click += async (_, _) => await StartAsync();
        Shown += async (_, _) =>
        {
            if (_startupError is not null)
                ReportFailure("Carregar configurações", "Não foi possível carregar suas preferências. Configure a hotkey novamente.", _startupError);
            if (!_testMode)
            {
                _hotkeys = new(Handle);
                try { _hotkeys.Apply(_settings.Hotkey); }
                catch (Exception ex)
                {
                    ReportFailure("Registrar hotkey", "A hotkey salva está ocupada ou indisponível. Escolha outra tecla.", ex);
                }
            }
            UpdateHotkeyButton();
            await RefreshClientsAsync();
        };
        FormClosing += (_, e) =>
        {
            if (_running != 0)
            {
                e.Cancel = true;
                _closeAfterStop = true;
                _cancellation?.Cancel();
            }
            else
            {
                _closing = true;
                _hotkeys?.Dispose();
            }
        };
        UpdateHotkeyButton();
        SetEnabled();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x312 && _hotkeys?.Matches(m.WParam) == true)
        {
            if (_running == 0 && !_refreshing && !_needsReview) _ = StartAsync();
            return;
        }
        base.WndProc(ref m);
    }

    private void UpdateHotkeyButton()
    {
        var chord = _testMode ? _settings.Hotkey : _hotkeys?.Current;
        _chooseKey.Text = chord is null ? "Configurar hotkey" : $"Hotkey: {chord.ToString().Replace(" + ", "+")}";
        _chooseKey.AccessibleName = _chooseKey.Text;
    }

    private void SetEnabled()
    {
        if (IsDisposed || _closing) return;
        var idle = _running == 0 && !_refreshing;
        _clients.Enabled = idle;
        _chooseKey.Enabled = idle;
        _remount.Enabled = idle && !_needsReview && _clients.SelectedItem is ClientInfo;
        _remount.Busy = _running != 0;
        _remount.Text = _running != 0 ? "Remontando..." : "Iniciar remontagem";
    }

    internal async Task RefreshClientsAsync(bool reopen = false)
    {
        if (_running != 0 || _refreshing || _closing) return;
        var selected = _clients.SelectedItem as ClientInfo;
        var selectedId = selected?.PlayerId ?? _settings.CharacterId;
        _refreshing = true;
        SetEnabled();
        try
        {
            var result = await _application.DiscoverAsync();
            if (_closing || IsDisposed) return;
            _clients.DataSource = result.Clients;
            var exact = selected is null ? -1 : Array.FindIndex(result.Clients,
                client => client.Pid == selected.Pid && client.CreationTime == selected.CreationTime && client.PlayerId == selected.PlayerId);
            var matches = result.Clients.Select((client, index) => (client, index)).Where(item => item.client.PlayerId == selectedId).ToArray();
            _clients.SelectedIndex = exact >= 0 ? exact : matches.Length == 1 ? matches[0].index : result.Clients.Length == 1 ? 0 : -1;
            _needsReview = false;
            if (result.Errors.Length > 0)
                ReportFailure("Consultar clientes", "Um ou mais clientes do jogo não puderam ser lidos.", details: result.Errors);
        }
        catch (Exception ex)
        {
            if (!_closing && !IsDisposed)
            {
                _needsReview = true;
                ReportFailure("Consultar clientes", "Não foi possível atualizar os clientes do jogo.", ex);
            }
        }
        finally
        {
            _refreshing = false;
            if (!_closing && !IsDisposed)
            {
                SetEnabled();
                if (reopen && !_testMode && ContainsFocus)
                {
                    _openingRefreshedList = true;
                    try { _clients.DroppedDown = true; }
                    finally { _openingRefreshedList = false; }
                }
            }
        }
    }

    private void ChooseHotkey()
    {
        if (_running != 0 || _refreshing) return;
        using var dialog = new HotkeyDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        _hotkeys ??= new(Handle);
        var previous = _hotkeys.Current;
        try
        {
            _hotkeys.Apply(dialog.Chord);
            try
            {
                var updated = new Preferences { CharacterId = _settings.CharacterId, Hotkey = _hotkeys.Current };
                _store.Save(updated);
                _settings = updated;
            }
            catch (Exception saveError)
            {
                try { _hotkeys.Apply(previous); }
                catch (Exception restoreError) { throw new AggregateException("Falha ao salvar e restaurar a hotkey anterior.", saveError, restoreError); }
                throw;
            }
        }
        catch (Exception ex)
        {
            ReportFailure("Configurar hotkey", "Não foi possível aplicar ou salvar a hotkey. Escolha outra tecla ou confira as permissões.", ex);
        }
        finally { UpdateHotkeyButton(); }
    }

    internal async Task StartAsync()
    {
        if (_refreshing || _needsReview || !_remount.Enabled || _clients.SelectedItem is not ClientInfo info) return;
        if (Interlocked.CompareExchange(ref _running, 1, 0) != 0) return;
        _cancellation = new();
        SetEnabled();
        var operation = "Preparar remontagem";
        RemountPlan? plan = null;
        void Observe(string name, object? data)
        {
            // Contexto apenas em memória; não persistir eventos de sucesso.
            if (name == "original_plan" && data is RemountPlan original) plan = original;
            if (name is "request_intent" or "native_request")
            {
                var value = JsonSerializer.SerializeToElement(data);
                if (value.TryGetProperty("action", out var action)) operation = action.GetString() switch
                {
                    "Kick" => "Expulsar integrante", "Transfer" => "Transferir liderança",
                    "Leave" => "Sair da PT", "Invite" => "Convidar integrante", _ => "Remontar grupo"
                };
            }
        }
        try
        {
            _settings.CharacterId = info.PlayerId;
            _store.Save(_settings);
            await _application.RemountAsync(info, Observe, _cancellation.Token);
            _needsReview = false; // Conclusão é solicitar todos os convites, sem aguardar aceite.
        }
        catch (OperationCanceledException) when (_closeAfterStop)
        {
            _needsReview = true;
        }
        catch (Exception ex)
        {
            _needsReview = true;
            ReportFailure(operation, $"Não foi possível concluir a remontagem. {ex.Message}", ex,
                new { info.Pid, info.PlayerId, originalIds = plan?.OriginalIds });
        }
        finally
        {
            _cancellation.Dispose();
            _cancellation = null;
            Interlocked.Exchange(ref _running, 0);
            SetEnabled();
            if (_closeAfterStop) Close();
        }
    }

    private void ReportFailure(string operation, string message, Exception? exception = null, object? details = null)
    {
        try { _errors.Record(operation, message, exception, details); }
        catch { message += "\nNão foi possível salvar os detalhes do erro neste computador."; }
        if (!_closing) _showError(message);
    }

    internal object SmokeState() => new
    {
        title = Text, heading = "Remontar grupo", manualButton = _remount.Text,
        manualEnabled = _remount.Enabled, hotkeyButton = _chooseKey.Text,
        buttonsEqualSize = _remount.Size == _chooseKey.Size,
        buttonsSideBySide = _chooseKey.Left < _remount.Left && _chooseKey.Top == _remount.Top,
        busy = _running != 0, width = Width, height = Height,
        configuredHotkey = _settings.Hotkey?.ToString(), selectedClient = _clients.SelectedItem?.ToString()
    };

    internal ComboBox ClientSelector => _clients;
}
