using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// The hover tooltip of the Havok script view (CodeEditorWidget.HoverDoc): for an env/act name, an engine global (env
/// and act included, which say what the two calls are), or a function of the paired scripts. Names and IDs come from Assets/HAVOK/Script Annotations, the prose from
/// Assets/HAVOK/Script Docs (<see cref="ScriptDocs"/>). See Claude/Documentation/Script Docs.md.
/// </summary>
public static partial class HavokHoverDocs
{
    public const string DocFolder = "HAVOK/Script Docs";

    [GeneratedRegex(@"(?<![\w.:])(env|act)\s*\(\s*$")]
    private static partial Regex EnvActCall();

    private static readonly HashSet<string> Globals = new(StringComparer.Ordinal)
    {
        "env", "act", "hkbGetVariable", "hkbSetVariable", "hkbFireEvent", "hkbIsNodeActive", "hkbIsBoneValid",
        "hkbGetBoneLocalSpace", "hkbGetBoneModelSpace", "hkbGetOldBoneModelSpace", "hkbGetWorldFromModel",
        "hkbSetBoneLocalSpace", "hkbSetBoneModelSpace", "hkVector4", "hkQuaternion", "hkQsTransform",
        "hkbGetHandleEventName",
    };

    public static CodeHoverDoc For(CodeWordHit w, CodeDocument doc, ProjectType game, IEnumerable<HavokScript> scripts)
    {
        var line = doc.GetLine(w.Start.Line);

        // env("アニメ終了か", …): the official name as a string (DS3 scripts call many IDs so)
        if (w.Kind == CodeTokenKind.String)
            return OfficialString(w, line, game);

        var before = line[..w.Start.Column].TrimEnd();
        var isMember = before.EndsWith('.') || before.EndsWith(':');
        if (isMember)
            return null;

        var docs = ScriptDocs.Load(DocFolder, game);
        var name = w.Text;

        // An engine global (env/act included: they say what the two calls are)
        if (Globals.Contains(name))
        {
            var entry = docs.Entries.FirstOrDefault(e => e.Type == "Global" && e.Name == name);
            if (entry != null)
                return ScriptDocs.Compose(Signature(name, entry.Params, entry.Returns), entry);
        }

        // An env/act name: in env( … ) / act( … ) only that list, elsewhere (the header's Name = id) either
        var annotations = HavokScriptAnnotations.For(game);
        if (annotations != null)
        {
            var call = EnvActCall().Match(line[..w.Start.Column]);
            var inEnv = call.Success && call.Groups[1].Value == "env";
            var inAct = call.Success && call.Groups[1].Value == "act";

            // A clash with the script's own name gets _Env / _Act (HavokScriptAnnotations.Apply)
            var bare = name.EndsWith("_Env", StringComparison.Ordinal) || name.EndsWith("_Act", StringComparison.Ordinal)
                ? name[..^4] : null;

            var env = inAct ? null : Find(annotations.EnvEntries, name, bare);
            var act = inEnv ? null : Find(annotations.ActEntries, name, bare);
            if (env != null)
                return EnvAct(env, true, docs);
            if (act != null)
                return EnvAct(act, false, docs);
        }

        // A function of the paired scripts
        foreach (var script in scripts ?? Enumerable.Empty<HavokScript>())
        {
            if (script == null || !script.IsReady)
                continue;
            foreach (var (fn, defLine) in script.Functions.ToList())
            {
                if (fn == name && defLine < script.Lines.Length)
                    return ScriptFunction(script, defLine, docs, name);
            }
        }
        return null;
    }

    /// <summary>The first argument of env( … ) / act( … ) given as a string: the ID whose official name it is</summary>
    private static CodeHoverDoc OfficialString(CodeWordHit w, string line, ProjectType game)
    {
        var call = EnvActCall().Match(line[..w.Start.Column]);
        var annotations = HavokScriptAnnotations.For(game);
        if (!call.Success || annotations == null || w.Text.Length < 2)
            return null;
        var text = w.Text[1..^1];
        var isEnv = call.Groups[1].Value == "env";
        var entry = (isEnv ? annotations.EnvEntries : annotations.ActEntries)
            .FirstOrDefault(e => e.Official == text && !string.IsNullOrEmpty(e.Name));
        return entry == null ? null : EnvAct(entry, isEnv, ScriptDocs.Load(DocFolder, game));
    }

    private static HavokScriptAnnotations.Entry Find(IEnumerable<HavokScriptAnnotations.Entry> entries, string name, string bare)
        => entries.FirstOrDefault(e => e.Name == name) ?? (bare == null ? null : entries.FirstOrDefault(e => e.Name == bare));

    private static CodeHoverDoc EnvAct(HavokScriptAnnotations.Entry e, bool isEnv, ScriptDocFile docs)
    {
        var type = isEnv ? "Env" : "Act";
        var entry = docs.Entries.FirstOrDefault(d => d.Type == type && d.Id == e.Id)
            ?? docs.Entries.FirstOrDefault(d => d.Type == type && d.Id == null && d.Name == e.Name);

        var call = isEnv ? "env" : "act";
        var args = entry?.Params is { Count: > 0 } ps
            ? ", " + string.Join(", ", ps.Select(p => p.Optional ? $"[{p.Name}]" : p.Name))
            : string.IsNullOrEmpty(e.Takes) || e.Takes == "nothing" ? "" : ", …";
        var returns = entry?.Returns ?? (isEnv ? e.Returns : null);
        var signature = $"{call}({e.Name}{args})" + (string.IsNullOrEmpty(returns) ? "" : $" \u2192 {returns}");

        var notes = new List<string> { LOC.Get(isEnv ? "HAVOK_Completion_Env" : "HAVOK_Completion_Act", e.Id) };
        // The exe's reading of the arguments, when the prose doesn't give them one by one
        if (entry?.Params is not { Count: > 0 } && !string.IsNullOrEmpty(e.Takes))
            notes.Add(LOC.Get("HAVOK_Completion_Takes", e.Takes));
        if (!string.IsNullOrEmpty(e.Official))
            notes.Add(LOC.Get("HAVOK_Completion_Official", e.Official));
        if (e.Handled == false)
            notes.Add(LOC.Get("HAVOK_Completion_Not_Handled"));

        return ScriptDocs.Compose(signature, entry, baseDescription: e.Comment, baseReturns: isEnv ? e.Returns : null, notes: notes);
    }

    private static CodeHoverDoc ScriptFunction(HavokScript script, int defLine, ScriptDocFile docs, string name)
    {
        var entry = docs.Entries.FirstOrDefault(d => d.Type == "Function" && d.Name == name);

        // The comment lines right above the definition
        var comment = new List<string>();
        for (var l = defLine - 1; l >= 0; l--)
        {
            var t = script.Lines[l].Trim();
            if (!t.StartsWith("--", StringComparison.Ordinal))
                break;
            comment.Insert(0, t.TrimStart('-').Trim());
        }

        var notes = new List<string> { LOC.Get("HAVOK_Completion_Function", script.Name, defLine + 1) };
        return ScriptDocs.Compose(script.Lines[defLine].Trim(), entry,
            baseDescription: comment.Count > 0 ? string.Join("\n", comment) : null, notes: notes);
    }

    private static string Signature(string name, List<ScriptDocParam> ps, string returns)
    {
        var args = ps == null ? "" : string.Join(", ", ps.Select(p => p.Optional ? $"[{p.Name}]" : p.Name));
        return $"{name}({args})" + (string.IsNullOrEmpty(returns) ? "" : $" \u2192 {returns}");
    }
}
