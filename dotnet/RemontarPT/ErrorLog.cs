using System.Text;
using System.Text.Json;

namespace RemontarPT;

public sealed class ErrorLog(string directory)
{
    // Construir este objeto ou concluir uma operação não cria pasta/arquivo.
    public string Record(string operation, string message, Exception? exception = null, object? context = null)
    {
        var now = DateTimeOffset.Now;
        var content = JsonSerializer.Serialize(new
        {
            timestamp = now,
            operation,
            message,
            exception = exception?.ToString(),
            context
        }, new JsonSerializerOptions { WriteIndented = true });
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"erro-{now:yyyyMMdd-HHmmss-fff}-{Guid.NewGuid():N}.json");
        var temporary = path + ".tmp";
        try
        {
            File.WriteAllText(temporary, content + Environment.NewLine, new UTF8Encoding(false));
            File.Move(temporary, path);
            return path;
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
