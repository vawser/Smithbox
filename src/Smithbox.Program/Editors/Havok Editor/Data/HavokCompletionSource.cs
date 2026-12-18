using StudioCore.Interface.CodeEditor;
using System.Collections;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// The Havok script view's autocomplete suggestions (CodeEditorWidget.Completions), on top of the editor's own (the
/// script's words and Lua's keywords):
/// - inside the first string of hkbFireEvent("…") the behavior's event names, of hkbGetVariable("…") /
///   hkbSetVariable("…") its variable names;
/// - inside env( … ) / act( … ) first the condition / command names of Assets/HAVOK/Script Annotations, with what
///   they take and return; elsewhere both. Where the script's annotation header defines the name it is inserted,
///   otherwise the ID (so the script still runs);
/// - the paired scripts' functions and the engine's functions.
/// </summary>
public sealed partial class HavokCompletionSource
{
    // The globals the game gives behavior scripts (every one called in vanilla ER, NR, DS3, SDT and DB_NT scripts)
    private static readonly string[] EngineGlobals =
    {
        "env", "act", "hkbGetVariable", "hkbSetVariable", "hkbFireEvent", "hkbIsNodeActive", "hkbIsBoneValid",
        "hkbGetBoneLocalSpace", "hkbGetBoneModelSpace", "hkbGetOldBoneModelSpace", "hkbGetWorldFromModel",
        "hkbSetBoneLocalSpace", "hkbSetBoneModelSpace", "hkVector4", "hkQuaternion", "hkQsTransform",
    };

    [GeneratedRegex(@"^\s*([A-Za-z_]\w*)\s*=\s*-?\d+\s*(--.*)?$")]
    private static partial Regex HeaderDefinition();

    [GeneratedRegex(@"\b(hkbFireEvent|hkbGetVariable|hkbSetVariable)\s*\(\s*$")]
    private static partial Regex NameCall();

    [GeneratedRegex(@"(?<![\w.:])(env|act)\s*\(\s*$")]
    private static partial Regex EnvActCall();

    /// <summary>
    /// The suggestions for a context. <paramref name="scripts"/>: the scripts paired with the behavior (their
    /// functions); <paramref name="symbols"/>: the behavior's names (null when no behavior is shown).
    /// </summary>
    public static IEnumerable<CodeCompletionItem> Suggest(CodeCompletionContext ctx, ProjectType game,
        IEnumerable<HavokScript> scripts, HavokBehaviorSymbols symbols)
    {
        var line = ctx.Document.GetLine(ctx.Line);
        var prefix = ctx.Prefix;

        if (ctx.InStringOrComment)
        {
            // The string's first characters: after the opening quote, then the call before it
            var quote = ctx.PrefixStart - 1;
            if (quote < 0 || line[quote] is not ('"' or '\'') || symbols == null)
                yield break;
            var call = NameCall().Match(line[..quote]);
            if (!call.Success)
                yield break;

            var isEvent = call.Groups[1].Value == "hkbFireEvent";
            var names = isEvent ? symbols.EventNames : symbols.VariableNames;
            var key = isEvent ? "HAVOK_Completion_Event" : "HAVOK_Completion_Variable";
            foreach (var (name, index) in Names(names))
            {
                if (CodeCompletion.Score(name, prefix) >= 0)
                    yield return new CodeCompletionItem(name, CodeCompletionKind.Variable, LOC.Get(key, index));
            }
            yield break;
        }

        if (ctx.IsMember)
            yield break;

        // In env( or act( : that list first
        var before = line[..ctx.PrefixStart];
        var envAct = EnvActCall().Match(before);
        var inEnv = envAct.Success && envAct.Groups[1].Value == "env";
        var inAct = envAct.Success && envAct.Groups[1].Value == "act";

        var annotations = HavokScriptAnnotations.For(game);
        if (annotations != null)
        {
            var defined = HeaderNames(ctx.Document);
            if (!inAct)
            {
                foreach (var item in Annotated(annotations.EnvEntries, true, prefix, defined))
                    yield return item;
            }
            if (!inEnv)
            {
                foreach (var item in Annotated(annotations.ActEntries, false, prefix, defined))
                    yield return item;
            }
        }

        foreach (var script in scripts ?? Enumerable.Empty<HavokScript>())
        {
            if (script == null || !script.IsReady)
                continue;
            foreach (var (name, defLine) in script.Functions.ToList())
            {
                if (CodeCompletion.Score(name, prefix) >= 0)
                    yield return new CodeCompletionItem(name, CodeCompletionKind.Function,
                        LOC.Get("HAVOK_Completion_Function", script.Name, defLine + 1));
            }
        }

        foreach (var name in EngineGlobals)
        {
            if (CodeCompletion.Score(name, prefix) >= 0)
                yield return new CodeCompletionItem(name, CodeCompletionKind.Builtin);
        }
    }

    private static IEnumerable<CodeCompletionItem> Annotated(IEnumerable<HavokScriptAnnotations.Entry> entries,
        bool isEnv, string prefix, HashSet<string> defined)
    {
        foreach (var e in entries)
        {
            if (string.IsNullOrEmpty(e.Name) || CodeCompletion.Score(e.Name, prefix) < 0)
                continue;

            // Not defined by the script's header: the ID, which runs either way
            var insert = defined.Contains(e.Name) ? null : e.Id.ToString();
            yield return new CodeCompletionItem(e.Name, CodeCompletionKind.Constant, Detail(e, isEnv, insert != null), insert);
        }
    }

    private static string Detail(HavokScriptAnnotations.Entry e, bool isEnv, bool insertsId)
    {
        var lines = new List<string> { LOC.Get(isEnv ? "HAVOK_Completion_Env" : "HAVOK_Completion_Act", e.Id) };
        if (!string.IsNullOrEmpty(e.Takes))
            lines.Add(LOC.Get("HAVOK_Completion_Takes", e.Takes));
        if (!string.IsNullOrEmpty(e.Returns))
            lines.Add(LOC.Get("HAVOK_Completion_Returns", e.Returns));
        if (!string.IsNullOrEmpty(e.Comment))
            lines.Add(e.Comment);
        if (!string.IsNullOrEmpty(e.Official))
            lines.Add(LOC.Get("HAVOK_Completion_Official", e.Official));
        if (e.Handled == false)
            lines.Add(LOC.Get("HAVOK_Completion_Not_Handled"));
        if (insertsId)
            lines.Add(LOC.Get("HAVOK_Completion_Inserts_Id"));
        return string.Join("\n", lines);
    }

    /// <summary>
    /// The names the script's annotation header defines (Name = id lines at the top, among comments and blank lines)
    /// </summary>
    private static HashSet<string> HeaderNames(CodeDocument doc)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        for (var l = 0; l < doc.LineCount; l++)
        {
            var text = doc.GetLine(l);
            var trimmed = text.TrimStart();
            if (trimmed.Length == 0 || trimmed.StartsWith("--", StringComparison.Ordinal))
                continue;
            var m = HeaderDefinition().Match(text);
            if (!m.Success)
                break;
            names.Add(m.Groups[1].Value);
        }
        return names;
    }

    private static IEnumerable<(string Name, int Index)> Names(IList names)
    {
        if (names == null)
            yield break;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < names.Count; i++)
        {
            if (names[i] is string s && s.Length > 0 && seen.Add(s))
                yield return (s, i);
        }
    }
}
