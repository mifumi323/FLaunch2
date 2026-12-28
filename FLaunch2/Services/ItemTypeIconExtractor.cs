using FLaunch2.Models;
using System.Threading.Tasks;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;

namespace FLaunch2.Services;

/// <summary>
/// 項目の種類に応じた方法でアイコンを取得する
/// </summary>
public class ItemTypeIconExtractor : IIconExtractor
{
    private readonly AssociatedIconExtractor _nativeApp = new();
    private readonly ShellAppIconExtractor _storeApp = new();

    public Task<AvaloniaBitmap?> ExtractIconAsync(string filePath, ItemType itemType)
    {
        return itemType switch
        {
            ItemType.StoreApp => _storeApp.ExtractIconAsync(filePath),
            _ => _nativeApp.ExtractIconAsync(filePath),
        };
    }
}
