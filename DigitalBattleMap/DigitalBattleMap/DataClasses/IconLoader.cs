using DigitalBattleMap.Common;
using DigitalBattleMap.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Threading;
using System.Windows.Media.Imaging;

namespace DigitalBattleMap.DataClasses;

public static class IconLoader
{
    // Icons currently are 1024x1024px but are drawn much smaller
    private const int ConditionIconSize = 128;
    
    private const string IconResourcePath = "DigitalBattleMap.Resources.ConditionIcons";
    private const string DigitResourcePath = "DigitalBattleMap.Resources.Digits";

    private static readonly Lock Lock = new();
    private static readonly Dictionary<Condition, Bitmap> Conditions = [];
    private static readonly Dictionary<Condition, BitmapSource> ConditionImages = [];
    private static readonly Dictionary<char, Bitmap> Digits = [];

    public static Bitmap GetConditionIcon(Condition condition)
    {
        lock (Lock)
        {
            if (Conditions.TryGetValue(condition, out var cachedBitmap))
                return cachedBitmap;

            // Height is special
            var bitmap = condition == Condition.Height ? 
                new Bitmap(ConditionIconSize, ConditionIconSize) : 
                LoadConditionIcon(condition);
            ConditionImages[condition] = bitmap.ToBitmapImage();
            Conditions[condition] = bitmap;

            return bitmap;
        }
    }

    public static BitmapSource GetConditionImage(Condition condition)
    {
        lock (Lock)
        {
            GetConditionIcon(condition);
            return ConditionImages[condition];
        }
    }

    public static Bitmap GetDigitIcon(string heightString)
    {
        lock (Lock)
        {
            var bitmaps = new List<Bitmap>();
            foreach (var digit in heightString)
            {
                bitmaps.Add(LoadDigitIcon(digit));
            }
            return BitmapTools.ConcateDigitBitmaps(bitmaps);
        }
    }

    public static Bitmap GetDigitIcon(int digit)
    {
        var heightString = digit.ToString();
        return GetDigitIcon(heightString);
    }

    private static Bitmap LoadDigitIcon(char digit)
    {
        if (Digits.TryGetValue(digit, out var cachedBitmap))
            return cachedBitmap;

        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"{DigitResourcePath}.{digit}.png");
        using var original = new Bitmap(stream);
        var bitmap = new Bitmap(original);
        Digits[digit] = bitmap;

        return bitmap;
    }

    private static Bitmap LoadConditionIcon(Condition condition)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"{IconResourcePath}.{condition}.png");
        using var original = new Bitmap(stream);

        var scale = (float)ConditionIconSize / Math.Max(original.Width, original.Height);
        var width = original.Width * scale;
        var height = original.Height * scale;

        var icon = new Bitmap(ConditionIconSize, ConditionIconSize);
        using var graphics = Graphics.FromImage(icon);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(original, (ConditionIconSize - width) / 2, (ConditionIconSize - height) / 2, width, height);

        return icon;
    }
}
