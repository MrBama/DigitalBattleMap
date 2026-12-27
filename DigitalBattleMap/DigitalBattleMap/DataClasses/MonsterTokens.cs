using DigitalBattleMap.Interfaces;
using DigitalBattleMap.Utilities;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace DigitalBattleMap.DataClasses;

public class MonsterTokens : IMonsterTokens
{
    private readonly List<Token> _tokens = [];

    public static MonsterTokenData GetRawData()
    {
        var json = "";
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DigitalBattleMap.Resources.MonsterTokens.json"))
        {
            using var reader = new StreamReader(stream);
            json = reader.ReadToEnd();
        }

        var data = JsonConvert.DeserializeObject<MonsterTokenData>(json);
        return data ?? new MonsterTokenData();
    }

    public void ReloadTokens()
    {
        _tokens.Clear();
        var rawData = GetRawData();
        var imageFiles = IO.Directory.GetFiles(Constants.MonsterTokensPath);
        foreach (var file in imageFiles)
        {
            var tokenName = Path.GetFileNameWithoutExtension(file);
            var monsterToken = rawData.Tokens.SingleOrDefault(t => t.Name == tokenName);
            if (monsterToken != null && IsLegacyVariantAvailable(monsterToken, imageFiles))
            {
                var token = new Token
                {
                    Name = tokenName,
                    Size = ConvertSize(monsterToken.Size),
                    Orientation = TokenOrientation.West,
                    ImagePath = file,
                    Statblock = new SourceStatblock(tokenName, monsterToken.StatblockUrl),
                    Hp = monsterToken.Hp != 0 ? monsterToken.Hp : null,
                    Source = monsterToken.Source
                };

                _tokens.Add(token);
            }
        }
    }

    public List<Token> GetTokens()
    {
        return _tokens;
    }

    private static TokenSize ConvertSize(string size)
    {
        switch (size)
        {
            case "T":
                return TokenSize.Tiny;
            case "S":
                return TokenSize.Small;
            case "M":
                return TokenSize.Medium;
            case "L":
                return TokenSize.Large;
            case "H":
                return TokenSize.Huge;
            case "G":
                return TokenSize.Gargantuan;
            default:
                return TokenSize.Medium;
        }
    }

    private bool IsLegacyVariantAvailable(MonsterToken monsterToken, string[] imageFiles)
    {
        if(string.IsNullOrWhiteSpace(monsterToken.LegacyName))
            return imageFiles.SingleOrDefault(f => Path.GetFileNameWithoutExtension(f) == monsterToken.LegacyName) != null;

        return true;
    }
}

public class MonsterToken
{
    public string Name { get; set; } = "";
    public string LegacyName { get; set; } = null;
    public string Size { get; set; } = "";
    public string Orientation { get; set; } = "";
    public string TokenUrl { get; set; } = "";
    public string StatblockUrl { get; set; } = "";
    public string Source { get; set; } = "";
    public int Hp { get; set; }
}

public class MonsterTokenData
{
    public List<MonsterToken> Tokens { get; set; } = [];
    public List<string> Sources { get; set; } = [];
}
