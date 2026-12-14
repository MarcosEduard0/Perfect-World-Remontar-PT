using System.Diagnostics;
using RemontarPT.Core;

namespace RemontarPT;

internal sealed class MainForm : Form
{
    private readonly ComboBox _clients = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Name = "Clients" };
    private readonly Button _refresh = new() { Text = "Atualizar clientes", AutoSize = true };
    private readonly Button _remount = new() { Text = "Remontar PT", AutoSize = true, Enabled = false, BackColor = Color.RoyalBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(14, 7, 14, 7), Name = "Remount" };
    private readonly Button _stop = new() { Text = "Parar", AutoSize = true, Enabled = false };
    private readonly Button _chooseKey = new() { Text = "Definir atalho…", AutoSize = true, Name = "ChooseHotkey" };
    private readonly Label _hotkeyLabel = new() { Text = "Não configurado", AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
    private readonly Label _status = new() { Text = "Selecione o cliente líder para começar.", Dock = DockStyle.Fill, AutoSize = false, AutoEllipsis = true };
    private readonly TextBox _members = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle };
    private readonly ProgressBar _progress = new() { Dock = DockStyle.Fill };
    private readonly bool _smoke;
    private Preferences _settings;
    private HotkeyBinding? _hotkeys;
    private CancellationTokenSource? _cancellation;
    private int _running;
    private bool _refreshing;
    private bool _needsReview;
    private bool _closeAfterStop;

    public MainForm(bool smoke = false)
    {
        _smoke = smoke;
        _settings = smoke ? new() : LocalFiles.Load();
        Text = "Remontar PT — Protótipo";
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(247, 249, 252);
        ClientSize = new Size(730, 560);
        MinimumSize = new Size(740, 600);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 1, RowCount = 9 };
        foreach (var height in new[] { 43, 26, 39, 50, 52, 46, 27 }) root.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        root.Controls.Add(new Label { Text = "Remontar grupo", AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold) }, 0, 0);
        root.Controls.Add(new Label { Text = "Cliente do jogo", AutoSize = true }, 0, 1);
        var selection = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        selection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        selection.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        selection.Controls.Add(_clients, 0, 0); selection.Controls.Add(_refresh, 1, 0);
        root.Controls.Add(selection, 0, 2);
        var hotkeys = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        hotkeys.Controls.Add(_chooseKey); hotkeys.Controls.Add(_hotkeyLabel);
        root.Controls.Add(hotkeys, 0, 3);
        root.Controls.Add(new Label { Text = "O botão e o atalho agem no cliente selecionado, inclusive em segundo plano.\nOs integrantes precisam aceitar os convites no jogo.", Dock = DockStyle.Fill, ForeColor = Color.DimGray }, 0, 4);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
        actions.Controls.Add(_remount); actions.Controls.Add(_stop);
        root.Controls.Add(actions, 0, 5);
        root.Controls.Add(new Label { Text = "Integrantes preservados", AutoSize = true }, 0, 6);
        root.Controls.Add(_members, 0, 7);
        var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 12)); footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        footer.Controls.Add(_progress, 0, 0); footer.SetColumnSpan(_progress, 2);
        footer.Controls.Add(_status, 0, 1);
        var logs = new LinkLabel { Text = "Ver registros", AutoSize = true, Dock = DockStyle.Fill };
        logs.LinkClicked += (_, _) => { Directory.CreateDirectory(LocalFiles.Logs); Process.Start(new ProcessStartInfo(LocalFiles.Logs) { UseShellExecute = true }); };
        footer.Controls.Add(logs, 1, 1); root.Controls.Add(footer, 0, 8);
        Controls.Add(root);
        _refresh.Click += async (_, _) => await RefreshClientsAsync();
        _clients.SelectedIndexChanged += (_, _) => UpdateSelection();
        _chooseKey.Click += (_, _) => ChooseHotkey();
        _remount.Click += async (_, _) => await StartAsync();
        _stop.Click += (_, _) => { _cancellation?.Cancel(); _status.Text = "Parando antes do próximo comando…"; };
        Shown += async (_, _) =>
        {
            if (_smoke) return;
            _hotkeys = new(Handle);
            try { _hotkeys.Apply(_settings.Hotkey); _hotkeyLabel.Text = _hotkeys.Current?.ToString() ?? "Não configurado"; }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Atalho indisponível", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            await RefreshClientsAsync();
        };
        FormClosing += (_, e) =>
        {
            if (_running != 0) { e.Cancel = true; _closeAfterStop = true; _cancellation?.Cancel(); _status.Text = "Aguardando encerrar a operação pendente…"; }
            else _hotkeys?.Dispose();
        };
        SetEnabled();
    }

    public object SmokeState() => new { manualButton = _remount.Text, manualDisabledWithoutClient = !_remount.Enabled,
        hotkeyButton = _chooseKey.Text, registeredHotkey = _hotkeys?.Current, stopDisabledWhenIdle = !_stop.Enabled,
        automaticActions = false, manualButtonVisible = _remount.Visible, hotkeyButtonVisible = _chooseKey.Visible,
        clientSelectorCreated = _clients.IsHandleCreated, width = Width, height = Height };

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x312 && _hotkeys?.Matches(m.WParam) == true)
        {
            if (!_smoke && _running == 0 && !_refreshing && !_needsReview) _ = StartAsync();
            return;
        }
        base.WndProc(ref m);
    }

    private void SetEnabled()
    {
        var idle = _running == 0 && !_refreshing;
        _clients.Enabled = idle;
        _refresh.Enabled = idle;
        _chooseKey.Enabled = idle;
        _stop.Enabled = _running != 0;
        _remount.Enabled = idle && !_needsReview && _clients.SelectedItem is ClientInfo info && info.LeaderId == info.PlayerId && info.Members.Length >= 2;
        _remount.BackColor = _remount.Enabled ? Color.RoyalBlue : Color.FromArgb(225, 230, 237);
        _remount.ForeColor = _remount.Enabled ? Color.White : Color.DimGray;
    }

    private void UpdateSelection()
    {
        if (_running != 0 || _refreshing) return;
        if (_clients.SelectedItem is ClientInfo info)
        {
            _members.Text = string.Join(Environment.NewLine, info.Members.Select(id => $"ID {id}{(id == info.PlayerId ? " — você" : "")}{(id == info.LeaderId ? " — líder" : "")}"));
            _status.Text = info.LeaderId == info.PlayerId && info.Members.Length >= 2 ? "Pronto para remontar a PT selecionada." : "Selecione o líder de uma PT com pelo menos dois integrantes.";
        }
        else { _members.Clear(); _status.Text = "Selecione o cliente líder para começar."; }
        SetEnabled();
    }

    private async Task RefreshClientsAsync()
    {
        if (_running != 0 || _refreshing) return;
        var selected = (_clients.SelectedItem as ClientInfo)?.PlayerId ?? _settings.CharacterId;
        _refreshing = true; SetEnabled(); _status.Text = "Consultando clientes…";
        try
        {
            var result = await Task.Run(NativeGameClient.Discover);
            _clients.DataSource = result.Clients;
            var index = Array.FindIndex(result.Clients, c => c.PlayerId == selected);
            _clients.SelectedIndex = index >= 0 ? index : result.Clients.Length == 1 ? 0 : -1;
            _needsReview = false;
            if (result.Errors.Length > 0)
            {
                using var log = new RunLog(); log.Write("discovery_errors", result.Errors);
            }
            if (result.Clients.Length == 0)
                _status.Text = result.Errors.Length > 0 ? result.Errors[0] : "Nenhum cliente beta compatível foi encontrado.";
        }
        catch (Exception ex) { _status.Text = ex.Message; }
        finally { _refreshing = false; if (_clients.Items.Count > 0) UpdateSelection(); SetEnabled(); }
    }

    private void ChooseHotkey()
    {
        if (_smoke || _running != 0) return;
        using var dialog = new HotkeyDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _hotkeys ??= new(Handle);
            _hotkeys.Apply(dialog.Chord);
            _settings.Hotkey = _hotkeys.Current;
            _hotkeyLabel.Text = _hotkeys.Current?.ToString() ?? "Não configurado";
            LocalFiles.Save(_settings);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Configuração do atalho", MessageBoxButtons.OK, MessageBoxIcon.Information); }
    }

    private async Task StartAsync()
    {
        if (_smoke || _refreshing || _needsReview || !_remount.Enabled || _clients.SelectedItem is not ClientInfo info) return;
        if (Interlocked.CompareExchange(ref _running, 1, 0) != 0) return;
        _cancellation = new();
        SetEnabled();
        _progress.Value = 0;
        try
        {
            _settings.CharacterId = info.PlayerId;
            LocalFiles.Save(_settings);
            using var log = new RunLog();
            log.Write("selected_client", info);
            var updates = new Progress<RunProgress>(p =>
            {
                _status.Text = p.Message;
                _progress.Maximum = Math.Max(1, p.Total);
                _progress.Value = Math.Clamp(p.Done, 0, _progress.Maximum);
                if (p.OriginalIds.Length > 0) _members.Text = string.Join(Environment.NewLine, p.OriginalIds.Select(id => $"ID {id}{(id == info.PlayerId ? " — você" : "")}"));
            });
            try
            {
                var cancellation = _cancellation.Token;
                var result = await Task.Run(async () =>
                {
                    using var client = NativeGameClient.Open(info, true, log.Write);
                    return await new RemountEngine(client, log.Write, updates).RunAsync(cancellation);
                });
                _needsReview = !result.Reformed;
                _status.Text = result.Reformed ? "Nova PT confirmada com todos os integrantes originais." : "Convites solicitados; formação completa não confirmada. Confira no jogo e atualize os clientes.";
                log.Write("completed", result);
            }
            catch (OperationCanceledException)
            {
                _needsReview = true; _status.Text = "Interrompido. Confira o grupo e atualize os clientes antes de continuar.";
                log.Write("cancelled", new { note = "Comandos anteriores podem ter sido aplicados; nenhum reenvio automático." });
            }
            catch (Exception ex)
            {
                _needsReview = true; _status.Text = ex.Message;
                log.Write("stopped", new { ex.Message, ex.StackTrace });
            }
        }
        catch (Exception ex) { _needsReview = true; _status.Text = ex.Message; }
        finally
        {
            _cancellation.Dispose(); _cancellation = null;
            Interlocked.Exchange(ref _running, 0); SetEnabled();
            if (_closeAfterStop) Close();
        }
    }
}
