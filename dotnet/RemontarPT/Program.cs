using System.Text.Json;
using RemontarPT.Core;

namespace RemontarPT;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length == 2 && args[0] == "--smoke")
        {
            using var form = new MainForm(smoke: true);
            form.ShowInTaskbar = false;
            form.Opacity = 0;
            form.Show();
            Application.DoEvents();
            form.PerformLayout();
            var result = JsonSerializer.SerializeToNode(form.SmokeState())!.AsObject();
            using (var otherWindow = new Form())
            using (var binding = new HotkeyBinding(form.Handle))
            using (var blocker = new HotkeyBinding(otherWindow.Handle))
            {
                var originalKey = new HotkeyChord((uint)Keys.F24, 7);
                var occupiedKey = new HotkeyChord((uint)Keys.F23, 7);
                binding.Apply(originalKey);
                blocker.Apply(occupiedKey);
                var conflict = false;
                try { binding.Apply(occupiedKey); }
                catch (System.ComponentModel.Win32Exception ex) when (ex.NativeErrorCode == 1409) { conflict = true; }
                result["hotkeyRegistrationVerified"] = binding.Current == originalKey;
                result["hotkeyConflictPreservesOld"] = conflict && binding.Current == originalKey;
                binding.Apply(null);
                blocker.Apply(originalKey);
                result["hotkeyReleaseVerified"] = blocker.Current == originalKey;
            }
            File.WriteAllText(args[1], result.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            using var bitmap = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
            bitmap.Save(Path.ChangeExtension(args[1], ".png"));
            form.Close();
            return;
        }
        using var mutex = new Mutex(true, "Local\\PW.RemontarPT.Prototype", out var created);
        if (!created)
        {
            MessageBox.Show("O protótipo já está aberto. Use a janela existente.", "Remontar PT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        try { Application.Run(new MainForm()); }
        finally { mutex.ReleaseMutex(); }
    }
}
