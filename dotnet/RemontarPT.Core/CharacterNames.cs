using System.Text;

namespace RemontarPT.Core;

public static class CharacterNames
{
    private static readonly Encoding Utf16 = new UnicodeEncoding(false, false, true);

    public static string? Decode(byte[] bytes)
    {
        if (bytes.Length is < 2 or > 128 || bytes.Length % 2 != 0) return null;
        var end = -1;
        for (var index = 0; index < bytes.Length; index += 2)
            if (bytes[index] == 0 && bytes[index + 1] == 0) { end = index; break; }
        if (end <= 0) return null;
        try
        {
            var name = Utf16.GetString(bytes, 0, end);
            return string.IsNullOrWhiteSpace(name) || name.Any(char.IsControl) ? null : name;
        }
        catch (DecoderFallbackException) { return null; }
    }
}
