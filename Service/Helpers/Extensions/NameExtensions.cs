using Service.Helpers.Exceptions;

namespace Service.Helpers.Extentions;

public static class NameExtensions
{
    public static string NormalizeRequiredText(string? value, string emptyMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ShopException(emptyMessage);

        return value.Trim();
    }

    public static bool ContainsName(this string name, string text) =>
        name.Contains(text, StringComparison.CurrentCultureIgnoreCase);

    public static bool MatchesName(this string name, string text) =>
        name.Equals(text, StringComparison.CurrentCultureIgnoreCase);
}
