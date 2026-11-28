using StudioCore.Editors.LuaEditor;
using System.Text;
using System.Text.Json;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// Names for the IDs a decompiled action script passes to env( … ) and act( … ), the way the community's annotated
/// scripts write them: env(1116, 100) → env(GetSpEffectID, 100), with the names defined at the top of the script so it
/// still runs. The names come from Assets/HAVOK/Script Annotations/{game}.json: for ER the community's c0000.hks
/// (ividyon/EldenRingHKS), for the other games the ER names whose IDs the game uses the same way (BehaviorSurvey
/// envactmatch). An ID with no name becomes Unknown{id}. See Claude/Documentation/Behavior.md (Script annotations).
/// </summary>
public class HavokScriptAnnotations
{
    /// <summary>
    /// One ID: its name (null: none known), the community's note, and from the game's exe (when surveyed) what the
    /// handler reads after the ID (Takes), what env gives back (Returns), and Handled false when the game ignores it
    /// </summary>
    public record Entry(int Id, string Name, string Comment, string Takes = null, string Returns = null, bool? Handled = null, string Official = null);

    private class FileData
    {
        public string Source { get; set; }
        public List<Entry> Env { get; set; } = new();
        public List<Entry> Act { get; set; } = new();
    }

    private readonly Dictionary<int, Entry> Env = new();
    private readonly Dictionary<int, Entry> Act = new();

    /// <summary>Where the names came from (the file's Source)</summary>
    public string Source { get; private set; }

    /// <summary>The game, for "not handled in ER"</summary>
    public ProjectType Game { get; private set; }

    private static readonly object CacheLock = new();
    private static readonly Dictionary<ProjectType, HavokScriptAnnotations> Cache = new();

    /// <summary>The names for a game, or null when it has none (read once, from any thread)</summary>
    public static HavokScriptAnnotations For(ProjectType game)
    {
        lock (CacheLock)
        {
            if (Cache.TryGetValue(game, out var cached))
                return cached;

            HavokScriptAnnotations result = null;
            var path = Path.Join(AppContext.BaseDirectory, "Assets", "HAVOK", "Script Annotations", $"{game}.json");

            if (File.Exists(path))
            {
                try
                {
                    var data = JsonSerializer.Deserialize<FileData>(File.ReadAllText(path));
                    result = new HavokScriptAnnotations { Source = data.Source, Game = game };

                    foreach (var e in data.Env)
                        result.Env.TryAdd(e.Id, e);
                    foreach (var e in data.Act)
                        result.Act.TryAdd(e.Id, e);
                }
                catch (Exception e)
                {
                    Smithbox.LogError(typeof(HavokScriptAnnotations), LOC.Get("HAVOK_Script_Annotations_Failed", path), e);
                    result = null;
                }
            }

            Cache[game] = result;
            return result;
        }
    }

    /// <summary>
    /// The script with every env( N, …) / act( N, …) ID named, and the game's names (and the Unknown ones it uses)
    /// defined at the top. The text as it is when it has no such call.
    /// </summary>
    public string Apply(string text)
    {
        var tokens = LuaLexer.Tokenize(text, null);

        // Every name the script itself uses: an annotation never takes one (c0000.hks defines a function
        // SetTurnSpeed that calls act(2004, …), the ID the community calls SetTurnSpeed)
        var taken = new HashSet<string>(StringComparer.Ordinal);
        foreach (var t in tokens)
            if (t.Kind == LuaTokenKind.Name)
                taken.Add(t.Text);

        var edits = new List<(int Start, int Length, string Name)>();
        var usedEnv = new SortedDictionary<int, string>();
        var usedAct = new SortedDictionary<int, string>();

        for (var i = 0; i + 3 < tokens.Count; i++)
        {
            var t = tokens[i];

            if (t.Kind != LuaTokenKind.Name || t.Text is not ("env" or "act"))
                continue;

            // A method or field (x.env, x:act) isn't the global
            if (i > 0 && (tokens[i - 1].Is(".") || tokens[i - 1].Is(":")))
                continue;

            if (!tokens[i + 1].Is("(") || tokens[i + 2].Kind != LuaTokenKind.Number || !(tokens[i + 3].Is(",") || tokens[i + 3].Is(")")))
                continue;

            if (!int.TryParse(tokens[i + 2].Text, out var id))
                continue;

            var isEnv = t.Text == "env";
            var used = isEnv ? usedEnv : usedAct;

            if (!used.TryGetValue(id, out var name))
            {
                name = NameFor(isEnv ? Env : Act, id, isEnv, taken);
                used[id] = name;
            }

            edits.Add((tokens[i + 2].Start, tokens[i + 2].Length, name));
        }

        if (edits.Count == 0)
            return text;

        // Every known name is defined, used or not (as in the community scripts), for writing new calls
        foreach (var e in Env.Values)
            usedEnv.TryAdd(e.Id, NameFor(Env, e.Id, true, taken));
        foreach (var e in Act.Values)
            usedAct.TryAdd(e.Id, NameFor(Act, e.Id, false, taken));

        var body = new StringBuilder(text.Length + edits.Count * 16);
        var at = 0;

        foreach (var (start, length, name) in edits)
        {
            body.Append(text, at, start - at);
            body.Append(name);
            at = start + length;
        }

        body.Append(text, at, text.Length - at);

        return Header(usedEnv, usedAct) + body;
    }

