namespace DispatchGuard.API.Http;

/// <summary>
/// Whatever the client typed reaches the log without line breaks or other control characters,
/// so a crafted path cannot forge extra log entries (CodeQL cs/log-forging).
/// </summary>
public static class LogText
{
    public static string Clean(string? typed)
    {
        if (string.IsNullOrEmpty(typed))
            return string.Empty;

        var withoutLineBreaks = typed.Replace("\r", string.Empty, StringComparison.Ordinal).Replace("\n", string.Empty, StringComparison.Ordinal);
        return new string([.. withoutLineBreaks.Where(character => !char.IsControl(character))]);
    }
}
