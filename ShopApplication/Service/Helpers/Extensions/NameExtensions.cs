using Service.Helpers.Constants;
using Service.Helpers.Exceptions;

namespace Service.Helpers.Extensions;

public static class NameExtensions
{
    public static string NormalizeRequiredText(string? value, string emptyMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ShopException(emptyMessage);

        return value.Trim();
    }

    public static string NormalizeCategoryName(string? value, string emptyMessage)
    {
        string normalized = NormalizeRequiredText(value, emptyMessage);
        normalized = string.Join(' ', normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        if (normalized.Any(character => !char.IsLetter(character) && !char.IsWhiteSpace(character)))
            throw new ShopException(Messages.InvalidCategoryName);

        return normalized;
    }

    public static bool ContainsName(this string name, string text) =>
        name.Contains(text, StringComparison.CurrentCultureIgnoreCase);

    public static bool MatchesName(this string name, string text) =>
        name.Equals(text, StringComparison.CurrentCultureIgnoreCase);
}