    private static string NameFor(Dictionary<int, Entry> names, int id, bool isEnv, HashSet<string> taken)
    {
        var name = names.TryGetValue(id, out var e) && e.Name != null ? e.Name : $"Unknown{id}";

        // A name the script uses for something else: kept apart, so the script means what it did
        if (taken.Contains(name))
            name += isEnv ? "_Env" : "_Act";

        return name;
    }

    // The definitions of the names the script uses, in the community scripts' layout (grouped by hundreds)
    private string Header(SortedDictionary<int, string> env, SortedDictionary<int, string> act)
    {
        var sb = new StringBuilder();
        sb.Append("------------------------------------------\n");
        sb.Append("-- Annotated by Smithbox: env/act IDs named from ").Append(Source ?? "Smithbox").Append('\n');
        sb.Append("-- Unknown<id>: an ID with no known name\n");
        sb.Append("------------------------------------------\n\n");

        Section(sb, "Conditions", "env( <condition>, <args> )", env, Env, true);
        Section(sb, "Commands", "act( <command>, <args> )", act, Act, false);

        return sb.ToString();
    }

    // The definition's comment: the community's note, then what the game does with the ID:
    // "args: <id> | takes: int = -1 | returns: true/false", or "not handled in ER: always 0"
    private string Comment(Entry e, bool isEnv)
    {
        var parts = new List<string>();

        if (!string.IsNullOrEmpty(e?.Comment))
            parts.Add(e.Comment);

        // FromSoftware's own (Japanese) name for the ID, from the exe's name table
        if (!string.IsNullOrEmpty(e?.Official))
            parts.Add($"official: {e.Official}");

        if (e?.Handled == false)
            parts.Add(isEnv ? $"not handled in {Game}: always 0" : $"not handled in {Game}: does nothing");
        else
        {
            if (e?.Takes != null)
                parts.Add($"takes: {e.Takes}");
            if (isEnv && e?.Returns != null)
                parts.Add($"returns: {e.Returns}");
        }

        return string.Join(" | ", parts);
    }

    private void Section(StringBuilder sb, string title, string usage, SortedDictionary<int, string> used, Dictionary<int, Entry> names, bool isEnv)
    {
        if (used.Count == 0)
            return;

        sb.Append("------------------------\n");
        sb.Append("-- ").Append(title).Append('\n');
        sb.Append("-- ").Append(usage).Append('\n');
        sb.Append("------------------------\n");

        var group = int.MinValue;
        var defined = new HashSet<string>(StringComparer.Ordinal);

        foreach (var (id, name) in used)
        {
            // Unknown9999 is both an env and an act name in the community list: defined once per section is enough
            if (!defined.Add(name))
                continue;

            if (group != int.MinValue && id / 100 != group)
                sb.Append('\n');
            group = id / 100;

            sb.Append(name).Append(" = ").Append(id);

            names.TryGetValue(id, out var e);
            var comment = Comment(e, isEnv);

            if (comment.Length > 0)
                sb.Append(" -- ").Append(comment);

            sb.Append('\n');
        }

        sb.Append('\n');
    }
}
