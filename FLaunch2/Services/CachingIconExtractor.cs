using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;

namespace FLaunch2.Services;

/// <summary>
/// 取得したアイコンをファイルパスごとにメモリへ保持し、同じパスの再取得を省く
/// </summary>
/// <remarks>
/// 取得に失敗した結果(null)も保持するため、存在しないパスを何度も読みに行くことはない。
/// 保持したビットマップは複数の表示で共有されるので、呼び出し側で破棄してはならない。
/// </remarks>
public class CachingIconExtractor(IIconExtractor inner) : IIconExtractor
{
    private readonly ConcurrentDictionary<string, Lazy<Task<AvaloniaBitmap?>>> _cache = new(StringComparer.OrdinalIgnoreCase);

    public Task<AvaloniaBitmap?> ExtractIconAsync(string filePath)
    {
        return _cache.GetOrAdd(filePath, path => new Lazy<Task<AvaloniaBitmap?>>(() => inner.ExtractIconAsync(path))).Value;
    }

    /// <summary>
    /// 保持しているアイコンをすべて捨てる
    /// </summary>
    public void Clear()
    {
        _cache.Clear();
    }
}
