namespace ALB.AppModel.Services.Common;

internal static class DirectorySearch
{
    public static string ContainsPattern(string value) => Wrap(value.Trim());
    public static string Digits(string? value) => string.Concat((value ?? string.Empty).Where(char.IsAsciiDigit));

    private static string Wrap(string value) => "%" + value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_") + "%";
}
