using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.EmevdEditor;
using StudioCore.Editors.EsdEditor;
using StudioCore.Editors.HavokEditor;
using StudioCore.Editors.LuaEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.MaterialEditor;
using StudioCore.Editors.TimeActEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// run_checks: each editor's own problem checks (the ones its save check or Problems tool runs), through one tool.
/// MCP Analysis.md §11.2 (shared kinds), P2.
/// </summary>
[McpServerToolType]
public static class McpCheckTools
{
    private const int MaxIssues = 300;

    private sealed record Issue(string Severity, string File, string Location, string Kind, string Message);

    [McpServerTool(Name = "run_checks", Title = "Run an editor's checks", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Runs an editor's own problem checks (the ones Smithbox runs before saving, or in its Problems " +
                 "tool) and returns the issues found. Editors: maps (loaded maps; broken references, duplicate " +
                 "names and entity IDs, missing param rows), timeacts (time acts with unsaved changes), emevd, esd, " +
                 "materials, lua (syntax and characters that can't be saved), behaviors (one graph). Scope: give " +
                 "'file' for one file, or leave it out for every file with unsaved changes (maps: every loaded map). " +
                 "Run it after editing, before save.")]
    public static Task<string> RunChecks(
        [Description("Editor: maps, timeacts, emevd, esd, materials, lua or behaviors.")] string editor,
        [Description("Optional: one file. maps: a loaded map ID; timeacts: a source (c0000); emevd: a file (m10_00_00_00, " +
                     "common_func); esd: a file (t000001 or a talk binder); materials: a material name; lua: a binder " +
                     "(c0000 or a goal ID); behaviors: the behavior binder (c0000), with 'graph' for the graph inside.")] string file = null,
        [Description("behaviors only: the graph's file name inside the binder, as list_behavior_graphs gives it.")] string graph = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var name = editor?.Trim().ToLowerInvariant();

            var (issues, checkedNames) = name switch
            {
                "maps" or "map" => Maps(project, file),
                "timeacts" or "timeact" => TimeActs(project, file),
                "emevd" => Emevd(project, file),
                "esd" => Esd(project, file),
                "materials" or "material" => Materials(project, file),
                "lua" => Lua(project, file),
                "behaviors" or "behavior" => project.Handler?.BehaviorEditor?.View != null ? Bhv(project, file) : Behaviors(project, file, graph),
                "params" or "text" or "gparams" =>
                    throw Error($"Smithbox has no problem checks for {name}. Use compare_vanilla to see what changed."),
                _ => throw Error($"Unknown editor '{editor}'. Use maps, timeacts, emevd, esd, materials, lua or behaviors.")
            };

            return ToJson(new
            {
                editor = name,
                @checked = checkedNames,
                errors = issues.Count(i => i.Severity == "error"),
                warnings = issues.Count(i => i.Severity == "warning"),
                issues = issues.Take(MaxIssues).Select(i => new
                {
                    severity = i.Severity,
                    file = i.File,
                    location = i.Location,
                    kind = i.Kind,
                    message = i.Message
                }),
                truncated = issues.Count > MaxIssues ? (bool?)true : null,
                message = checkedNames.Count == 0 ? "Nothing to check: no file was given and none has unsaved changes." : null
            });
        }, cancellationToken);
    }

    private static (List<Issue>, List<string>) Maps(ProjectEntry project, string file)
    {
        var (_, view) = McpMapTools.RequireMapEditor(project);

        List<MapContainer> maps;

        if (!string.IsNullOrWhiteSpace(file))
        {
            maps = new List<MapContainer> { McpMapTools.RequireLoadedMap(project, view, file) };
        }
        else
        {
            maps = project.Handler.MapData.PrimaryBank.Maps.Values
                .Select(w => w.MapContainer)
                .Where(m => m != null && m.LoadState is MapListType.Loaded)
                .ToList();
        }

        var issues = MapCheck.Run(project, maps).Select(i => new Issue(
            i.Severity == MapCheckSeverity.Error ? "error" : "warning",
            i.Map?.Name, i.Entity?.Name, i.Kind.ToString(), i.Describe())).ToList();

        return (issues, maps.Select(m => m.Name).ToList());
    }

    private static (List<Issue>, List<string>) TimeActs(ProjectEntry project, string file)
    {
        var (_, bank, _) = McpTimeActTools.RequireTimeActEditor(project);

        var sources = !string.IsNullOrWhiteSpace(file)
            ? new List<TimeActContainerWrapper> { McpTimeActTools.RequireSource(bank, file) }
            : bank.GetAllSources().Where(s => s.HasUnsavedTimeActs).ToList();

        var issues = sources
            .SelectMany(TimeActSaveCheck.Check)
            .Select(i => new Issue("warning", i.Source?.Name, i.Entry?.Name, i.Fix != null ? "Fixable" : "Check", i.Message))
            .ToList();

        return (issues, sources.Select(s => s.Name).ToList());
    }

    private static (List<Issue>, List<string>) Emevd(ProjectEntry project, string file)
    {
        var (_, data, _) = McpEmevdTools.RequireEmevdEditor(project);
        var bank = data.PrimaryBank;

        var files = !string.IsNullOrWhiteSpace(file)
            ? new List<EmevdFileWrapper> { McpEmevdTools.RequireFile(bank, file) }
            : bank.GetDirtyFiles().Select(bank.FindFile).Where(f => f != null).ToList();

        var catalog = data.Catalog;
        var flags = project.Handler.ProjectData?.EventFlags;
        Func<long, bool> isFlagStored = flags != null ? flags.IsValid : null;

        var issues = new List<Issue>();

        foreach (var wrapper in files)
        {
            if (!wrapper.EnsureLoaded() || wrapper.Emevd == null)
            {
                issues.Add(new Issue("error", wrapper.Name, null, "Unreadable", "The file could not be read."));
                continue;
            }

            var scripts = new List<EmevdScript>();

            foreach (var ev in wrapper.Emevd.Events)
            {
                var script = EmevdScript.Build(catalog, ev);
                scripts.Add(script);

                foreach (var p in EmevdChecks.Run(script, id => bank.ResolveEvent(wrapper, id).ev, isFlagStored))
                    issues.Add(EmevdIssue(wrapper, p));
            }

            if (isFlagStored != null)
            {
                var built = new Dictionary<long, EmevdScript>();

                EmevdScript FindScript(long id)
                {
                    if (!built.TryGetValue(id, out var s))
                    {
                        s = bank.ResolveEvent(wrapper, id).ev is { } target ? EmevdScript.Build(catalog, target) : null;
                        built[id] = s;
                    }

                    return s;
                }

                foreach (var p in EmevdChecks.RunOwnFlags(wrapper.Name, scripts, FindScript, isFlagStored))
                    issues.Add(EmevdIssue(wrapper, p));
            }
        }

        return (issues, files.Select(f => f.Name).ToList());
    }

    private static Issue EmevdIssue(EmevdFileWrapper wrapper, EmevdProblem p)
    {
        var location = p.Line >= 0 ? $"event {p.EventId}, line {p.Line}" : $"event {p.EventId}";
        var message = LOC.Get($"EMEVD_Problem_{p.Kind}");

        if (!string.IsNullOrEmpty(p.Detail))
            message = $"{message}: {p.Detail}";

        // Vanilla files have some of these too, so none stops a save
        return new Issue("warning", wrapper.Name, location, p.Kind.ToString(), message);
    }

    private static (List<Issue>, List<string>) Esd(ProjectEntry project, string file)
    {
        var (_, data, _) = McpEsdTools.RequireEsdEditor(project);
        var bank = data.PrimaryBank;

        var containers = !string.IsNullOrWhiteSpace(file)
            ? new List<EsdContainer> { McpEsdTools.RequireContainer(bank, file) }
            : bank.Containers.Where(c => c.IsDirty).ToList();

        var issues = new List<Issue>();

        foreach (var container in containers)
        {
            if (!container.EnsureLoaded())
            {
                issues.Add(new Issue("error", container.Name, null, "Unreadable", container.LoadError ?? "The file could not be read."));
                continue;
            }

            var catalog = data.Catalog?.For(container.Kind);

            foreach (var wrapper in container.Files)
            {
                if (wrapper.Esd == null)
                {
                    issues.Add(new Issue("error", container.Name, wrapper.Name, "Unreadable", wrapper.LoadError ?? "The ESD could not be read."));
                    continue;
                }

                foreach (var p in EsdChecks.Run(wrapper.Esd, catalog))
                {
                    var message = p.Kind switch
                    {
                        EsdProblemKind.MissingTarget => $"A transition goes to state {p.Value}, which machine {p.Machine} doesn't have.",
                        EsdProblemKind.MissingMachine => $"A call goes to machine {p.Value}, which this ESD doesn't have.",
                        EsdProblemKind.ArgCount => $"{p.Name} is given {p.Value} argument(s); it takes {p.Min}–{p.Max}.",
                        EsdProblemKind.Undecoded => "An expression could not be decoded.",
                        _ => p.Kind.ToString()
                    };

                    issues.Add(new Issue(p.Kind == EsdProblemKind.Undecoded ? "warning" : "error", container.Name,
                        $"{wrapper.Name} machine {p.Machine} state {p.State}", p.Kind.ToString(), message));
                }
            }
        }

        return (issues, containers.Select(c => c.Name).ToList());
    }

    private static (List<Issue>, List<string>) Materials(ProjectEntry project, string file)
    {
        var (editor, bank, _) = McpMaterialTools.RequireMaterialEditor(project);

        var binders = bank.MTDs.Values.Cast<IMaterialBinder>().Concat(bank.MATBINs.Values).ToList();
        var files = new List<(IMaterialBinder Binder, MaterialFileWrapper File)>();

        if (!string.IsNullOrWhiteSpace(file))
        {
            var reference = McpMaterialTools.RequireMaterial(bank, file, null);
            var binder = binders.FirstOrDefault(b => b.GetFiles().Contains(reference.File));
            files.Add((binder, reference.File));
        }
        else
        {
            foreach (var binder in binders)
            {
                foreach (var f in binder.GetFiles().Where(f => f.IsDirty))
                    files.Add((binder, f));
            }
        }

        var issues = new List<Issue>();

        foreach (var (binder, f) in files)
        {
            var findings = binder != null
                ? MaterialEditorChecks.CheckFile(bank, binder, f, editor)
                : MaterialChecks.Check(McpMaterialTools.MaterialOf(f));

            foreach (var finding in findings)
            {
                issues.Add(new Issue(finding.Severity == MaterialCheckSeverity.Error ? "error" : "warning",
                    MaterialBank.ShortNameOf(f.Key), string.IsNullOrEmpty(finding.Target) ? null : finding.Target,
                    finding.Code, MaterialEditorChecks.Message(finding)));
            }
        }

        return (issues, files.Select(f => MaterialBank.ShortNameOf(f.File.Key)).ToList());
    }

    private static (List<Issue>, List<string>) Lua(ProjectEntry project, string file)
    {
        var editor = McpLuaTools.RequireLuaEditor(project);

        var containers = !string.IsNullOrWhiteSpace(file)
            ? new List<LuaContainer> { McpLuaTools.RequireContainer(editor, file) }
            : editor.Bank.Containers.Where(c => c.IsLoaded && c.IsDirty).ToList();

        var issues = new List<Issue>();

        foreach (var container in containers)
        {
            foreach (var script in container.Scripts)
            {
                // Only what would be saved: scripts never opened are as the game has them
                if (!string.IsNullOrWhiteSpace(file) ? !script.IsTextReady && !script.IsDirty : !script.IsDirty)
                    continue;

                var problem = script.SaveProblem();

                if (problem != null)
                    issues.Add(new Issue("error", container.Name, script.EntryName, "CannotSave", problem));
            }
        }

        return (issues, containers.Select(c => c.Name).ToList());
    }

    // AC6 .bhv files: the Behavior Editor's Problems checks, over every file or one binder's
    private static (List<Issue>, List<string>) Bhv(ProjectEntry project, string binder)
    {
        var findings = McpBhvTools.RunChecks(project, binder, out var skipped);
        var issues = findings.Select(x => new Issue(
            x.Finding.Severity.ToString().ToLowerInvariant(),
            $"{x.File.Binder.Name}/{x.File.Name}",
            Editors.BehaviorEditor.BhvDisplay.LocationLabel(x.File.BHV, x.Finding.Kind, x.Finding.State, x.Finding.Transition, x.Finding.Condition, x.Finding.Index),
            x.Finding.Code,
            LOC.Get($"BHV_Check_{x.Finding.Code}", x.Finding.Args))).ToList();

        if (skipped != null)
            issues.Add(new Issue("note", binder ?? "", "", "Skipped", skipped));

        var bank = McpBhvTools.RequireBhv(project).Bank;
        return (issues, bank.Binders.Where(b => string.IsNullOrWhiteSpace(binder) || b.Name.Equals(binder.Trim(), StringComparison.OrdinalIgnoreCase)).Select(b => b.Name).ToList());
    }

    private static (List<Issue>, List<string>) Behaviors(ProjectEntry project, string file, string graph)
    {
        if (string.IsNullOrWhiteSpace(file) || string.IsNullOrWhiteSpace(graph))
            throw Error("behaviors checks need 'file' (the binder, e.g. c0000) and 'graph' (as list_behavior_graphs gives it).");

        var (havok, _) = McpBehaviorTools.RequireBehaviorEditor(project);
        var (_, path, _, symbols) = McpBehaviorTools.RequireGraph(project, havok, file, graph);

        if (symbols == null)
            throw Error($"{graph} is not a behavior graph.");

        var issues = HavokBehaviorValidator.Run(project, symbols)
            .Select(p => new Issue("error", file, HavokBehaviorSymbols.GetLabel(p.Target), "Behavior", p.Message))
            .ToList();

        return (issues, new List<string> { $"{file}/{path}" });
    }
}
