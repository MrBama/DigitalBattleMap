using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace DigitalBattleMap.DataClasses;

public static class Books
{
    private static readonly Lazy<Dictionary<string, string>> _names = new(LoadNames);
    public static string GetName(string source)
    {
        return _names.Value.GetValueOrDefault(source, source);
    }

    private static Dictionary<string, string> LoadNames()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DigitalBattleMap.Resources.Books.json");
        using StreamReader reader = new(stream);
        var data = JsonConvert.DeserializeObject<BookData>(reader.ReadToEnd()) ?? new BookData();
        
        return data.Books.ToDictionary(b => b.Source, b => b.Name);
    }
}

public class Book
{
    public string Source { get; set; } = "";
    public string Name { get; set; } = "";
}

public class BookData
{
    public List<Book> Books { get; set; } = new();
}
