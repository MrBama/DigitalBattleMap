using DigitalBattleMap.Utilities;
using Markdig;
using Newtonsoft.Json;
using System;
using System.IO;
using DigitalBattleMap.DataClasses.FiveETools;

namespace DigitalBattleMap.DataClasses;

public abstract class Statblock : PropertyHandler, ICloneable
{
    protected Statblock(string name)
    {
        Name = name;
    }

    public string Name { get; set; }
    public Type Type { get => GetType(); }

    [JsonIgnore]
    public WebViewPage WebViewPage { get => GetWebViewPage(); }

    public abstract void Persist(string name);
    public abstract object Clone();

    protected abstract WebViewPage GetWebViewPage();
}

public class SourceStatblock : Statblock
{
    private WebViewPage _webViewPage;

    public SourceStatblock(string sourceName, string statblockUrl) : base(sourceName)
    {
        SourceName = sourceName;
        StatblockUrl = statblockUrl;
    }

    public string SourceName { get; set; }
    public string StatblockUrl { get; set; }

    public override void Persist(string name)
    {
        Name = name;
    }

    public override object Clone()
    {
        return new SourceStatblock(SourceName, StatblockUrl)
        {
            Name = Name
        };
    }

    protected override WebViewPage GetWebViewPage()
    {
        if (_webViewPage == null)
        {
            var uri = new Uri(StatblockUrl);
            _webViewPage = new WebViewPage(uri);
        }

        return _webViewPage;
    }
}

public class MarkdownStatblock : Statblock
{
    private string _markdown;

    [JsonConstructor]
    public MarkdownStatblock(string name, string markdownPath) : base(name)
    {
        MarkdownPath = markdownPath;
    }

    public MarkdownStatblock(string markdown) : base("")
    {
        _markdown = markdown;
    }

    public string MarkdownPath { get; set; }

    public string GetMarkdown()
    {
        _markdown ??= IO.File.ReadAllText(MarkdownPath);
        return _markdown;
    }

    public override void Persist(string name)
    {
        var markdown = GetMarkdown();
        Name = name;
        MarkdownPath = Path.Combine(Constants.CustomTokensPath, $"{name}.md");
        IO.File.WriteAllText(MarkdownPath, markdown);
    }

    public override object Clone()
    {
        return new MarkdownStatblock(Name, MarkdownPath);
    }

    protected override WebViewPage GetWebViewPage()
    {
        var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();
        var html = Markdown.ToHtml(GetMarkdown(), pipeline);
        return new WebViewPage(html);
    }
}

public class FiveEToolsStatblock : Statblock
{
    private Bestiary? _bestiary;

    public FiveEToolsStatblock() : base("")
    {
        _bestiary = new Bestiary();
    }

    [JsonConstructor]
    public FiveEToolsStatblock(string name, string jsonPath) : base(name)
    {
        JsonPath = jsonPath;
    }

    public string JsonPath { get; set; } = "";

    public Bestiary GetBestiary()
    {
        _bestiary ??= BestiarySerializer.Load(JsonPath);
        return _bestiary;
    }

    public override void Persist(string name)
    {
        Bestiary bestiary = GetBestiary();
        bestiary.Name = name;
        Name = name;
        JsonPath = Path.Combine(Constants.CustomTokensPath, $"{name}.json");
        BestiarySerializer.Save(bestiary, JsonPath);
    }

    public override object Clone()
    {
        return new FiveEToolsStatblock(Name, JsonPath);
    }

    protected override WebViewPage GetWebViewPage()
    {
        return new WebViewPage("<p>5e tools statblocks cannot be shown yet.</p>");
    }
}
