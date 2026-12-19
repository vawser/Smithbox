using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Editors.EmevdEditor;
using StudioCore.Editors.EsdEditor;
using StudioCore.Utilities.MCP.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// Read-only reference material as MCP resources (F5, P8 of Claude/Documentation/MCP Analysis.md §11): what a client
/// can attach to the conversation instead of calling a tool. Each is the same text a tool or editor shows, for the
/// open project's game. Resources are not split into tool groups: one that needs an editor the project lacks says so.
/// </summary>
[McpServerResourceType]
public static class McpReferenceResources
{
    [McpServerResource(UriTemplate = "smithbox://reference/mass-edit", Name = "mass_edit_syntax", Title = "Param mass edit syntax", MimeType = "text/plain")]
    [Description("The param mass edit syntax and every search, operation and argument command (as get_mass_edit_help).")]
    public static Task<string> MassEdit(CancellationToken cancellationToken = default) =>
        McpParamTools.GetMassEditHelp(cancellationToken);

    [McpServerResource(UriTemplate = "smithbox://params/{param}", Name = "param_fields", Title = "A param's fields", MimeType = "application/json")]
    [Description("A param's fields with types, descriptions, enum values and references (as describe_param with enum values).")]
    public static Task<string> ParamFields(
        [Description("Param name, e.g. EquipParamWeapon.")] string param,
        CancellationToken cancellationToken = default) =>
        McpParamTools.DescribeParam(param, null, true, cancellationToken);

    [McpServerResource(UriTemplate = "smithbox://emevd/instructions", Name = "emevd_instructions", Title = "EMEVD instructions", MimeType = "text/plain")]
    [Description("Every EMEVD instruction of the project's game, by bank[id], with its arguments (type, enum, what " +
                 "it refers to), then the enums. The EMEVD Editor's instruction catalogue.")]
    public static Task<string> EmevdInstructions(CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var catalog = RequireProject().Handler?.EmevdData?.Catalog
                          ?? throw Error("The EMEVD Editor is not enabled for this project, or its catalogue isn't loaded.");

            var sb = new StringBuilder();
            sb.AppendLine($"EMEVD INSTRUCTIONS ({catalog.Game})");
            sb.AppendLine("bank[id] Name(argument: type [enum] [refers to], ...). Arguments are passed by name or position.");

            var enums = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var cls in catalog.Classes.Values.OrderBy(c => c.Bank))
            {
                sb.AppendLine();
                sb.AppendLine($"## {cls.Bank} {cls.DisplayName}");

                foreach (var ins in cls.Instructions.Values.OrderBy(i => i.ID))
                {
                    var args = string.Join(", ", ins.Args.Select(a =>
                    {
                        var s = $"{a.DisplayName}: {a.Type.ToString().ToLowerInvariant()}";
                        if (!string.IsNullOrEmpty(a.EnumKey))
                        {
                            s += $" enum {catalog.FindEnum(a.EnumKey)?.DisplayName ?? a.EnumKey}";
                            enums.Add(a.EnumKey);
                        }
                        if (a.Role != EmevdArgRole.None)
                            s += $" ({a.Role})";
                        if (a.Optional)
                            s += " optional";
                        return s;
                    }));

                    sb.AppendLine($"{ins.Bank}[{ins.ID:D2}] {ins.DisplayName}({args}){(ins.RepeatLastArg ? " (last argument repeats)" : "")}");
                }
            }

