namespace ALB.CommonLibrary.Extensions;

public static class StringExtensions
{
    /// <summary>
    /// Обрамляет строку символами %str%
    /// </summary>
    /// <param name="str"></param>
    /// <returns>strin wuth percent chars</returns>
    public static string ToIlike(this string str)
    {
        return $"%{str}%";
    }
    public static string? ToIlike(this object? str)
    {
        return str is null ? null : $"%{str}%";
    }

    /// <summary>
    /// Проверяет на наличие в строке только цифр
    /// </summary>
    /// <param name="str"></param>
    /// <returns>bool</returns>
    public static bool IsDigitsOnly(this string? str)
    {
        return !string.IsNullOrEmpty(str) && str.All(char.IsDigit);

        //return str.All(c => c is >= '0' and <= '9');
    }
}
