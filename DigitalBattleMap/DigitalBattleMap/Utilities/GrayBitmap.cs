using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace DigitalBattleMap.Utilities;

public sealed class GrayBitmap
{
    private readonly byte[] _grayPixels;

    public int Width { get; }
    public int Height { get; }

    public byte LowerBounds { get; private set; }
    public byte UpperBounds { get; private set; }

    public GrayBitmap(Bitmap bitmap)
    {
        ArgumentNullException.ThrowIfNull(bitmap);

        Width = bitmap.Width;
        Height = bitmap.Height;

        Rectangle rect = new Rectangle(0, 0, Width, Height);

        BitmapData data = bitmap.LockBits(rect, ImageLockMode.ReadOnly, bitmap.PixelFormat);

        try
        {
            int stride = data.Stride;
            int bytesPerPixel = Image.GetPixelFormatSize(bitmap.PixelFormat) / 8;

            if (bytesPerPixel != 3 && bytesPerPixel != 4)
            {
                throw new NotSupportedException($"Pixel format {bitmap.PixelFormat} is not supported.");
            }

            // Copy entire bitmap into managed memory
            byte[] sourceBytes = new byte[stride * Height];
            Marshal.Copy(data.Scan0, sourceBytes, 0, sourceBytes.Length);

            _grayPixels = new byte[Width * Height];

            for (int y = 0; y < Height; y++)
            {
                int rowOffset = y * stride;
                int grayOffset = y * Width;

                for (int x = 0; x < Width; x++)
                {
                    int pixelOffset = rowOffset + (x * bytesPerPixel);

                    byte b = sourceBytes[pixelOffset + 0];
                    byte g = sourceBytes[pixelOffset + 1];
                    byte r = sourceBytes[pixelOffset + 2];

                    _grayPixels[grayOffset + x] = (byte)((299 * r + 587 * g + 114 * b) / 1000);
                }
            }
        }
        finally
        {
            bitmap.UnlockBits(data);
        }

        CalculateImageBounds();
    }

    public byte GetPixel(int x, int y)
    {
        if ((uint)x >= Width)
            throw new ArgumentOutOfRangeException(nameof(x));

        if ((uint)y >= Height)
            throw new ArgumentOutOfRangeException(nameof(y));

        return _grayPixels[y * Width + x];
    }

    public byte[] GetRow(int y)
    {
        if ((uint)y >= Height)
            throw new ArgumentOutOfRangeException(nameof(y));

        byte[] result = new byte[Width];

        Buffer.BlockCopy(
            _grayPixels,
            y * Width,
            result,
            0,
            Width);

        return result;
    }

    public ReadOnlySpan<byte> GetRowSpan(int y)
    {
        if ((uint)y >= Height)
            throw new ArgumentOutOfRangeException(nameof(y));

        return _grayPixels.AsSpan(y * Width, Width);
    }

    public byte[] GetColumn(int x)
    {
        if ((uint)x >= Width)
            throw new ArgumentOutOfRangeException(nameof(x));

        byte[] result = new byte[Height];

        for (int y = 0; y < Height; y++)
        {
            result[y] = _grayPixels[y * Width + x];
        }

        return result;
    }

    public ReadOnlySpan<byte> Pixels => _grayPixels.AsSpan();

    private void CalculateImageBounds()
    {
        const double lowerPercentile = 0.02;
        const double upperPercentile = 0.98;

        if (_grayPixels.Length == 0)
        {
            LowerBounds = 0;
            UpperBounds = 0;
        }

        Span<int> histogram = stackalloc int[256];

        for (int i = 0; i < _grayPixels.Length; i++)
        {
            histogram[_grayPixels[i]]++;
        }

        int lowerTarget = (int)Math.Ceiling(_grayPixels.Length * lowerPercentile);
        int upperTarget = (int)Math.Ceiling(_grayPixels.Length * upperPercentile);

        int cumulative = 0;
        byte lower = 0;
        byte upper = 255;

        for (int value = 0; value < 256; value++)
        {
            cumulative += histogram[value];

            if (cumulative >= lowerTarget)
            {
                lower = (byte)value;
                break;
            }
        }

        cumulative = 0;

        for (int value = 0; value < 256; value++)
        {
            cumulative += histogram[value];

            if (cumulative >= upperTarget)
            {
                upper = (byte)value;
                break;
            }
        }

        LowerBounds = lower;
        UpperBounds = upper;
    }
}