            AppendEnums(sb, enums.Select(k => catalog.FindEnum(k)).Where(e => e != null).Select(e => (e.DisplayName, e.Values)));
            return sb.ToString();
        }, cancellationToken);
    }

    [McpServerResource(UriTemplate = "smithbox://esd/{kind}", Name = "esd_functions", Title = "ESD commands and functions", MimeType = "text/plain")]
    [Description("The ESD commands (bank:id) and functions (id) of one script kind (talk, chr, menu, event or ai) for " +
                 "the project's game, with arguments and return values, then the enums. The ESD Editor's catalogue.")]
    public static Task<string> EsdFunctions(
        [Description("Script kind: talk, chr, menu, event or ai.")] string kind,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var catalog = RequireProject().Handler?.EsdData?.Catalog
                          ?? throw Error("The ESD Editor is not enabled for this project, or its catalogue isn't loaded.");

            if (!Enum.TryParse<EsdScriptKind>(kind?.Trim(), true, out var k))
                throw Error($"Unknown kind '{kind}'. Use one of: {string.Join(", ", Enum.GetNames<EsdScriptKind>().Select(n => n.ToLowerInvariant()))}.");

            var defs = catalog.For(k) ?? throw Error($"The {catalog.Game} catalogue has nothing for {k} scripts. It has: {string.Join(", ", catalog.Kinds.Keys)}.");

            var sb = new StringBuilder();
            sb.AppendLine($"ESD {k.ToString().ToUpperInvariant()} SCRIPTS ({catalog.Game})");

            var enums = new SortedSet<string>(StringComparer.Ordinal);
            string Args(EsdCallDef d) => string.Join(", ", d.Args.Select(a =>
            {
                var s = $"{a.Name}: {a.Type}";
                if (!string.IsNullOrEmpty(a.Enum)) { s += $" enum {a.Enum}"; enums.Add(a.Enum); }
                if (!string.IsNullOrEmpty(a.Role)) s += $" ({a.Role})";
                if (a.Optional) s += " optional";
                return s;
            }));
            string Comment(string c) => string.IsNullOrWhiteSpace(c) ? "" : $"  // {c.Replace('\n', ' ').Trim()}";

            sb.AppendLine();
            sb.AppendLine("## Commands (bank:id)");
            foreach (var c in defs.Commands.Values.OrderBy(c => c.Bank).ThenBy(c => c.Id))
                sb.AppendLine($"{c.Bank}:{c.Id} {c.Name}({Args(c)}){Comment(c.Comment)}");

            sb.AppendLine();
            sb.AppendLine("## Functions (id)");
            foreach (var f in defs.Functions.Values.OrderBy(f => f.Id))
            {
                var ret = string.IsNullOrEmpty(f.ReturnType) ? "" : $" -> {f.ReturnType}{(string.IsNullOrEmpty(f.ReturnEnum) ? "" : $" enum {f.ReturnEnum}")}";
                if (!string.IsNullOrEmpty(f.ReturnEnum)) enums.Add(f.ReturnEnum);
                sb.AppendLine($"{f.Id} {f.Name}({Args(f)}){ret}{Comment(f.Comment)}");
            }

            AppendEnums(sb, enums.Select(n => defs.FindEnum(n)).Where(e => e != null).Select(e => (e.Name, e.Values)));
            return sb.ToString();
        }, cancellationToken);
    }

    [McpServerResource(UriTemplate = "smithbox://timeacts/events", Name = "time_act_events", Title = "Time act event types", MimeType = "text/plain")]
    [Description("The time act event types of the project's game (the character event set): each type's ID, name and " +
                 "parameters, with their annotated names and descriptions, and the params or aliases they refer to.")]
    public static Task<string> TimeActEvents(CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var data = RequireProject().Handler?.TimeActData
                       ?? throw Error("The Time Act Editor is not enabled for this project.");
            var source = data.PrimaryBank?.GetCharacters()?.FirstOrDefault()
                         ?? throw Error("The project has no character time acts loaded.");
            var template = data.GetTemplate(source)
                           ?? throw Error("The time act event templates for this game could not be found.");

            var sb = new StringBuilder();
            sb.AppendLine("TIME ACT EVENT TYPES");
            sb.AppendLine("type Name: parameter (type) [display name: description] [-> param or alias], ...");

            foreach (var ev in template.Values.OrderBy(e => e.ID))
            {
                sb.AppendLine();
                sb.AppendLine($"{ev.ID} {ev.Name}");

                foreach (var p in ev.Values)
                {
                    if (p.ValueToAssert != null)
                        continue;

                    var line = $"  {p.Name} ({p.Type})";
                    var note = data.GetFieldAnnotation(ev, p.Name);
                    if (note != null && (!string.IsNullOrEmpty(note.Name) || !string.IsNullOrEmpty(note.Description)))
                        line += $" [{string.Join(": ", new[] { note.Name, note.Description?.Replace('\n', ' ') }.Where(s => !string.IsNullOrEmpty(s)))}]";

                    var meta = data.GetFieldMeta(ev, p.Name);
                    if (!string.IsNullOrEmpty(meta?.ParamRef))
                        line += $" -> {meta.ParamRef}";
                    else if (!string.IsNullOrEmpty(meta?.Alias))
                        line += $" -> {meta.Alias} alias";

                    if (p.EnumEntries?.Count > 0)
                        line += " enum: " + string.Join(", ", p.EnumEntries.Take(40).Select(e => e.Key)) + (p.EnumEntries.Count > 40 ? ", …" : "");

                    sb.AppendLine(line);
                }
            }

            return sb.ToString();
        }, cancellationToken);
    }

    private static void AppendEnums(StringBuilder sb, IEnumerable<(string Name, Dictionary<long, string> Values)> enums)
    {
        var list = enums.ToList();
        if (list.Count == 0)
            return;

        sb.AppendLine();
        sb.AppendLine("## Enums");
        foreach (var (name, values) in list)
            sb.AppendLine($"{name}: {string.Join(", ", values.OrderBy(v => v.Key).Select(v => $"{v.Key.ToString(CultureInfo.InvariantCulture)}={v.Value}"))}");
    }
}
