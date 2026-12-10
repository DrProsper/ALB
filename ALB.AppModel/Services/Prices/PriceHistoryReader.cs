using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace ALB.AppModel.Services.Prices;

public sealed record PricePoint(int SnapshotId, DateOnly SnapshotDate, DateOnly? PriceDate, double? Base, double? Special);

public sealed class PriceHistoryReader(PriceCatalog catalog, IConfiguration configuration)
{
    private const string ArchivePathSetting = "PriceList:ArchivePath";
    public async Task<List<PricePoint>> ReadAsync(int supplier, string code, DateOnly? asOf, CancellationToken token)
    {
        await catalog.RequireUserAsync();
        var path = configuration[ArchivePathSetting] ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ALB", "PriceHistory", "prices.sqlite3");
        var options = new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly };
        using var db = new SqliteConnection(options.ToString());
        await db.OpenAsync(token);
        using var query = db.CreateCommand();
        query.CommandText = """
            SELECT h.snapshot_id, h.snapshot_date, h.price_date, h.base_price, h.special_price
            FROM articles a JOIN history h USING(supplier_id,article_id)
            WHERE a.supplier_id=$supplier AND a.product_code=$code
            """;
        query.Parameters.AddWithValue("$supplier", supplier);
        query.Parameters.AddWithValue("$code", code);
        if (asOf.HasValue)
        {
            // Выбираем последнюю копию всего поставщика, даже если в ней нет этого товара.
            query.CommandText += "\n" + """
                AND (h.snapshot_date,h.snapshot_id) = (SELECT snapshot_date,snapshot_id FROM snapshots
                    WHERE supplier_id=$supplier AND snapshot_date<=$day ORDER BY snapshot_date DESC,snapshot_id DESC LIMIT 1)
                """;
            query.Parameters.AddWithValue("$day", asOf.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }
        query.CommandText += " ORDER BY h.snapshot_date DESC,h.snapshot_id DESC,h.source_row_id DESC";
        using var reader = await query.ExecuteReaderAsync(token);
        List<PricePoint> result = [];
        while (await reader.ReadAsync(token))
            result.Add(new(reader.GetInt32(0), DateOnly.Parse(reader.GetString(1), CultureInfo.InvariantCulture),
                reader.IsDBNull(2) ? null : DateOnly.Parse(reader.GetString(2), CultureInfo.InvariantCulture),
                reader.IsDBNull(3) ? null : reader.GetDouble(3), reader.IsDBNull(4) ? null : reader.GetDouble(4)));
        return result;
    }
}
