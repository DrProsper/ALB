namespace ALB.DataModel.Data;

internal static class PostgreSqlDefaults
{
    public const string False = "false";
    public const string Zero = "0";
    public const string EmptyText = "''";
    public const string NewUuid = "gen_random_uuid()";
    public const string Now = "now()";
    public const string CurrentDate = "CURRENT_DATE";
    public const string CurrentTime = "CURRENT_TIME";
    public const string CurrentTimestamp = "CURRENT_TIMESTAMP";
}
