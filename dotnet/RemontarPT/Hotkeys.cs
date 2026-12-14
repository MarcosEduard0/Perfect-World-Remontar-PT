using System.ComponentModel;
using System.Runtime.InteropServices;

namespace RemontarPT;

internal sealed class HotkeyBinding(nint handle) : IDisposable
{
    private int _id;
    private int _nextId = 100;
    public HotkeyChord? Current { get; private set; }
    public bool Matches(nint id) => _id != 0 && id == _id;
    public void Apply(HotkeyChord? chord)
    {
        if (chord == Current) return;
        if (chord is null)
        {
            Dispose();
            return;
        }
        if (!chord.IsValid) throw new InvalidOperationException("Escolha uma tecla válida.");
        var newId = ++_nextId;
        // Registrar a nova combinação antes de liberar a anterior preserva a
        // configuração funcional se a tecla escolhida já estiver ocupada.
        if (!RegisterHotKey(handle, newId, chord.Modifiers | 0x4000, chord.Key))
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Este atalho está ocupado ou indisponível. Escolha outro.");
        if (_id != 0) UnregisterHotKey(handle, _id);
        _id = newId;
        Current = chord;
    }
    public void Dispose()
    {
        if (_id != 0) UnregisterHotKey(handle, _id);
        _id = 0;
        Current = null;
    }
    [DllImport("user32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(nint handle, int id, uint modifiers, uint key);
    [DllImport("user32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(nint handle, int id);
}

internal sealed class HotkeyDialog : Form
{
    public HotkeyChord? Chord { get; private set; }
    public HotkeyDialog()
    {
        Text = "Configurar hotkey";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(430, 155);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        KeyPreview = true;
        var text = new Label { AutoSize = false, Dock = DockStyle.Top, Height = 90, Padding = new Padding(18),
            Text = "Pressione a tecla desejada.\nCtrl, Alt e Shift são opcionais. Esc cancela." };
        var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, AutoSize = true };
        var clear = new Button { Text = "Remover atalho", AutoSize = true };
        clear.Click += (_, _) => { Chord = null; DialogResult = DialogResult.OK; Close(); };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(12), FlowDirection = FlowDirection.RightToLeft };
        buttons.Controls.Add(cancel); buttons.Controls.Add(clear);
        Controls.Add(text); Controls.Add(buttons);
        CancelButton = cancel;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); return; }
            var mods = (e.Control ? 2u : 0) | (e.Alt ? 1u : 0) | (e.Shift ? 4u : 0);
            var chord = new HotkeyChord((uint)e.KeyCode, mods);
            if (!chord.IsValid) return;
            e.SuppressKeyPress = true;
            Chord = chord; DialogResult = DialogResult.OK; Close();
        };
    }
}
