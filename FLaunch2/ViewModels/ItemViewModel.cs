using Avalonia;
using FLaunch2.Models;
using FLaunch2.Services;
using ReactiveUI;
using System;
using System.Threading.Tasks;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;

namespace FLaunch2.ViewModels;

public class ItemViewModel(Item item, IIconExtractor iconExtractor, AppSettings settings) : ViewModelBase
{
    private AvaloniaBitmap? _icon;
    private bool _iconLoading;

    public Item Item { get; } = item;
    public Thickness IconMargin => new(settings.ItemMargin, settings.ItemMargin, settings.IconMargin, settings.ItemMargin);
    public Thickness TextMargin => new(0, settings.ItemMargin, settings.ItemMargin, settings.ItemMargin);

    public string DisplayName => Item.DisplayName;

    public AvaloniaBitmap? Icon
    {
        get
        {
            if (_icon is null && !_iconLoading)
            {
                _iconLoading = true;
                _ = LoadIconAsync();
            }
            return _icon;
        }
        private set => this.RaiseAndSetIfChanged(ref _icon, value);
    }

    private async Task LoadIconAsync()
    {
        // ストアアプリのFilePathはAppIDなので展開しない(起動時と同じ)
        var path = Item.ItemType != ItemType.StoreApp && settings.ExpandEnvironmentVariables ? Environment.ExpandEnvironmentVariables(Item.FilePath) : Item.FilePath;
        Icon = await iconExtractor.ExtractIconAsync(path, Item.ItemType);
    }
}
