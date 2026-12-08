#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Skia;
using ShareX.AvaloniaUI.Imaging;
using SkiaSharp;
using System.Runtime.InteropServices;
using Xunit;

namespace ShareX.ImageEditor.Tests;

public sealed class BitmapConversionTests
{
    // A 24 bpp CF_DIB arrives from Avalonia as an opaque BGRA bitmap whose unused fourth byte is zero (#9395).
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OpaqueBitmapsStayOpaque(bool writeable)
    {
        using Bitmap source = CreateBitmap(AlphaFormat.Opaque, [200, 100, 50, 0], writeable);
        using SKBitmap result = BitmapConversionHelpers.ToSKBitmap(source);
        Assert.All(result.Pixels, color => Assert.Equal(new SKColor(50, 100, 200), color));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TransparentBitmapsStayTransparent(bool writeable)
    {
        using Bitmap source = CreateBitmap(AlphaFormat.Premul, [0, 0, 0, 0], writeable);
        using SKBitmap result = BitmapConversionHelpers.ToSKBitmap(source);
        Assert.All(result.Pixels, color => Assert.Equal(0, color.Alpha));
    }

    private static Bitmap CreateBitmap(AlphaFormat alphaFormat, byte[] bgra, bool writeable)
    {
        SkiaPlatform.Initialize();
        PixelSize size = new(3, 2);
        byte[] data = Enumerable.Range(0, size.Width * size.Height).SelectMany(_ => bgra).ToArray();
        int rowBytes = size.Width * 4;

        if (writeable)
        {
            WriteableBitmap bitmap = new(size, new Vector(96, 96), PixelFormats.Bgra8888, alphaFormat);
            using ILockedFramebuffer locked = bitmap.Lock();
            for (int y = 0; y < size.Height; y++) Marshal.Copy(data, y * rowBytes, locked.Address + y * locked.RowBytes, rowBytes);
            return bitmap;
        }

        GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
        try { return new Bitmap(PixelFormats.Bgra8888, alphaFormat, handle.AddrOfPinnedObject(), size, new Vector(96, 96), rowBytes); }
        finally { handle.Free(); }
    }
}
