using StudioCore.Interface.CodeEditor;
using System.Globalization;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// The Lua Editor's autocomplete suggestions (CodeEditorWidget.Completions), on top of the editor's own (the script's
/// words and Lua's keywords):
/// - after "x:": every method the scripts call (the script's binder and aicommon, collected in the background), with
///   the curated notes of Assets/LUA/AI Methods.json (LuaAiMethods) as details;
/// - else: the binder's global functions with their parameters, and aicommon's functions and constants (goal IDs,
///   enums, with their values) from the definition index.
/// </summary>
public sealed class LuaCompletionSource
{
    private readonly LuaEditorScreen Editor;

    // What a binder's scripts define and call, collected in the background; rebuilt when its scripts change
    private sealed class Harvest
    {
        public int Stamp = int.MinValue;
        public Task Task;
        public IReadOnlyDictionary<string, int> Methods;
        public IReadOnlyDictionary<string, (string Params, string Script)> Functions;
    }

    private readonly object HarvestLock = new();
    private readonly Dictionary<LuaContainer, Harvest> Harvests = new();

    public LuaCompletionSource(LuaEditorScreen editor)
    {
        Editor = editor;
    }

    /// <summary>The suggestions for the code editor of a script (most specific first)</summary>
    public IEnumerable<CodeCompletionItem> Suggest(LuaScript script, CodeCompletionContext ctx)
    {
        if (script == null || ctx.InStringOrComment)
            yield break;

        Editor.Definitions.EnsureIndex();
        var own = Collected(script.Container);
        var library = Editor.Bank?.Containers.FirstOrDefault(c => c.Kind == LuaBinderKind.Common);
        var common = library == null || library == script.Container ? null : Collected(library);

        if (ctx.Separator == ':')
        {
            foreach (var item in Methods(ctx, own, common))
                yield return item;
            yield break;
        }

        // Fields of tables ("Goal.", "math.") come from the document's own words
        if (ctx.IsMember)
            yield break;

        var prefix = ctx.Prefix;

        if (own?.Functions is { } functions)
        {
            foreach (var (name, (parameters, from)) in functions)
            {
                if (CodeCompletion.Score(name, prefix) >= 0)
                    yield return new CodeCompletionItem(name, CodeCompletionKind.Function,
                        LOC.Get("LUA_Completion_Function", name, parameters, from));
            }
        }

        if (Editor.Definitions.Functions is { } libraryFunctions)
        {
            var libraryName = library?.Name ?? "aicommon";
            foreach (var (name, fn) in libraryFunctions)
            {
                if (CodeCompletion.Score(name, prefix) >= 0)
                    yield return new CodeCompletionItem(name, CodeCompletionKind.Function,
                        LOC.Get("LUA_Completion_Function", name, ParameterList(fn), libraryName));
            }
        }

        if (Editor.Definitions.Constants is { } constants)
        {
            foreach (var (name, value) in constants)
            {
                if (CodeCompletion.Score(name, prefix) >= 0)
                    yield return new CodeCompletionItem(name, CodeCompletionKind.Constant,
                        LOC.Get("LUA_Completion_Constant", name, value.ToString(CultureInfo.InvariantCulture)));
            }
        }
    }

    private IEnumerable<CodeCompletionItem> Methods(CodeCompletionContext ctx, Harvest own, Harvest common)
    {
        var notes = LuaAiMethods.Load();
        var game = Editor.Project.Descriptor.ProjectType;
        var prefix = ctx.Prefix;

        // Calls in the binder and aicommon together
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var source in new[] { own?.Methods, common?.Methods })
        {
            if (source == null)
                continue;
            foreach (var (name, count) in source)
            {
                if (CodeCompletion.Score(name, prefix) < 0)
                    continue;
                counts.TryGetValue(name, out var n);
                counts[name] = n + count;
            }
        }

        foreach (var (name, count) in counts)
        {
            var uses = LOC.Get("LUA_Completion_Method_Uses", count);
            var detail = notes.Methods.TryGetValue(name, out var note) ? $"{LuaAiMethods.Detail(note)}\n{uses}" : uses;
            yield return new CodeCompletionItem(name, CodeCompletionKind.Method, detail);
        }

        // Noted methods the scripts here never call, for the games the note lists
        foreach (var (name, note) in notes.Methods)
        {
            if (!counts.ContainsKey(name) && LuaAiMethods.IsFor(note, game) && CodeCompletion.Score(name, prefix) >= 0)
                yield return new CodeCompletionItem(name, CodeCompletionKind.Method, LuaAiMethods.Detail(note));
        }
    }

    private static string ParameterList(LuaFunctionExpr fn)
    {
        var list = string.Join(", ", fn.Parameters);
        if (fn.IsVararg)
            list = list.Length == 0 ? "..." : list + ", ...";
        return list;
    }

    /// <summary>
    /// A binder's collected methods and functions (as of its last collection, which starts again when its scripts
    /// changed); null until the first one is done
    /// </summary>
    private Harvest Collected(LuaContainer container)
    {
        if (container == null)
            return null;

        // Changes when a script is added, removed or edited
        var stamp = container.Scripts.Count;
        foreach (var s in container.Scripts)
            stamp = unchecked(stamp * 31 + s.Revision);

        lock (HarvestLock)
        {
            if (!Harvests.TryGetValue(container, out var harvest))
                Harvests[container] = harvest = new Harvest();

            if (harvest.Stamp != stamp && harvest.Task is not { IsCompleted: false })
            {
                harvest.Stamp = stamp;
                harvest.Task = Task.Run(() => Collect(container, harvest));
            }
            return harvest;
        }
    }

    private static void Collect(LuaContainer container, Harvest harvest)
    {
        var methods = new Dictionary<string, int>(StringComparer.Ordinal);
        var functions = new Dictionary<string, (string, string)>(StringComparer.Ordinal);
        try
        {
            if (!container.EnsureLoaded())
                return;

            foreach (var script in container.Scripts.ToList())
            {
                var parse = script.Parse;
                if (parse == null)
                    continue;

                // x:Name( ... — tokens, so a script with a syntax error still counts
                var tokens = parse.Tokens;
                if (tokens != null)
                {
                    for (var i = 0; i + 3 < tokens.Count; i++)
                    {
                        if (tokens[i].Kind == LuaTokenKind.Name && tokens[i + 1].Is(":") &&
                            tokens[i + 2].Kind == LuaTokenKind.Name && tokens[i + 3].Is("("))
                        {
                            var name = tokens[i + 2].Text;
                            methods.TryGetValue(name, out var n);
                            methods[name] = n + 1;
                        }
                    }
                }

                if (parse.Tree == null)
                    continue;
                foreach (var s in parse.Tree.Stats)
                {
                    if (s is LuaFunctionStat { IsLocal: false } fs && !fs.Name.Contains('.') && !fs.Name.Contains(':'))
                        functions.TryAdd(fs.Name, (ParameterList(fs.Function), script.EntryName));
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(LuaCompletionSource), LOC.Get("LUA_Completion_Collect_Failed", container.Name), e);
        }

        harvest.Functions = functions;
        harvest.Methods = methods;
    }
}
