using FLaunch2.Models;
using System.Threading.Tasks;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;

namespace FLaunch2.Services;

/// <summary>
/// 項目のファイルパス(ストアアプリの場合はAppID)からアイコンを取得するサービスのインターフェース
/// </summary>
public interface IIconExtractor
{
    Task<AvaloniaBitmap?> ExtractIconAsync(string filePath, ItemType itemType);
}
