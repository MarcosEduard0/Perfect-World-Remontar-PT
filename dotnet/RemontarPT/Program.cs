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
            try { InterfaceChecks.Run(args[1]); }
            catch (Exception ex)
            {
                File.WriteAllText(args[1], JsonSerializer.Serialize(new { passed = false, exception = ex.ToString() }));
                Environment.ExitCode = 1;
            }
            return;
        }
        using var mutex = new Mutex(true, "Local\\PW.RemontarPT.Prototype", out var created);
        if (!created)
        {
            MessageBox.Show("O Remontar PT já está aberto. Use a janela existente.", "Remontar PT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        Application.ThreadException += (_, e) =>
        {
            try { new ErrorLog(LocalFiles.Logs).Record("Interface", "Falha inesperada na interface.", e.Exception); }
            catch { /* O popup permanece disponível se o disco não puder ser escrito. */ }
            MessageBox.Show("Ocorreu uma falha inesperada. Feche e abra a aplicação antes de continuar.", "Remontar PT", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        try { Application.Run(new MainForm()); }
        catch (Exception ex)
        {
            try { new ErrorLog(LocalFiles.Logs).Record("Iniciar aplicação", "Não foi possível abrir o Remontar PT.", ex); }
            catch { }
            MessageBox.Show("Não foi possível abrir o Remontar PT. Confira os arquivos da aplicação.", "Remontar PT", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { mutex.ReleaseMutex(); }
    }
}
