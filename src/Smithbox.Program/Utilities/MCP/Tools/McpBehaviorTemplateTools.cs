using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.HavokEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// The Behavior Editor's Templates tool as MCP tools, P9 of Claude/Documentation/MCP Analysis.md §11. A template
/// (Assets/HAVOK/Templates/&lt;game&gt;, or the project's .smithbox/Project/HAVOK/Templates) adds a batch of clips
/// (Category kind: an animation category registered on every matching selector) or of states (State kind: copies of
/// a template state for a run of IDs, with their wildcards and events). The plan and the apply are the tool's own
/// (HavokTemplatePlanner, HavokStateTemplatePlanner); applying is one undoable edit on the Behavior Editor's view.
/// </summary>
public static partial class McpBehaviorEditTools
{
    [McpServerTool(Name = "list_behavior_templates", Title = "List behavior templates", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the Behavior Editor's templates for this game (built-in and the project's own): name, kind " +
                 "(Category: register an animation category on matching selectors; State: copy a template state for a run " +
                 "of IDs), the file it is for, its inputs with defaults and ranges, and its ID groups.")]
    public static Task<string> ListBehaviorTemplates(CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            McpBehaviorTools.RequireBehaviorEditor(project);
            var templates = HavokBehaviorTemplates.Load(project, out var errors);

            static object Number(HavokTemplateNumber n) => new { @default = n.Default, min = n.Min, max = n.Max, required = n.Required ? true : (bool?)null };

            return ToJson(new
            {
                count = templates.Count,
                templates = templates.Select(t => new
                {
                    name = t.Name,
                    description = t.Description,
                    kind = t.Kind,
                    file = t.File,
                    fromProject = t.FromProject ? true : (bool?)null,
                    category = Number(t.Category),
                    reference = t.IsState ? null : Number(t.Reference),
                    offsetTypes = t.OffsetTypes?.Count > 0 ? t.OffsetTypes : null,
                    groups = t.Groups?.Count > 0 ? t.Groups.Select(g => new { name = g.Name, description = g.Description, ids = g.Ids.Count, on = g.Default }) : null,
                    stateMachine = t.IsState ? t.StateMachine : null,
                    firstId = t.IsState ? Number(t.Id) : null,
                    count = t.IsState ? Number(t.Count) : null,
                    step = t.IsState ? Number(t.Step) : null,
                    notes = t.Notes?.Count > 0 ? t.Notes : null
                }),
                errors = errors.Count > 0 ? errors : null,
                note = templates.Count == 0 ? "No templates for this game (only Elden Ring has built-in ones)." : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "apply_behavior_template", Title = "Plan or apply a behavior template", Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Plans a behavior template on a graph, as the Behavior Editor's Templates tool does, and with " +
                 "apply=true makes it (one undoable edit; undo('behaviors')). Without apply it only returns the plan: " +
                 "for a Category template, each animation ID and the selectors that get the clip; for a State template, " +
                 "each new state with its animation and events. Read the plan before applying.")]
    public static Task<string> ApplyBehaviorTemplate(
        [Description("Template name from list_behavior_templates.")] string template,
        [Description("Binder, e.g. c0000. Default the template's file (e.g. c0000 for c0000.hkx).")] string binder = null,
        [Description("Optional: the graph file. Default the template's file (e.g. c0000.hkx).")] string file = null,
        [Description("The animation category to add (e.g. 400 for a400_…). Default the template's.")] int? category = null,
        [Description("Category templates: the reference category whose clips are copied (and, with fromReference, whose IDs are used). Default the template's.")] int? reference = null,
        [Description("Category templates: take the IDs from every animation the reference category has, instead of the groups.")] bool fromReference = false,
        [Description("Category templates: the groups to use, by name. Default the groups the template has on.")] string[] groups = null,
        [Description("State templates: the first new ID. Default the template's.")] int? firstId = null,
        [Description("State templates: how many states. Default the template's.")] int? count = null,
        [Description("State templates: the ID step. Default the template's.")] int? step = null,
        [Description("State templates: the template state to copy, by name. Default the one the tool picks.")] string templateState = null,
        [Description("true to make the change; false (default) only returns the plan.")] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        if (apply)
            RequireEditsAllowed();

        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            McpBehaviorTools.RequireBehaviorEditor(project);

            var templates = HavokBehaviorTemplates.Load(project, out _);
            var t = templates.FirstOrDefault(x => x.Name.Equals(template?.Trim() ?? "", StringComparison.OrdinalIgnoreCase))
                    ?? throw Error($"No template '{template}'. Use list_behavior_templates{(templates.Count > 0 ? ": " + string.Join(", ", templates.Select(x => x.Name)) : "")}.");

            if (string.IsNullOrWhiteSpace(binder))
            {
                binder = t.File != null ? System.IO.Path.GetFileNameWithoutExtension(t.File) : throw Error($"'{t.Name}' is for any file: give binder and file.");

                // c9997.hkx is the graph NPC behbnds share: there is no c9997 binder, so the character must be named
                var (h, _) = McpBehaviorTools.RequireBehaviorEditor(project);
                if (!h.HavokBank.BehaviorBank.Keys.Any(k => k.Filename.Equals(binder, StringComparison.OrdinalIgnoreCase)))
                    throw Error($"'{t.Name}' is for {t.File}, which several characters share: give binder (the character, e.g. c3000).");
            }

            var graphFile = !string.IsNullOrWhiteSpace(file) ? file : t.File
                            ?? throw Error($"'{t.Name}' is for any file: give file (a graph from list_behavior_graphs).");

            // A behbnd has c0000.hkx three times (behavior, character, skeleton data): a template means the behavior graph
            if (string.IsNullOrWhiteSpace(file))
            {
                var (havok, _) = McpBehaviorTools.RequireBehaviorEditor(project);
                var entry = McpBehaviorTools.RequireBinder(project, havok, binder);
                var keys = havok.HavokBank.BehaviorBank[entry].Keys
                    .Where(k => System.IO.Path.GetFileName(k.Replace('\\', '/')).Equals(graphFile, StringComparison.OrdinalIgnoreCase)).ToList();
                graphFile = keys.FirstOrDefault(k => k.Replace('\\', '/').Contains("behavior", StringComparison.OrdinalIgnoreCase)) ?? keys.FirstOrDefault() ?? graphFile;
            }

            var g = Graph.Open(binder, graphFile);
            var categorySize = project.Descriptor.ProjectType is ProjectType.DES or ProjectType.DS1 or ProjectType.DS1R ? 10000 : 1000000;
            var maxCategory = categorySize == 10000 ? 99 : 999;

            int Clamp(int? value, HavokTemplateNumber n, string what)
            {
                var v = value ?? n.Default;
                if (v < n.Min || v > n.Max)
                    throw Error($"{what} must be {n.Min} to {n.Max} for '{t.Name}'.");
                return v;
            }

            var cat = Clamp(category, t.Category, "category");
            if (cat < 0 || cat > maxCategory)
                throw Error($"category must be 0 to {maxCategory}.");

            if (t.IsState)
            {
                var machine = HavokStateTemplatePlanner.FindMachine(g.Symbols, t.StateMachine)
                              ?? throw Error($"{g.Path} has no state machine '{t.StateMachine}', which '{t.Name}' is for.");
                var candidates = HavokStateTemplatePlanner.FindCandidates(g.Symbols, t, machine);
                if (candidates.Count == 0)
                    throw Error($"No state in '{t.StateMachine}' fits '{t.Name}' (a state matching its pattern, with a wildcard into it and a clip).");

                var index = string.IsNullOrWhiteSpace(templateState)
                    ? HavokStateTemplatePlanner.DefaultCandidate(candidates, cat)
                    : candidates.FindIndex(c => c.Name.Equals(templateState.Trim(), StringComparison.OrdinalIgnoreCase));
                if (index < 0)
                    throw Error($"No template state '{templateState}'. Candidates: {string.Join(", ", candidates.Take(20).Select(c => c.Name))}.");

                var candidate = candidates[index];
                var rows = HavokStateTemplatePlanner.Plan(g.Symbols, machine, candidate, Clamp(firstId, t.Id, "firstId"),
                    Clamp(count, t.Count, "count"), Clamp(step, t.Step, "step"), cat, categorySize);
                var adds = rows.Count(r => r.Include && r.Status is HavokStateTemplatePlanner.RowStatus.Add);

                object plan = new
                {
                    templateState = candidate.Name,
                    candidates = candidates.Count > 1 ? candidates.Take(20).Select(c => c.Name) : null,
                    toAdd = adds,
                    rows = rows.Take(200).Select(r => new
                    {
                        id = r.Id,
                        state = r.StateName,
                        animation = r.AnimationName,
                        status = r.Status.ToString(),
                        events = r.Events,
                        existingEvents = r.ExistingEvents.Count > 0 ? r.ExistingEvents : null,
                        idUsedBy = r.IdUsers > 0 ? r.IdUsers : (int?)null
                    })
                };

                if (!apply)
                    return ToJson(new { binder = g.Entry.Filename, file = g.Path, template = t.Name, kind = "State", category = cat, applied = false, plan });

                if (adds == 0)
                    throw Error("The plan adds nothing: every state exists already.");

                var action = HavokStateTemplatePlanner.Apply(g.Context, candidate, rows, cat, out var added, out var errors);
                g.Run(action, errors.FirstOrDefault());
                g.Refresh();

                return ToJson(new { binder = g.Entry.Filename, file = g.Path, template = t.Name, kind = "State", category = cat, applied = true, added, errors = errors.Count > 0 ? errors.Take(10) : null, plan });
            }
            else
            {
                var inputs = new HavokTemplatePlanner.Inputs
                {
                    Category = cat,
                    Reference = reference ?? t.Reference.Default,
                    FromReference = fromReference
                };

                if (inputs.FromReference && inputs.Reference < 0)
                    throw Error("fromReference needs a reference category.");

                if (groups?.Length > 0)
                {
                    foreach (var name in groups)
                    {
                        var i = t.Groups.FindIndex(x => x.Name.Equals(name?.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (i < 0)
                            throw Error($"'{t.Name}' has no group '{name}'. Groups: {string.Join(", ", t.Groups.Select(x => x.Name))}.");
                        inputs.Groups.Add(i);
                    }
                }
                else
                {
                    for (var i = 0; i < t.Groups.Count; i++)
                        if (t.Groups[i].Default)
                            inputs.Groups.Add(i);
                }

                var rows = HavokTemplatePlanner.Plan(g.Symbols, t, inputs, categorySize);
                var adds = HavokTemplatePlanner.CountAdds(rows);

                object plan = new
                {
                    toAdd = adds,
                    byStatus = rows.GroupBy(r => r.Status).ToDictionary(x => x.Key.ToString(), x => x.Count()),
                    rows = rows.Take(300).Select(r => new
                    {
                        animation = r.AnimationName,
                        group = r.Group,
                        status = r.Status.ToString(),
                        selectors = r.Targets.Count > 0 ? r.Targets.Select(x => g.RefOf(x.Selector) + (x.HasClip ? " (has it)" : "")) : null
                    })
                };

                if (!apply)
                    return ToJson(new { binder = g.Entry.Filename, file = g.Path, template = t.Name, kind = "Category", category = cat, reference = inputs.Reference, applied = false, plan });

                if (adds == 0)
                    throw Error("The plan adds nothing: every selector has the clip already, or none matches.");

                var action = HavokTemplatePlanner.Apply(g.Context, rows, cat, out var added, out var errors);
                g.Run(action, errors.FirstOrDefault());
                g.Refresh();

                return ToJson(new { binder = g.Entry.Filename, file = g.Path, template = t.Name, kind = "Category", category = cat, reference = inputs.Reference, applied = true, added, errors = errors.Count > 0 ? errors.Take(10) : null, plan });
            }
        }, cancellationToken);
    }
}
