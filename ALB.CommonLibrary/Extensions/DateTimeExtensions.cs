namespace ALB.CommonLibrary.Extensions;

public static class DateTimeExtensions
{
    public static TimeOnly ToTimeOnly(this DateTime dateTime)
    {
        return TimeOnly.FromDateTime(dateTime);
    }

    public static DateOnly ToDateOnly(this DateTime dateTime)
    {
        return DateOnly.FromDateTime(dateTime);
    }
    public static DateOnly? ToDateOnly(this DateTime? dateTime)
    {
        if (dateTime == null) return null;
        return DateOnly.FromDateTime((DateTime)dateTime);
    }

    public static DateTime ToDateTime(this DateOnly dateOnly)
    {
        return dateOnly.ToDateTime(TimeOnly.MinValue);
    }
    public static DateTime? ToDateTime(this DateOnly? dateOnly)
    {
        if (dateOnly is null) return null;
        return (dateOnly ?? DateOnly.FromDayNumber(1)).ToDateTime(TimeOnly.MinValue);
    }

    /// <summary>
    /// Возвращает текущий год, если дата null (год от Now).
    /// Иначе выделяет год из даты
    /// </summary>
    /// <param name="dateOnly"></param>
    /// <returns></returns>
    public static int Year(this DateOnly? dateOnly)
    {
        if (dateOnly is null) return DateTime.Now.Year;
        DateOnly d = (DateOnly)dateOnly;

        return d.ToDateTime().Year;
    }

    public static DateTime TruncateToSeconds(this DateTime dateTime)
    {
        var timeSpan = TimeSpan.FromSeconds(1); // Truncate to whole second
        //if (timeSpan == TimeSpan.Zero) return dateTime; // Or could throw an ArgumentException
        if (dateTime == DateTime.MinValue || dateTime == DateTime.MaxValue)
            return dateTime; // do not modify "guard" values

        return dateTime.AddTicks(-(dateTime.Ticks % timeSpan.Ticks));
    }
}
