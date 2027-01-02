using StudioCore.Interface;
using StudioCore.Interface.CodeEditor;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudioCore.Editors.Common;

/// <summary>
/// Written descriptions of script elements, shown by the code editor's hover tooltip: what each engine function, ESD
/// command or condition does, and the values its parameters take. One file per system and game, beside the generated
/// data it describes and never mixed into it, so regenerating that data keeps the prose:
/// <list type="bullet">
/// <item>ESD: <c>Assets/ESD/Docs/&lt;GAME&gt;.json</c> (Kind Talk/Chr/Event/AI; Type Command keyed by Bank+Id, Function by Id)</item>
/// <item>HKS: <c>Assets/HAVOK/Script Docs/&lt;GAME&gt;.json</c> (Type Env/Act keyed by Id, Global keyed by Name)</item>
/// <item>Lua AI: <c>Assets/LUA/Docs/&lt;GAME&gt;.json</c> (Type Method keyed by Receiver+Name, Function keyed by Name)</item>
/// </list>
/// See Claude/Documentation/Script Docs.md.
/// </summary>
public sealed class ScriptDocFile
{
    public string Game { get; set; }

    /// <summary>Where the descriptions come from (documentation, traces, scripts), for credit and checking</summary>
    public string Source { get; set; }

    public List<ScriptDocEntry> Entries { get; set; } = new();
}

/// <summary>One described element. Which key fields matter depends on the file (see <see cref="ScriptDocFile"/>).</summary>
public sealed class ScriptDocEntry
{
    /// <summary>ESD: Command or Function. HKS: Env, Act or Global. Lua: Method or Function.</summary>
    public string Type { get; set; }

    /// <summary>ESD only: Talk, Chr, Event or AI.</summary>
    public string Kind { get; set; }

    /// <summary>Lua methods only: ai or goal.</summary>
    public string Receiver { get; set; }

    public int? Bank { get; set; }
    public int? Id { get; set; }

    /// <summary>The name, as the view shows it (for reading the file; lookups use the key fields where there are some).</summary>
    public string Name { get; set; }

    public string Description { get; set; }

    public List<ScriptDocParam> Params { get; set; }

    public string Returns { get; set; }

    /// <summary>False when the description is a best reading not yet confirmed (the tooltip says so).</summary>
    public bool Verified { get; set; } = true;

    [JsonExtensionData]
    public Dictionary<string, JsonElement> Extra { get; set; }
}

public sealed class ScriptDocParam
{
    public string Name { get; set; }

    /// <summary>The form the value takes: a type, range, unit or enum name</summary>
    public string Format { get; set; }

    public string Description { get; set; }

    public bool Optional { get; set; }
}

/// <summary>
/// Loads <see cref="ScriptDocFile"/>s (once each, from any thread) and turns entries into <see cref="CodeHoverDoc"/>s.
/// </summary>
public static class ScriptDocs
{
    private static readonly ConcurrentDictionary<string, ScriptDocFile> Cache = new(StringComparer.OrdinalIgnoreCase);

    private static readonly JsonSerializerOptions Options = new()
    {
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        PropertyNameCaseInsensitive = true,
    };

    static ScriptDocs()
    {
        // Project or language switches change which doc file is resolved
        LocalizedAssets.Changed += ClearCache;
    }

    /// <summary>Drops every cached doc file (project switch, language switch).</summary>
    public static void ClearCache() => Cache.Clear();

    /// <summary>
    /// The doc file for &lt;folder&gt;/&lt;game&gt;.json (folder such as "ESD/Docs"), resolved against the selected
    /// project and UI language: project current language → base current language → project flat → base English.
    /// Whole-file fallback: the first existing file is used. An empty doc when none exists or it is broken.
    /// </summary>
    public static ScriptDocFile Load(string folder, ProjectType game)
        => Load(folder, game, LocalizedAssets.Create());

    /// <summary>Testable overload resolving against an explicit resolver.</summary>
    public static ScriptDocFile Load(string folder, ProjectType game, LocalizedAssetResolver resolver)
    {
        var relative = $"{folder.Trim('/')}/{game}.json";
        var candidates = resolver.GetSubfolderLanguageCandidates(relative);
        var path = resolver.ResolveFirstExisting(candidates);
        var key = path ?? $"missing|{resolver.ProjectPath}|{resolver.LanguageFolder}|{relative}";

        return Cache.GetOrAdd(key, _ => LoadFile(path, game));
    }

    private static ScriptDocFile LoadFile(string path, ProjectType game)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
            return new ScriptDocFile { Game = game.ToString() };

        try
        {
            return JsonSerializer.Deserialize<ScriptDocFile>(File.ReadAllText(path), Options)
                ?? new ScriptDocFile { Game = game.ToString() };
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(ScriptDocs), LOC.Get("SCRIPT_Docs_Load_Failed", path), e);
            return new ScriptDocFile { Game = game.ToString() };
        }
    }

    /// <summary>
    /// A tooltip doc from a signature and the generated data's parameters, with an entry's prose laid over them: the
    /// entry's description, its parameter descriptions and formats (matched by position), and its return text win.
    /// </summary>
    /// <param name="signature">The first line</param>
    /// <param name="entry">The written entry, or null for the generated data alone</param>
    /// <param name="baseParams">The parameters the generated data knows (names, formats), or null</param>
    /// <param name="baseDescription">A description from the generated data, used when the entry has none</param>
    /// <param name="baseReturns">What the generated data says it returns</param>
    /// <param name="notes">Faint lines at the bottom</param>
    public static CodeHoverDoc Compose(string signature, ScriptDocEntry entry, IReadOnlyList<CodeHoverParam> baseParams = null,
        string baseDescription = null, string baseReturns = null, IReadOnlyList<string> notes = null)
    {
        var parms = new List<CodeHoverParam>();
        var written = entry?.Params ?? new List<ScriptDocParam>();
        var count = Math.Max(baseParams?.Count ?? 0, written.Count);
        for (var i = 0; i < count; i++)
        {
            var b = baseParams != null && i < baseParams.Count ? baseParams[i] : null;
            var w = i < written.Count ? written[i] : null;
            parms.Add(new CodeHoverParam(
                Pick(w?.Name, b?.Name) ?? $"arg{i}",
                Pick(w?.Format, b?.Format),
                Pick(w?.Description, b?.Description),
                (w?.Optional ?? false) || (b?.Optional ?? false)));
        }

        return new CodeHoverDoc
        {
            Signature = signature,
            Description = Pick(entry?.Description, baseDescription),
            Params = parms,
            Returns = Pick(entry?.Returns, baseReturns),
            Notes = notes ?? Array.Empty<string>(),
            Unverified = entry != null && !entry.Verified,
        };
    }

    private static string Pick(string a, string b) => !string.IsNullOrWhiteSpace(a) ? a : (!string.IsNullOrWhiteSpace(b) ? b : null);
}
