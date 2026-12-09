using ALB.CommonLibrary;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace ALB.AppModel.Services.Common;

/// <summary>Переиспользует загруженные диапазоны одного запроса к списку.</summary>
public sealed class DirectoryScrollBuffer<TItem>(
    Func<ListOptions, CancellationToken, int?, Task<ListData<TItem>>> load, ILogger logger) : IDisposable
{
    private const int RowsPerLoad = 192;
    private const int RowsBeforeViewport = 32;
    private const string RangeLoadLog = "{RowType} range {StartIndex}+{RowCount} loaded in {ElapsedMs:F1} ms.";

    private RangeLoad? _latest;
    private RangeLoad? _previous;
    private int? _knownTotal;
    private bool _disposed;

    public async Task<ListData<TItem>> ReadAsync(ListOptions options, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (_disposed) return new ListData<TItem>();
        var start = options.Pager.StartIndex;
        var count = options.Pager.RowsCount;
        if (_knownTotal is { } total && start >= total)
            return new ListData<TItem> { TotalItems = total };

        var range = _latest?.Includes(start, count) == true ? _latest
            : _previous?.Includes(start, count) == true ? _previous
            : LoadRange(start, count);

        // Запрос окна отменяется при прокрутке. Загрузка диапазона нужна следующему окну того же поиска.
        try
        {
            var result = await range.Result.WaitAsync(token);
            return new ListData<TItem>
            {
                Items = result.Items.Skip(start - range.Start).Take(count),
                TotalItems = result.TotalItems
            };
        }
        catch (OperationCanceledException) when (range.IsCancellationRequested)
        {
            // Смена поиска или вытеснение диапазона завершает его независимо от токена окна.
            return new ListData<TItem> { TotalItems = _knownTotal ?? 0 };
        }
    }

    private RangeLoad LoadRange(int start, int count)
    {
        var first = Math.Max(0, start - RowsBeforeViewport);
        var size = Math.Max(RowsPerLoad, start - first + count);

        // Два диапазона дают запас при смене направления и ограничивают число запросов при прыжках.
        _previous?.Dispose();
        _previous = _latest;
        _latest = new RangeLoad(first, size, token => LoadAsync(first, size, token));
        return _latest;
    }

    private async Task<ListData<TItem>> LoadAsync(int start, int count, CancellationToken token)
    {
        var options = new ListOptions(true) { Pager = new PagerOptions(true) { StartIndex = start, RowsCount = count } };
        var started = Stopwatch.GetTimestamp();
        var result = await load(options, token, _knownTotal);
        token.ThrowIfCancellationRequested();
        _knownTotal = result.TotalItems;
        logger.LogDebug(RangeLoadLog, typeof(TItem).Name, start, count, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        return result;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _latest?.Dispose();
        _previous?.Dispose();
    }

    private sealed class RangeLoad : IDisposable
    {
        private readonly CancellationTokenSource _cancellation = new();
        public int Start { get; }
        public int Count { get; }
        public Task<ListData<TItem>> Result { get; }
        public bool IsCancellationRequested => _cancellation.IsCancellationRequested;

        public RangeLoad(int start, int count, Func<CancellationToken, Task<ListData<TItem>>> load)
        {
            Start = start;
            Count = count;
            Result = load(_cancellation.Token);
        }

        public bool Includes(int start, int count) =>
            start >= Start && start - Start + count <= Count && !Result.IsCanceled && !Result.IsFaulted;

        public void Dispose()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
        }
    }
}
