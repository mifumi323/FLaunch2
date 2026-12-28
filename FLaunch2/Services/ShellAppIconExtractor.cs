using Avalonia;
using Avalonia.Platform;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;

namespace FLaunch2.Services;

/// <summary>
/// シェルのAppsFolderに問い合わせて、AppIDからストアアプリのアイコンを取得する
/// </summary>
public class ShellAppIconExtractor
{
    private const int IconSize = 32;
    // SIIGBF_ICONONLYを付けると、高DPI環境で一部のアプリ(Copilotなど)が白紙のアイコンになる
    private const int SIIGBF_RESIZETOFIT = 0x0;
    private const uint DIB_RGB_COLORS = 0;

    public async Task<AvaloniaBitmap?> ExtractIconAsync(string appId)
    {
        return await Task.Run(() => ExtractIcon(appId));
    }

    private static AvaloniaBitmap? ExtractIcon(string appId)
    {
        if (string.IsNullOrWhiteSpace(appId))
            return null;

        IShellItemImageFactory? factory = null;
        nint hBitmap = 0;
        try
        {
            SHCreateItemFromParsingName($"shell:AppsFolder\\{appId}", 0, typeof(IShellItemImageFactory).GUID, out factory);
            factory.GetImage(new SIZE { Width = IconSize, Height = IconSize }, SIIGBF_RESIZETOFIT, out hBitmap);
            return ConvertToAvaloniaBitmap(hBitmap);
        }
        catch
        {
            return null;
        }
        finally
        {
            if (hBitmap != 0) DeleteObject(hBitmap);
            if (factory != null) Marshal.ReleaseComObject(factory);
        }
    }

    // Image.FromHbitmapでは透過が失われるため、ピクセルを直接読み出す
    private static unsafe AvaloniaBitmap? ConvertToAvaloniaBitmap(nint hBitmap)
    {
        var dc = GetDC(0);
        try
        {
            // まずサイズだけを取得する
            var info = new BITMAPINFO { Size = BITMAPINFO.HeaderSize };
            if (GetDIBits(dc, hBitmap, 0, 0, null, ref info, DIB_RGB_COLORS) == 0)
                return null;

            var width = info.Width;
            var height = Math.Abs(info.Height);
            info = new BITMAPINFO
            {
                Size = BITMAPINFO.HeaderSize,
                Width = width,
                Height = -height, // 負の値で上の行から順に並ぶ
                Planes = 1,
                BitCount = 32,
            };
            var stride = width * 4;
            var pixels = new byte[stride * height];
            fixed (byte* p = pixels)
            {
                if (GetDIBits(dc, hBitmap, 0, (uint)height, p, ref info, DIB_RGB_COLORS) == 0)
                    return null;

                // シェルが返すアイコンのアルファは乗算済みではない
                return new AvaloniaBitmap(PixelFormat.Bgra8888, AlphaFormat.Unpremul, (nint)p, new PixelSize(width, height), new Vector(96, 96), stride);
            }
        }
        finally
        {
            ReleaseDC(0, dc);
        }
    }

    [ComImport]
    [Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellItemImageFactory
    {
        void GetImage(SIZE size, int flags, out nint hBitmap);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SIZE
    {
        public int Width;
        public int Height;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFO
    {
        public const int HeaderSize = 40;

        public int Size;
        public int Width;
        public int Height;
        public short Planes;
        public short BitCount;
        public int Compression;
        public int SizeImage;
        public int XPelsPerMeter;
        public int YPelsPerMeter;
        public int ClrUsed;
        public int ClrImportant;
        // カラーテーブルまたはBI_BITFIELDSのマスクが書き込まれる領域
        public unsafe fixed uint Colors[256];
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    private static extern void SHCreateItemFromParsingName(
        string path,
        nint bindContext,
        [MarshalAs(UnmanagedType.LPStruct)] Guid riid,
        out IShellItemImageFactory factory);

    [DllImport("gdi32.dll")]
    private static extern unsafe int GetDIBits(nint hdc, nint hBitmap, uint start, uint lines, byte* bits, ref BITMAPINFO info, uint usage);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(nint hObject);

    [DllImport("user32.dll")]
    private static extern nint GetDC(nint hWnd);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(nint hWnd, nint hdc);
}
