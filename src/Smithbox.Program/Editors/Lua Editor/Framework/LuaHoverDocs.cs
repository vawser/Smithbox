using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using System.Globalization;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// The hover tooltip of the Lua script view (CodeEditorWidget.HoverDoc):
/// <list type="bullet">
/// <item>after ':' an engine method (ai:GetDist, goal:AddSubGoal): Type Method in Assets/LUA/Docs/&lt;GAME&gt;.json, else the
/// note in Assets/LUA/AI Methods.json;</item>
/// <item>a sub-goal or logic constant (GOAL_COMMON_ApproachTarget): Type Goal, whose Params are the values AddSubGoal
/// passes after the goal ID and life time; plus its value;</item>
/// <item>a function of the shared library (aicommon): its parameters as written, with Type Function's prose;</item>
/// <item>any other library constant: its value.</item>
/// </list>
/// See Claude/Documentation/Script Docs.md.
/// </summary>
public static class LuaHoverDocs
{
    public const string DocFolder = "LUA/Docs";

    public static CodeHoverDoc For(CodeWordHit w, CodeDocument doc, ProjectType game, LuaDefinitionIndex definitions)
    {
        if (!w.IsWord)
            return null;
        var line = doc.GetLine(w.Start.Line);
        var before = line[..w.Start.Column].TrimEnd();
        var docs = ScriptDocs.Load(DocFolder, game);
        var name = w.Text;

        // receiver:Method
        if (before.EndsWith(':'))
            return Method(name, Receiver(before), docs);
        // table.field: not ours
        if (before.EndsWith('.'))
            return null;

        // A sub-goal / logic constant
        var goal = docs.Entries.FirstOrDefault(e => e.Type == "Goal" && e.Name == name);
        double? value = definitions?.Constants is { } cs && cs.TryGetValue(name, out var v) ? v : null;
        if (goal != null)
        {
            var args = goal.Params is { Count: > 0 } ps ? string.Join(", ", ps.Select(p => p.Optional ? $"[{p.Name}]" : p.Name)) : "";
            var signature = $"goal:AddSubGoal({name}, lifeTime{(args.Length > 0 ? ", " + args : "")})";
            var notes = value is { } gv ? new[] { LOC.Get("LUA_Completion_Constant", name, gv.ToString(CultureInfo.InvariantCulture)) } : null;
            return ScriptDocs.Compose(signature, goal, notes: notes);
        }

        // A library function
        if (definitions?.Functions is { } fns && fns.TryGetValue(name, out var fn))
        {
            var entry = docs.Entries.FirstOrDefault(e => e.Type == "Function" && e.Name == name);
            var baseParams = fn.Parameters.Select(p => new CodeHoverParam(p, null, null)).ToList();
            var list = string.Join(", ", fn.Parameters);
            if (fn.IsVararg)
                list = list.Length == 0 ? "..." : list + ", ...";
            var signature = $"function {name}({list})" + (string.IsNullOrEmpty(entry?.Returns) ? "" : $" \u2192 {entry.Returns}");
            return ScriptDocs.Compose(signature, entry, baseParams);
        }

        // Any other constant: its value (and a description, if written)
        if (value is { } cv)
        {
            var entry = docs.Entries.FirstOrDefault(e => e.Type == "Constant" && e.Name == name);
            return ScriptDocs.Compose(LOC.Get("LUA_Completion_Constant", name, cv.ToString(CultureInfo.InvariantCulture)), entry);
        }
        return null;
    }

    /// <summary>"ai" or "goal" when the receiver is written so (Readable Names), else null</summary>
    private static string Receiver(string before)
    {
        var end = before.Length - 1;
        var start = end;
        while (start > 0 && (char.IsLetterOrDigit(before[start - 1]) || before[start - 1] == '_'))
            start--;
        var recv = before[start..end];
        return recv is "ai" or "goal" ? recv : null;
    }

    private static CodeHoverDoc Method(string name, string receiver, ScriptDocFile docs)
    {
        // The receiver as written when it is readable, else whichever has the name (names don't repeat across the two)
        var entry = docs.Entries.FirstOrDefault(e => e.Type == "Method" && e.Name == name && (receiver == null || e.Receiver == receiver))
            ?? docs.Entries.FirstOrDefault(e => e.Type == "Method" && e.Name == name);
        LuaAiMethods.Load().Methods.TryGetValue(name, out var note);
        if (entry == null && note == null)
            return null;

        var recv = entry?.Receiver ?? note?.Receiver ?? receiver ?? "ai";
        var args = entry?.Params is { Count: > 0 } ps
            ? string.Join(", ", ps.Select(p => p.Optional ? $"[{p.Name}]" : p.Name))
            : note?.Args ?? "";
        var returns = entry?.Returns ?? note?.Returns;
        var signature = $"{recv}:{name}({args})" + (string.IsNullOrEmpty(returns) ? "" : $" \u2192 {returns}");
        return ScriptDocs.Compose(signature, entry, baseDescription: note?.Description, baseReturns: note?.Returns);
    }
}
