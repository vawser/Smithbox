#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Community names and descriptions for MQB parameters (of events, resources and timelines), from
/// Assets/CUTSCENE/MQB Meta.json. Parameters are described by name, not by resource type: the names are the same in
/// every game, while a resource type number can mean something else in another (187 is a light GPARAM in DS3 and SDT,
/// a fake light in ER and NR). Families of numbered or paired names (primDispMask_00..31, beginToneMapBank) are
/// described once by a pattern, whose {1}, {2} ... are its capture groups.
/// </summary>
public class CutsceneMeta
{
    public List<CutsceneMetaField> Fields { get; set; } = new();
    public List<CutsceneMetaPattern> Patterns { get; set; } = new();

    // Lookups built on load: by name (ignoring case), and the patterns compiled
    private Dictionary<string, CutsceneMetaField> ByName = new(StringComparer.OrdinalIgnoreCase);
    private List<(Regex Regex, CutsceneMetaPattern Pattern)> Compiled = new();

    // Pattern results, by parameter name, so a pattern is matched once per name
    private readonly Dictionary<string, (string Name, string Description)?> PatternCache = new(StringComparer.OrdinalIgnoreCase);

    public static string FilePath => Path.Join(AppContext.BaseDirectory, "Assets", "CUTSCENE", "MQB Meta.json");

    /// <summary>The meta from the assets, or an empty one (logged) when it can't be read</summary>
    public static CutsceneMeta Load()
    {
        var meta = new CutsceneMeta();
        try
        {
            if (File.Exists(FilePath))
                meta = JsonSerializer.Deserialize<CutsceneMeta>(File.ReadAllText(FilePath),
                    new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = false }) ?? new CutsceneMeta();
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(CutsceneMeta), LOC.Get("CUTSCENE_Meta_Load_FAIL", FilePath), e);
            meta = new CutsceneMeta();
        }

        meta.Index();
        return meta;
    }

    private void Index()
    {
        ByName = new Dictionary<string, CutsceneMetaField>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Fields.Where(f => !string.IsNullOrEmpty(f.Field)))
            ByName.TryAdd(f.Field, f);

        Compiled = new List<(Regex, CutsceneMetaPattern)>();
        foreach (var p in Patterns.Where(p => !string.IsNullOrEmpty(p.Pattern)))
        {
            try
            {
                Compiled.Add((new Regex(p.Pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant), p));
            }
            catch (ArgumentException e)
            {
                Smithbox.LogError(this, LOC.Get("CUTSCENE_Meta_Pattern_FAIL", p.Pattern), e);
            }
        }

        PatternCache.Clear();
    }

    /// <summary>The community name of a parameter, or null when the meta has none</summary>
    public string? NameOf(string field) => Find(field)?.Name is { Length: > 0 } name ? name : null;

    /// <summary>The description of a parameter, or "" when the meta has none</summary>
    public string DescriptionOf(string field) => Find(field)?.Description ?? "";

    private (string Name, string Description)? Find(string field)
    {
        if (string.IsNullOrEmpty(field))
            return null;

        if (ByName.TryGetValue(field, out var f))
            return (f.Name, f.Description);

        if (PatternCache.TryGetValue(field, out var cached))
            return cached;

        (string, string)? found = null;
        foreach (var (regex, pattern) in Compiled)
        {
            var m = regex.Match(field);
            if (!m.Success)
                continue;

            found = (Fill(pattern.Name, m), Fill(pattern.Description, m));
            break;
        }

        PatternCache[field] = found;
        return found;
    }

    // {1}, {2} ... replaced by the match's groups, with a group of CamelCase words spaced out (LightSetAll → Light Set All)
    private static string Fill(string text, Match m)
    {
        if (string.IsNullOrEmpty(text))
            return "";

        return Regex.Replace(text, @"\{(\d+)\}", g =>
        {
            var index = int.Parse(g.Groups[1].Value);
            if (index >= m.Groups.Count)
                return g.Value;

            return Regex.Replace(m.Groups[index].Value, "(?<=[a-z])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", " ");
        });
    }
}

public class CutsceneMetaField
{
    /// <summary>The parameter's name in the MQB</summary>
    public string Field { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}

public class CutsceneMetaPattern
{
    /// <summary>A regular expression matched against the whole parameter name (anchor it with ^ and $)</summary>
    public string Pattern { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}
