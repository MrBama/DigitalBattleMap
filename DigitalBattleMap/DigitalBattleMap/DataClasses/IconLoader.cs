using DigitalBattleMap.Common;
using DigitalBattleMap.Utilities;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;

namespace DigitalBattleMap.DataClasses;

public static class IconLoader
{
    private const string _iconResourcePath = "DigitalBattleMap.Resources.ConditionIcons";
    private const string _digitResourcePath = "DigitalBattleMap.Resources.Digits";

    private static Dictionary<Condition, Bitmap> _conditions = [];
    private static Dictionary<char, Bitmap> _digits = [];

    public static Bitmap GetConditionIcon(Condition condition)
    {
        if (_conditions.TryGetValue(condition, out Bitmap cachedBitmap))
            return cachedBitmap;

        // Height is special
        Bitmap bitmap = condition == Condition.Height ? 
            new Bitmap(100, 100) : 
            IO.File.LoadBitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream($"{_iconResourcePath}.{condition.ToString()}.png")); 
        _conditions[condition] = bitmap;

        return bitmap;
    }

    public static Bitmap GetDigitIcon(char digit)
    {
        if (_digits.TryGetValue(digit, out Bitmap cachedBitmap))
            return cachedBitmap;
        
        Bitmap bitmap = IO.File.LoadBitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream($"{_digitResourcePath}.{digit}.png"));
        _digits[digit] = bitmap;
        
        return bitmap;
    }

    public static Bitmap GetDigitIcon(string heightString)
    {
        var bitmaps = new List<Bitmap>();
        char[] digits = heightString.ToCharArray();
        for (int i = 0; i < heightString.Length; i++)
        {
            bitmaps.Add(GetDigitIcon(digits[i]));
        }
        return BitmapTools.ConcateDigitBitmaps(bitmaps);
    }

    public static Bitmap GetDigitIcon(int digit)
    {
        var heightString = digit.ToString();
        return GetDigitIcon(heightString);
    }
}
