using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The hover tooltip of the ESD code view (CodeEditorWidget.HoverDoc): a command (a statement: its name starts the line)
/// or a function (a condition's call). Names, arguments, types, enums and returns come from the catalogue
/// (Assets/ESD/Catalogues), the prose from Assets/ESD/Docs/&lt;GAME&gt;.json (<see cref="ScriptDocs"/>), keyed by kind
/// and bank + id (commands) or id (functions). See Claude/Documentation/Script Docs.md.
/// </summary>
public static class EsdHoverDocs
{
    public const string DocFolder = "ESD/Docs";

    /// <summary>Enum values listed in a parameter's format, at most</summary>
    private const int EnumListMax = 12;

    public static CodeHoverDoc For(CodeWordHit w, CodeDocument doc, ProjectType game, EsdKindCatalog cat)
    {
        if (cat == null || !w.IsWord)
            return null;

        // Only a call: the name is followed by '('
        var line = doc.GetLine(w.Start.Line);
        var after = line[w.End.Column..].TrimStart();
        if (!after.StartsWith('('))
            return null;

        // A statement is a command; anything else (a condition, an argument) a function
        var statement = string.IsNullOrWhiteSpace(line[..w.Start.Column]);
        var docs = ScriptDocs.Load(DocFolder, game);

        CodeHoverDoc command = null;
        if (EsdScript.CommandKey(cat, w.Text) is { } key)
            command = Command(cat, key.Bank, key.Id, w.Text, docs);
        CodeHoverDoc function = null;
        if (EsdExprText.FunctionId(cat, w.Text) is { } fid)
            function = Function(cat, fid, w.Text, docs);

        return statement ? command ?? function : function ?? command;
    }

    private static CodeHoverDoc Command(EsdKindCatalog cat, int bank, int id, string name, ScriptDocFile docs)
    {
        var def = cat.Command(bank, id);
        var entry = docs.Entries.FirstOrDefault(e => e.Type == "Command" && Same(e.Kind, cat.Kind) && e.Bank == bank && e.Id == id);
        var notes = new List<string> { LOC.Get("ESD_Hover_Command_Id", bank, id) };
        AddOldNames(def, notes);
        return ScriptDocs.Compose(Signature(name, def, entry, null), entry, Params(cat, def), def?.Comment, notes: notes);
    }

    private static CodeHoverDoc Function(EsdKindCatalog cat, long id, string name, ScriptDocFile docs)
    {
        var def = cat.Function(id);
        var entry = docs.Entries.FirstOrDefault(e => e.Type == "Function" && Same(e.Kind, cat.Kind) && e.Id == id);
        var returns = Returns(cat, def);
        var notes = new List<string> { LOC.Get("ESD_Hover_Function_Id", id) };
        AddOldNames(def, notes);
        return ScriptDocs.Compose(Signature(name, def, entry, entry?.Returns ?? returns), entry, Params(cat, def), def?.Comment,
            returns, notes);
    }

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    private static void AddOldNames(EsdCallDef def, List<string> notes)
    {
        if (def?.OldNames is { Count: > 0 } old)
            notes.Add(LOC.Get("ESD_Hover_Old_Names", string.Join(", ", old)));
    }

    private static string Signature(string name, EsdCallDef def, ScriptDocEntry entry, string returns)
    {
        IEnumerable<(string Name, bool Optional)> args = entry?.Params is { Count: > 0 } ps
            ? ps.Select(p => (p.Name, p.Optional))
            : def?.Args.Select(a => (a.Name, a.Optional)) ?? Enumerable.Empty<(string, bool)>();
        var list = string.Join(", ", args.Select(a => a.Optional ? $"[{a.Name}]" : a.Name));
        return $"{name}({list})" + (string.IsNullOrEmpty(returns) ? "" : $" \u2192 {returns}");
    }

    /// <summary>The catalogue's parameters: name, the form of the value (type, what it refers to, the enum's values), note</summary>
    private static List<CodeHoverParam> Params(EsdKindCatalog cat, EsdCallDef def)
    {
        var list = new List<CodeHoverParam>();
        if (def == null)
            return list;
        foreach (var a in def.Args)
            list.Add(new CodeHoverParam(a.Name, Format(cat, a.Type, a.Role, a.Enum), a.Comment, a.Optional));
        return list;
    }

    private static string Returns(EsdKindCatalog cat, EsdCallDef def)
    {
        if (def == null)
            return null;
        var form = Format(cat, def.ReturnType, null, def.ReturnEnum);
        if (def.BinaryReturn)
            form = string.IsNullOrEmpty(form) ? "bool" : form;
        if (string.IsNullOrEmpty(def.ReturnName))
            return form;
        return string.IsNullOrEmpty(form) ? def.ReturnName : $"{def.ReturnName} ({form})";
    }

    private static string Format(EsdKindCatalog cat, string type, string role, string enumName)
    {
        var parts = new List<string>();
        if (!string.IsNullOrEmpty(type) && !(type == "enum" && !string.IsNullOrEmpty(enumName)))
            parts.Add(type);
        if (!string.IsNullOrEmpty(role))
            parts.Add(LOC.Get("ESD_Hover_Role", role));
        if (cat.FindEnum(enumName) is { } en)
        {
            var values = en.Values.OrderBy(v => v.Key).Take(EnumListMax).Select(v => $"{v.Key} = {v.Value}");
            var text = string.Join(", ", values);
            if (en.Values.Count > EnumListMax)
                text += ", …";
            parts.Add($"{enumName}: {text}");
        }
        else if (!string.IsNullOrEmpty(enumName))
            parts.Add(enumName);
        return parts.Count == 0 ? null : string.Join("; ", parts);
    }
}
