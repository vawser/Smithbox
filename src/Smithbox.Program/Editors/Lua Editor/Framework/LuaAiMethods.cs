using System.Text.Json;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// Curated notes on the engine methods AI scripts call (ai:GetDist, goal:AddSubGoal, ...), from
/// Assets/LUA/AI Methods.json: arguments, what comes back, and a description, filled in over time as they are traced.
/// They add details to the methods autocomplete collects from the scripts. A note offers its method by itself only
/// for the games it lists, as a method a game's scripts never call may not exist there.
/// </summary>
public sealed class LuaAiMethods
{
    /// <summary>
    /// One method. Receiver: "ai" or "goal" (the decompiler names them f1_arg0 / f1_arg1 unless Readable Names is
    /// on). Args: the argument list as written in the detail, "?" for one not yet known. Games: the games it is known
    /// in (null: any game whose scripts call it).
    /// </summary>
    public sealed record Entry(string Receiver, string Name, string Args = null, string Returns = null,
        string Description = null, List<string> Games = null);

    private sealed class FileData
    {
        public List<Entry> Methods { get; set; } = new();
    }

    private static readonly object CacheLock = new();
    private static LuaAiMethods Cached;

    private readonly Dictionary<string, Entry> ByName = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, Entry> Methods => ByName;

    /// <summary>The notes (read once, from any thread); empty when the file is missing or broken</summary>
    public static LuaAiMethods Load()
    {
        lock (CacheLock)
        {
            if (Cached != null)
                return Cached;

            var result = new LuaAiMethods();
            var path = Path.Join(AppContext.BaseDirectory, "Assets", "LUA", "AI Methods.json");
            if (File.Exists(path))
            {
                try
                {
                    var data = JsonSerializer.Deserialize<FileData>(File.ReadAllText(path),
                        new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                    foreach (var e in data?.Methods ?? new())
                    {
                        if (!string.IsNullOrEmpty(e.Name))
                            result.ByName.TryAdd(e.Name, e);
                    }
                }
                catch (Exception e)
                {
                    Smithbox.LogError(typeof(LuaAiMethods), LOC.Get("LUA_AI_Methods_Load_Failed", path), e);
                }
            }

            Cached = result;
            return result;
        }
    }

    /// <summary>Whether a note lists a game (by its ProjectType name)</summary>
    public static bool IsFor(Entry e, ProjectType game) =>
        e.Games != null && e.Games.Any(g => string.Equals(g, game.ToString(), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The detail line for a method: "ai:GetDist(target) → number", then the description
    /// </summary>
    public static string Detail(Entry e)
    {
        var head = $"{e.Receiver}:{e.Name}({e.Args ?? "…"})";
        if (!string.IsNullOrEmpty(e.Returns))
            head += $" \u2192 {e.Returns}";
        return string.IsNullOrEmpty(e.Description) ? head : $"{head}\n{e.Description}";
    }
}
