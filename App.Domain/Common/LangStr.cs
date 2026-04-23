namespace App.Domain.Common;

public class LangStr
{
    public string En { get; set; } = string.Empty;
    public string Et { get; set; } = string.Empty;
    public string Ru { get; set; } = string.Empty;

    public string Translate(string? culture)
    {
        var lang = culture?.Split('-', StringSplitOptions.RemoveEmptyEntries)[0].ToLowerInvariant();
        return lang switch
        {
            "et" when !string.IsNullOrWhiteSpace(Et) => Et,
            "ru" when !string.IsNullOrWhiteSpace(Ru) => Ru,
            _ => string.IsNullOrWhiteSpace(En) ? Et : En
        };
    }
}
