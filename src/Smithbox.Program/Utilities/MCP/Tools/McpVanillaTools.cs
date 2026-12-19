using Andre.Formats;
using MaterialReference = StudioCore.Editors.MaterialEditor.MaterialReference;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.EmevdEditor;
using StudioCore.Editors.EsdEditor;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.LuaEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.MaterialEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextEditor;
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
/// compare_vanilla and revert_to_vanilla: what the project changed from the game's own files, and taking it back,
/// through each editor's vanilla comparison and its revert actions. MCP Analysis.md §11.2 (shared kinds), P2.
/// </summary>
[McpServerToolType]
public static class McpVanillaTools
{
    private const int DefaultLimit = 200;
    private static readonly TimeSpan VanillaTimeout = TimeSpan.FromMinutes(2);

    #region Compare
    [McpServerTool(Name = "compare_vanilla", Title = "Compare with the game's files", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("What the project changed from the game's own (vanilla) data, unsaved edits included: the items added, " +
                 "modified and removed in a file, or the detail of one item. Editors and what 'file' / 'item' are: " +
                 "params (param name / row ID: field differences), text (text file + 'fmg' / entry ID), maps (a loaded " +
                 "map / object name: field differences), gparams (file / group key), timeacts (source / animation " +
                 "name), emevd (file / event ID), esd (file), materials (material name), lua (binder).")]
    public static Task<string> CompareVanilla(
        [Description("Editor: params, text, maps, gparams, timeacts, emevd, esd, materials or lua.")] string editor,
        [Description("The file (see the tool description for each editor).")] string file,
        [Description("Optional: one item in the file, for its detail.")] string item = null,
        [Description("text only: the FMG (ID or name).")] string fmg = null,
        [Description("Most items to list per kind (added, modified, removed). Default 200.")] int limit = DefaultLimit,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        limit = Math.Clamp(limit, 1, 2000);
        var name = editor?.Trim().ToLowerInvariant();

        return McpMainThread.RunUntil<string>(() =>
        {
            var project = RequireProject();

            // Each returns a poll: null while the game's copy is still being read
            Func<object> poll = name switch
            {
                "params" or "param" => Once(() => CompareParam(project, file, item, limit)),
                "text" => Once(() => CompareText(project, file, fmg, item, limit)),
                "maps" or "map" => Once(() => CompareMap(project, file, item, limit)),
                "gparams" or "gparam" => Once(() => CompareGparam(project, file, item, limit)),
                "timeacts" or "timeact" => CompareTimeAct(project, file, item, limit),
                "emevd" => Once(() => CompareEmevd(project, file, item, limit)),
                "esd" => Once(() => CompareEsd(project, file, limit)),
                "materials" or "material" => CompareMaterial(project, file),
                "lua" => CompareLua(project, file, limit),
                _ => throw Error($"Unknown editor '{editor}'. Use params, text, maps, gparams, timeacts, emevd, esd, materials or lua.")
            };

            return () => poll() is { } result
                ? McpPoll<string>.Done(ToJson(result))
                : McpPoll<string>.Wait("Reading the game's copy");
        }, VanillaTimeout, "The game's copy is still being read. Try again in a moment.", progress, cancellationToken);
    }

    private static Func<object> Once(Func<object> compute)
    {
        var result = compute();
        return () => result;
    }

    private static object Listed<T>(IEnumerable<T> items, int limit, out int count)
    {
        var list = items.ToList();
        count = list.Count;
        return list.Take(limit).ToList();
    }

    private static object CompareParam(ProjectEntry project, string file, string item, int limit)
    {
        var editor = RequireParamEditor(project);
        var bank = Bank(editor);
        var p = RequireParam(bank, file);
        var paramName = McpParamTools.RequireParamName(bank, p);
        var vanilla = RequireVanillaParam(project, paramName);

        if (!string.IsNullOrWhiteSpace(item))
        {
            var id = ParseInt(item, "row ID");
            var rows = p.Rows.Where(r => r.ID == id).ToList();
            var vanillaRows = vanilla.Rows.Where(r => r.ID == id).ToList();

            if (rows.Count == 0 && vanillaRows.Count == 0)
                throw Error($"Neither the project nor the game has {paramName} row {id}.");

            if (rows.Count == 0)
                return new { editor = "params", file = paramName, item = id, status = "removed", vanillaName = vanillaRows[0].Name };

            if (vanillaRows.Count == 0)
                return new { editor = "params", file = paramName, item = id, status = "added", name = rows[0].Name };

            var row = rows[0];
            var vrow = vanillaRows[0];
            var fields = new List<object>();

            foreach (var col in p.Columns)
            {
                var vcol = vanilla[col.Def.InternalName];
                if (vcol == null)
                    continue;

                object current = row[col].Value;
                object original = vrow[vcol].Value;

                if (ParamUtils.IsValueDiff(ref current, ref original, current.GetType()))
                    fields.Add(new { field = col.Def.InternalName, current = FormatValue(current), vanilla = FormatValue(original) });
            }

            return new
            {
                editor = "params",
                file = paramName,
                item = id,
                status = fields.Count > 0 || row.Name != vrow.Name ? "modified" : "unchanged",
                name = row.Name != vrow.Name ? new { current = row.Name, vanilla = vrow.Name } : null,
                fields
            };
        }

        // Matched by ID, the k-th row of an ID with the k-th of the game's (as Reset to Vanilla does)
        var vanillaById = vanilla.Rows.GroupBy(r => r.ID).ToDictionary(g => g.Key, g => g.ToList());
        var seen = new Dictionary<int, int>();
        var added = new List<object>();
        var modified = new List<object>();

        foreach (var row in p.Rows)
        {
            var k = seen.TryGetValue(row.ID, out var n) ? n : 0;
            seen[row.ID] = k + 1;

            if (!vanillaById.TryGetValue(row.ID, out var vrows) || k >= vrows.Count)
                added.Add(new { id = row.ID, name = NullIfEmpty(row.Name) });
            else if (!row.RowMatches(vrows[k]))
                modified.Add(new { id = row.ID, name = NullIfEmpty(row.Name) });
        }

        var removed = vanillaById
            .SelectMany(g => g.Value.Skip(seen.TryGetValue(g.Key, out var c) ? c : 0))
            .Select(r => new { id = r.ID, name = NullIfEmpty(r.Name) });

        return new
        {
            editor = "params",
            file = paramName,
            added = Listed(added, limit, out var addedCount),
            modified = Listed(modified, limit, out var modifiedCount),
            removed = Listed(removed, limit, out var removedCount),
            counts = new { added = addedCount, modified = modifiedCount, removed = removedCount }
        };
    }

    private static object CompareText(ProjectEntry project, string file, string fmg, string item, int limit)
    {
        var (entry, container) = RequireTextFile(GetTextBank(project), file);
        var wrapper = RequireFmg(container, fmg);
        var vanillaFmg = FindVanillaFmg(project, container, wrapper);

        if (vanillaFmg == null)
            return new { editor = "text", file = entry.Path, fmg = wrapper.Name, status = "added", message = "The game has no such FMG." };

        var vanillaText = new Dictionary<int, string>();
        foreach (var e in vanillaFmg.Entries)
            vanillaText[e.ID] = e.Text;

        var current = new Dictionary<int, string>();
        foreach (var e in wrapper.File.Entries)
            current[e.ID] = e.Text;

        if (!string.IsNullOrWhiteSpace(item))
        {
            var id = ParseInt(item, "entry ID");
            var has = current.TryGetValue(id, out var text);
            var hadVanilla = vanillaText.TryGetValue(id, out var original);

            return new
            {
                editor = "text",
                file = entry.Path,
                fmg = wrapper.Name,
                item = id,
                status = !has && !hadVanilla ? "missing" : !has ? "removed" : !hadVanilla ? "added" : text == original ? "unchanged" : "modified",
                current = has ? text : null,
                vanilla = hadVanilla ? original : null
            };
        }

        var added = current.Where(c => !vanillaText.ContainsKey(c.Key)).Select(c => new { id = c.Key, text = Short(c.Value) });
        var modified = current.Where(c => vanillaText.TryGetValue(c.Key, out var v) && v != c.Value)
            .Select(c => new { id = c.Key, text = Short(c.Value), vanilla = Short(vanillaText[c.Key]) });
        var removed = vanillaText.Where(v => !current.ContainsKey(v.Key)).Select(v => new { id = v.Key, vanilla = Short(v.Value) });

        return new
        {
            editor = "text",
            file = entry.Path,
            fmg = wrapper.Name,
            added = Listed(added, limit, out var a),
            modified = Listed(modified, limit, out var m),
            removed = Listed(removed, limit, out var r),
            counts = new { added = a, modified = m, removed = r }
        };
    }

    private static object CompareMap(ProjectEntry project, string file, string item, int limit)
    {
        var (editor, view) = McpMapTools.RequireMapEditor(project);
        var map = McpMapTools.RequireLoadedMap(project, view, file);
        var compare = editor.VanillaCompare;

        if (!compare.HasVanilla(map))
            return new { editor = "maps", file = map.Name, status = "added", message = "The game has no such map." };

        var entities = McpMapTools.Entities(map, "all").ToList();

        if (!string.IsNullOrWhiteSpace(item))
        {
            var match = entities.FirstOrDefault(e => string.Equals(e.Entity.Name, item.Trim(), StringComparison.OrdinalIgnoreCase));

            if (match.Entity == null)
            {
                var removedEntry = compare.GetRemoved(map).FirstOrDefault(r => string.Equals(r.Name, item.Trim(), StringComparison.OrdinalIgnoreCase));
                if (removedEntry != null)
                    return new { editor = "maps", file = map.Name, item = removedEntry.Name, status = "removed", type = removedEntry.GetType().Name };

                throw Error($"{map.Name} has no object '{item}', and the game's map doesn't either.");
            }

            var status = compare.GetStatus(match.Entity);
            var diffs = status == VanillaStatus.Modified ? compare.GetDiffs(match.Entity) : new List<MsbFieldDiff>();

            return new
            {
                editor = "maps",
                file = map.Name,
                item = match.Entity.Name,
                status = Status(status),
                fields = diffs.Take(limit).Select(d => new
                {
                    field = d.Path,
                    current = MapVanillaCompare.Format(d.Current),
                    vanilla = MapVanillaCompare.Format(d.Vanilla),
                    revertable = MapVanillaCompare.CanRevert(d)
                })
            };
        }

        var statuses = entities.Select(e => (e.Entity, e.Kind, Status: compare.GetStatus(e.Entity))).ToList();

        return new
        {
            editor = "maps",
            file = map.Name,
            added = Listed(statuses.Where(s => s.Status == VanillaStatus.Added)
                .Select(s => new { name = s.Entity.Name, kind = s.Kind, type = McpMapTools.TypeName(s.Entity) }), limit, out var a),
            modified = Listed(statuses.Where(s => s.Status == VanillaStatus.Modified)
                .Select(s => new { name = s.Entity.Name, kind = s.Kind, type = McpMapTools.TypeName(s.Entity) }), limit, out var m),
            removed = Listed(compare.GetRemoved(map).Select(r => new { name = r.Name, type = r.GetType().Name }), limit, out var r),
            counts = new { added = a, modified = m, removed = r }
        };
    }

    private static object CompareGparam(ProjectEntry project, string file, string item, int limit)
    {
        var (_, bank, view) = McpGparamTools.RequireGparamEditor(project);
        var (entry, gparam) = McpGparamTools.RequireFile(bank, file);
        var vanillaGparam = ReadVanillaGparam(project, entry);

        if (vanillaGparam == null)
            return new { editor = "gparams", file = entry.Filename, status = "added", message = "The game has no such file." };

        var compare = view.VanillaCompare;
        var groups = gparam.Params;

        if (!string.IsNullOrWhiteSpace(item))
        {
            var group = McpGparamTools.RequireGroup(gparam, item);
            var vgroup = vanillaGparam.Params.FirstOrDefault(g => g.Key == group.Key);

            return new
            {
                editor = "gparams",
                file = entry.Filename,
                item = group.Key,
                status = Status(compare.GroupStatus(entry, group)),
                fields = group.Fields
                    .Select(f => new { field = f.Key, status = Status(compare.FieldStatus(entry, group, f)) })
                    .Where(f => f.status != "unchanged")
                    .Take(limit),
                removedFields = vgroup?.Fields.Where(vf => group.Fields.All(f => f.Key != vf.Key)).Select(vf => vf.Key).Take(limit)
            };
        }

        var statuses = groups.Select(g => (g.Key, Status: compare.GroupStatus(entry, g))).ToList();

        return new
        {
            editor = "gparams",
            file = entry.Filename,
            added = Listed(statuses.Where(s => s.Status == VanillaStatus.Added).Select(s => s.Key), limit, out var a),
            modified = Listed(statuses.Where(s => s.Status == VanillaStatus.Modified).Select(s => s.Key), limit, out var m),
            removed = Listed(vanillaGparam.Params.Where(vg => groups.All(g => g.Key != vg.Key)).Select(vg => vg.Key), limit, out var r),
            counts = new { added = a, modified = m, removed = r }
        };
    }

    private static Func<object> CompareTimeAct(ProjectEntry project, string file, string item, int limit)
    {
        var (_, bank, _) = McpTimeActTools.RequireTimeActEditor(project);
        var src = McpTimeActTools.RequireSource(bank, file);

        if (!string.IsNullOrWhiteSpace(item))
        {
            var (entry, anim) = McpTimeActTools.RequireAnimation(src, item);

            return () =>
            {
                var diff = src.Vanilla.GetAnimationDiff(entry, anim);

                if (diff.Status == TimeActVanillaStatus.Unknown && src.Vanilla.IsReading)
                    return null;

                return new
                {
                    editor = "timeacts",
                    file = src.Name,
                    item = src.GetAnimationName(entry, anim),
                    timeAct = entry.Name,
                    status = TimeActStatus(diff.Status),
                    headerChanged = diff.MiniHeaderChanged ? true : (bool?)null,
                    fileNameChanged = diff.FileNameChanged ? true : (bool?)null,
                    groupsChanged = diff.GroupsChanged ? true : (bool?)null,
                    events = diff.Events == null ? null : new
                    {
                        added = diff.Events.Added.Count,
                        removed = diff.Events.Removed.Count,
                        modified = diff.Events.ModifiedCount
                    }
                };
            };
        }

        return () =>
        {
            if (src.Vanilla.IsReading)
                return null;

            var result = new List<object>();

            foreach (var entry in src.TimeActs)
            {
                entry.Load();
                var diff = src.Vanilla.GetEntryDiff(entry, true);

                if (diff.Status == TimeActVanillaStatus.Unknown && src.Vanilla.IsReading)
                    return null;

                if (diff.Status == TimeActVanillaStatus.Same)
                    continue;

                result.Add(new
                {
                    timeAct = entry.Name,
                    status = TimeActStatus(diff.Status),
                    headerChanged = diff.HeaderChanged ? true : (bool?)null,
                    addedAnimations = diff.AddedAnimations,
                    modifiedAnimations = diff.ModifiedAnimations,
                    removedAnimations = diff.RemovedAnimations.Take(limit).Select(a => a.ID).ToList()
                });
            }

            return new
            {
                editor = "timeacts",
                file = src.Name,
                gameHasSource = src.Vanilla.GameHasSource,
                changedTimeActs = result,
                message = result.Count == 0 ? "No time act differs from the game's." : null
            };
        };
    }

    private static object CompareEmevd(ProjectEntry project, string file, string item, int limit)
    {
        var (_, data, _) = McpEmevdTools.RequireEmevdEditor(project);
        var wrapper = McpEmevdTools.RequireFile(data.PrimaryBank, file);
        var vanilla = ReadVanillaEmevd(project, wrapper);

        if (vanilla == null)
            return new { editor = "emevd", file = wrapper.Name, status = "added", message = "The game has no such file." };

        var vanillaEvents = new Dictionary<long, EMEVD.Event>();
        foreach (var ev in vanilla.Events)
            vanillaEvents.TryAdd(ev.ID, ev);

        var events = wrapper.Emevd.Events;

        if (!string.IsNullOrWhiteSpace(item))
        {
            var id = ParseLong(item, "event ID");
            var ev = events.FirstOrDefault(e => e.ID == id);
            vanillaEvents.TryGetValue(id, out var original);

            return new
            {
                editor = "emevd",
                file = wrapper.Name,
                item = id,
                status = ev == null && original == null ? "missing" : ev == null ? "removed" : original == null ? "added"
                    : EmevdCompare.SameEvent(ev, original) ? "unchanged" : "modified",
                instructions = ev?.Instructions.Count,
                vanillaInstructions = original?.Instructions.Count,
                restBehaviorChanged = ev != null && original != null && ev.RestBehavior != original.RestBehavior ? true : (bool?)null
            };
        }

        var ids = events.Select(e => e.ID).ToHashSet();

        return new
        {
            editor = "emevd",
            file = wrapper.Name,
            propertiesChanged = !EmevdCompare.SameProperties(wrapper.Emevd, vanilla) ? true : (bool?)null,
            added = Listed(events.Where(e => !vanillaEvents.ContainsKey(e.ID)).Select(e => e.ID), limit, out var a),
            modified = Listed(events.Where(e => vanillaEvents.TryGetValue(e.ID, out var v) && !EmevdCompare.SameEvent(e, v)).Select(e => e.ID), limit, out var m),
            removed = Listed(vanillaEvents.Keys.Where(k => !ids.Contains(k)), limit, out var r),
            counts = new { added = a, modified = m, removed = r }
        };
    }

    private static object CompareEsd(ProjectEntry project, string file, int limit)
    {
        var (_, data, _) = McpEsdTools.RequireEsdEditor(project);
        var container = McpEsdTools.RequireContainer(data.PrimaryBank, file);

        if (!container.EnsureLoaded())
            throw Error($"{container.Name} could not be read: {container.LoadError}");

        var bytes = project.VFS.VanillaFS?.ReadFile(container.Path);
        if (bytes == null)
            return new { editor = "esd", file = container.Name, status = "added", message = "The game has no such file." };

        var vanilla = EsdMergeSource.ReadContainer(bytes.Value, container.IsBinder, container.Name)
            .ToDictionary(e => e.Name, e => e, StringComparer.OrdinalIgnoreCase);

        var esds = new List<object>();

        foreach (var wrapper in container.Files)
        {
            if (wrapper.Esd == null)
                continue;

            if (!vanilla.TryGetValue(wrapper.Name, out var original) || original.Esd == null)
            {
                esds.Add(new { esd = wrapper.Name, status = "added" });
                continue;
            }

            var machines = wrapper.Esd.StateGroups;
            var vmachines = original.Esd.StateGroups;

            esds.Add(new
            {
                esd = wrapper.Name,
                status = EsdCompare.SameEsd(wrapper.Esd, original.Esd) ? "unchanged" : "modified",
                addedMachines = machines.Keys.Where(k => !vmachines.ContainsKey(k)).Take(limit),
                modifiedMachines = machines.Where(m => vmachines.TryGetValue(m.Key, out var v) && !EsdCompare.SameMachine(m.Value, v, null, m.Key))
                    .Select(m => m.Key).Take(limit),
                removedMachines = vmachines.Keys.Where(k => !machines.ContainsKey(k)).Take(limit)
            });
        }

        var removed = vanilla.Keys.Where(k => container.Files.All(f => !string.Equals(f.Name, k, StringComparison.OrdinalIgnoreCase)));

        return new { editor = "esd", file = container.Name, esds, removedEsds = removed.Take(limit) };
    }

    private static Func<object> CompareMaterial(ProjectEntry project, string file)
    {
        var (editor, bank, _) = McpMaterialTools.RequireMaterialEditor(project);
        var reference = McpMaterialTools.RequireMaterial(bank, file, null);
        var binder = BinderOf(bank, reference);

        editor.Vanilla.EnsureLoading();

        return () =>
        {
            if (!editor.Vanilla.IsReady)
                return null;

            var state = editor.Vanilla.StateOf(binder, reference.File);

            if (state == VanillaState.Unknown)
                return null;

            return new
            {
                editor = "materials",
                file = MaterialBank.ShortNameOf(reference.File.Key),
                binder = binder.Name,
                status = state.ToString().ToLowerInvariant() switch { "same" => "unchanged", var s => s }
            };
        };
    }

    private static Func<object> CompareLua(ProjectEntry project, string file, int limit)
    {
        var editor = McpLuaTools.RequireLuaEditor(project);
        var container = McpLuaTools.RequireContainer(editor, file);
        container.EnsureLoaded();

        return () =>
        {
            var statuses = container.Scripts.Select(s => (s.EntryName, Status: container.ScriptStatus(s), s.IsDirty)).ToList();

            if (container.VanillaStatus != VanillaStatus.Added && statuses.Any(s => s.Status == VanillaStatus.None))
                return null;

            return new
            {
                editor = "lua",
                file = container.Name,
                status = Status(container.VanillaStatus),
                note = "Compares the scripts as last saved; unsaved edits are listed under 'unsaved'.",
                added = statuses.Where(s => s.Status == VanillaStatus.Added).Select(s => s.EntryName).Take(limit),
                modified = statuses.Where(s => s.Status == VanillaStatus.Modified).Select(s => s.EntryName).Take(limit),
                unsaved = statuses.Where(s => s.IsDirty).Select(s => s.EntryName).Take(limit)
            };
        };
    }
    #endregion

    #region Revert
    [McpServerTool(Name = "revert_to_vanilla", Title = "Revert to the game's data", Destructive = true, OpenWorld = false)]
    [Description("Puts an item back as the game has it, as one undoable edit (undo with the undo tool). Editors and " +
                 "what is reverted: params (a whole param, or one row with 'item' = row ID; a row the game doesn't have " +
                 "is left alone), text (one entry with 'item' = ID, or every modified and removed entry of an FMG; " +
                 "entries the game doesn't have are left alone), maps (one object of a loaded map: its changed fields, " +
                 "or a removed object restored), gparams (a whole file), timeacts (an animation with 'item', or with " +
                 "'timeAct' a whole time act), materials (one material). Use compare_vanilla first to see what changes.")]
    public static Task<string> RevertToVanilla(
        [Description("Editor: params, text, maps, gparams, timeacts or materials.")] string editor,
        [Description("The file, as for compare_vanilla.")] string file,
        [Description("The item (row ID, entry ID, object name, animation name). Required for maps.")] string item = null,
        [Description("text only: the FMG (ID or name).")] string fmg = null,
        [Description("timeacts only: revert this whole time act (its name, as compare_vanilla gives it) instead of one animation.")] string timeAct = null,
        CancellationToken cancellationToken = default)
    {
        var name = editor?.Trim().ToLowerInvariant();

        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();

            object result = name switch
            {
                "params" or "param" => RevertParam(project, file, item),
                "text" => RevertText(project, file, fmg, item),
                "maps" or "map" => RevertMap(project, file, item),
                "gparams" or "gparam" => RevertGparam(project, file),
                "timeacts" or "timeact" => RevertTimeAct(project, file, item, timeAct),
                "materials" or "material" => RevertMaterial(project, file),
                "emevd" or "esd" or "lua" or "behaviors" =>
                    throw Error($"Reverting {name} isn't available here yet. The user can revert it in Smithbox's {name} editor."),
                _ => throw Error($"Unknown editor '{editor}'. Use params, text, maps, gparams, timeacts or materials.")
            };

            return ToJson(result);
        }, cancellationToken);
    }

    private static object RevertParam(ProjectEntry project, string file, string item)
    {
        var editor = RequireParamEditor(project);
        var bank = Bank(editor);
        var p = RequireParam(bank, file);
        var paramName = McpParamTools.RequireParamName(bank, p);
        var vanilla = RequireVanillaParam(project, paramName);

        if (string.IsNullOrWhiteSpace(item))
        {
            if (!ResetParamToVanillaAction.CanReset(p, vanilla))
                throw Error($"{paramName} can't be reset: its layout differs from the game's.");

            var reset = ResetParamToVanillaAction.Create(editor, p, vanilla);

            if (!reset.HasChanges)
                return new { reverted = false, message = $"{paramName} is already as the game has it." };

            Execute(editor.ActionManager, reset);

            return new
            {
                reverted = true,
                param = paramName,
                rowsReset = reset.ResetRowCount,
                rowsRemoved = reset.RemovedRowCount,
                rowsRestored = reset.RestoredRowCount
            };
        }

        var id = ParseInt(item, "row ID");
        var row = p.Rows.FirstOrDefault(r => r.ID == id)
                  ?? throw Error($"{paramName} has no row {id}. (Restoring a removed row: revert the whole param, or duplicate_row.)");
        var vrow = vanilla.Rows.FirstOrDefault(r => r.ID == id)
                   ?? throw Error($"The game has no {paramName} row {id}; nothing to revert to.");

        var actions = new List<EditorAction>();
        var fields = new List<string>();

        foreach (var col in p.Columns)
        {
            var vcol = vanilla[col.Def.InternalName];
            if (vcol == null)
                continue;

            object current = row[col].Value;
            object original = vrow[vcol].Value;

            if (!ParamUtils.IsValueDiff(ref current, ref original, current.GetType()))
                continue;

            actions.Add(new PropertiesChangedAction(McpParamTools.CellValueProperty, (object)row[col], original));
            fields.Add(col.Def.InternalName);
        }

        if (actions.Count == 0)
            return new { reverted = false, message = $"{paramName} row {id}'s fields are already as the game has them." };

        Execute(editor.ActionManager, new CompoundAction(actions)
        {
            DisplayName = $"AI edit: revert {paramName} row {id} to vanilla"
        });

        return new { reverted = true, param = paramName, id, fields };
    }

    private static object RevertText(ProjectEntry project, string file, string fmg, string item)
    {
        var editor = RequireTextEditor(project);
        var view = editor.ViewHandler.ActiveView;
        var (entry, container) = RequireTextFile(GetTextBank(project), file);
        var wrapper = RequireFmg(container, fmg);
        var vanillaFmg = FindVanillaFmg(project, container, wrapper)
                         ?? throw Error("The game has no such FMG; nothing to revert to.");

        var vanillaText = new Dictionary<int, string>();
        foreach (var e in vanillaFmg.Entries)
            vanillaText[e.ID] = e.Text;

        var only = string.IsNullOrWhiteSpace(item) ? (int?)null : ParseInt(item, "entry ID");
        var actions = new List<EditorAction>();
        int reverted = 0, restored = 0;

        foreach (var e in wrapper.File.Entries.ToList())
        {
            if (only != null && e.ID != only)
                continue;

            if (vanillaText.TryGetValue(e.ID, out var text) && text != e.Text)
            {
                actions.Add(new ChangeFmgEntryText(view, container, e, text));
                reverted++;
            }
        }

        var present = wrapper.File.Entries.Select(e => e.ID).ToHashSet();

        foreach (var (id, text) in vanillaText)
        {
            if (present.Contains(id) || (only != null && id != only))
                continue;

            var newEntry = new FMG.Entry(wrapper.File, id, text);
            actions.Add(new AddFmgEntry(view, container, newEntry, newEntry, id));
            restored++;
        }

        if (only != null && actions.Count == 0 && !present.Contains(only.Value) && !vanillaText.ContainsKey(only.Value))
            throw Error($"Neither the project nor the game has entry {only}.");

        if (actions.Count == 0)
            return new { reverted = false, message = "Already as the game has it (entries the game doesn't have are left alone)." };

        Execute(view.ActionManager, new FmgGroupedAction(actions));

        return new { reverted = true, file = entry.Path, fmg = wrapper.Name, entriesReverted = reverted, entriesRestored = restored };
    }

    private static object RevertMap(ProjectEntry project, string file, string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw Error("maps reverts one object: give 'item' (its name).");

        var (editor, view) = McpMapTools.RequireMapEditor(project);
        var map = McpMapTools.RequireLoadedMap(project, view, file);
        var compare = editor.VanillaCompare;
        var actionManager = (map.OwnerView ?? view).ViewportActionManager;

        var match = McpMapTools.Entities(map, "all")
            .FirstOrDefault(e => string.Equals(e.Entity.Name, item.Trim(), StringComparison.OrdinalIgnoreCase)).Entity;

        if (match != null)
        {
            var status = compare.GetStatus(match);

            if (status == VanillaStatus.Added)
                throw Error($"The game's map has no '{match.Name}'; there's nothing to revert it to.");

            var diffs = compare.GetDiffs(match).Where(MapVanillaCompare.CanRevert).ToList();
            var action = MapVanillaCompare.BuildRevertAction(match, diffs);

            if (action == null)
                return new { reverted = false, message = $"{match.Name} has no fields that differ from the game's (or none that can be reverted)." };

            actionManager.ExecuteAction(action);
            compare.Invalidate(map);

            return new { reverted = true, map = map.Name, item = match.Name, fields = diffs.Select(d => d.Path) };
        }

        var removed = compare.GetRemoved(map).FirstOrDefault(r => string.Equals(r.Name, item.Trim(), StringComparison.OrdinalIgnoreCase))
                      ?? throw Error($"{map.Name} has no object '{item}', and the game's map doesn't either.");

        var restore = MapVanillaCompare.BuildRestoreAction(map.OwnerView ?? view, map, removed)
                      ?? throw Error($"'{removed.Name}' can't be restored.");

        actionManager.ExecuteAction(restore);
        compare.Invalidate(map);

        return new { reverted = true, restored = true, map = map.Name, item = removed.Name };
    }

    private static object RevertGparam(ProjectEntry project, string file)
    {
        var (_, bank, view) = McpGparamTools.RequireGparamEditor(project);
        var (entry, gparam) = McpGparamTools.RequireFile(bank, file);

        // A fresh copy: the action takes over its groups
        var vanilla = ReadVanillaGparam(project, entry)
                      ?? throw Error($"The game has no {entry.Filename}; nothing to revert to.");

        Execute(view.ActionManager, new ImportGparamAction(project, view, entry, gparam, vanilla));
        view.VanillaCompare?.Invalidate();

        return new { reverted = true, file = entry.Filename };
    }

    private static object RevertTimeAct(ProjectEntry project, string file, string item, string timeAct)
    {
        var (_, bank, view) = McpTimeActTools.RequireTimeActEditor(project);
        var src = McpTimeActTools.RequireSource(bank, file);

        if (!string.IsNullOrWhiteSpace(timeAct))
        {
            var entry = src.TimeActs.FirstOrDefault(t => string.Equals(t.Name, timeAct.Trim(), StringComparison.OrdinalIgnoreCase))
                        ?? throw Error($"{src.Name} has no time act '{timeAct}'. compare_vanilla lists them.");
            entry.Load();

            if (!TimeActRevert.CanRevertTimeAct(src, entry))
                throw Error($"{entry.Name} can't be reverted now: the game has no copy, or it is still being read (try compare_vanilla first).");

            TimeActRevert.RevertTimeAct(view, src, entry);
            return new { reverted = true, file = src.Name, timeAct = entry.Name };
        }

        if (string.IsNullOrWhiteSpace(item))
            throw Error("Give 'item' (an animation) or 'timeAct' (a whole time act).");

        var (animEntry, anim) = McpTimeActTools.RequireAnimation(src, item);

        if (!TimeActRevert.CanRevertAnimation(src, animEntry, anim))
            throw Error($"{item} can't be reverted now: the game has no such animation, or it is still being read (try compare_vanilla first).");

        TimeActRevert.RevertAnimation(view, src, animEntry, anim);
        return new { reverted = true, file = src.Name, item = src.GetAnimationName(animEntry, anim) };
    }

    private static object RevertMaterial(ProjectEntry project, string file)
    {
        var (editor, bank, view) = McpMaterialTools.RequireMaterialEditor(project);
        var reference = McpMaterialTools.RequireMaterial(bank, file, null);
        var binder = BinderOf(bank, reference);

        editor.Vanilla.EnsureLoading();
        if (!editor.Vanilla.IsReady)
            throw Error("The game's materials are still loading. Call compare_vanilla on it first (it waits), then try again.");

        var vanilla = editor.Vanilla.FindVanilla(binder, reference.File.Key)
                      ?? throw Error("The game has no such material; nothing to revert to.");

        if (editor.Vanilla.StateOf(binder, reference.File) == VanillaState.Same)
            return new { reverted = false, message = "Already as the game has it." };

        var material = McpMaterialTools.MaterialOf(reference.File);
        Execute(view.ActionManager, new MatRevertMaterial(reference.File, material, MaterialVanilla.Copy(MaterialVanilla.MaterialOf(vanilla))));

        return new { reverted = true, file = MaterialBank.ShortNameOf(reference.File.Key), binder = binder.Name };
    }
    #endregion

    #region Helpers
    private static void Execute(ActionManager manager, EditorAction action)
    {
        if (manager.ExecuteAction(action) is false)
            throw Error("Smithbox refused the edit (a save may be running). Try again in a moment.");
    }

    private static Param RequireVanillaParam(ProjectEntry project, string paramName)
    {
        var vanilla = project.Handler.ParamData?.VanillaBank?.Params?.GetValueOrDefault(paramName);

        return vanilla ?? throw Error($"The game's {paramName} isn't available (the vanilla params aren't loaded, or the game has no such param).");
    }

    private static FMG FindVanillaFmg(ProjectEntry project, TextContainerWrapper container, TextFmgWrapper wrapper)
    {
        var isDS2 = project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S;
        var vanillaContainer = project.Handler.TextData?.VanillaBank?.Containers
            .Where(e => e.Value != null)
            .Where(e => e.Value.ContainerDisplayCategory == container.ContainerDisplayCategory)
            .Where(e => !isDS2 || e.Value.ContainerDisplaySubCategory == container.ContainerDisplaySubCategory)
            .Where(e => e.Value.FileEntry.Filename == container.FileEntry.Filename)
            .Select(e => e.Value)
            .FirstOrDefault();

        return vanillaContainer?.FmgWrappers?.FirstOrDefault(f => f.ID == wrapper.ID)?.File;
    }

    private static GPARAM ReadVanillaGparam(ProjectEntry project, FileDictionaryEntry entry)
    {
        var vanillaBank = project.Handler.GparamData?.VanillaBank;
        var key = vanillaBank?.Entries.Keys.FirstOrDefault(k =>
            string.Equals(k.Filename, entry.Filename, StringComparison.OrdinalIgnoreCase)
            && string.Equals(k.Extension, entry.Extension, StringComparison.OrdinalIgnoreCase));

        return key != null && vanillaBank.TryReadGraphicsParam(key, out var gparam) ? gparam : null;
    }

    private static EMEVD ReadVanillaEmevd(ProjectEntry project, EmevdFileWrapper wrapper)
    {
        var data = wrapper.EntryName != null
            ? wrapper.Bank.ReadVanillaRegulationEntry(wrapper.EntryName) is { } bytes ? new Memory<byte>(bytes) : (Memory<byte>?)null
            : project.VFS.VanillaFS?.ReadFile(wrapper.Path);

        return data == null ? null : EMEVD.Read(data.Value);
    }

    private static IMaterialBinder BinderOf(MaterialBank bank, MaterialReference reference)
    {
        if (bank.MTDs.TryGetValue(reference.BinderEntry, out var mtd))
            return mtd;

        if (bank.MATBINs.TryGetValue(reference.BinderEntry, out var matbin))
            return matbin;

        throw Error("The material's binder could not be found.");
    }

    private static string Status(VanillaStatus status) => status switch
    {
        VanillaStatus.Added => "added",
        VanillaStatus.Modified => "modified",
        VanillaStatus.Unchanged => "unchanged",
        VanillaStatus.NoVanilla => "noVanilla",
        _ => "unknown"
    };

    private static string TimeActStatus(TimeActVanillaStatus status) => status switch
    {
        TimeActVanillaStatus.Added => "added",
        TimeActVanillaStatus.Modified => "modified",
        TimeActVanillaStatus.Same => "unchanged",
        _ => "unknown"
    };

    private static int ParseInt(string text, string what) =>
        int.TryParse(text?.Trim(), out var v) ? v : throw Error($"'{text}' is not a valid {what}.");

    private static long ParseLong(string text, string what) =>
        long.TryParse(text?.Trim(), out var v) ? v : throw Error($"'{text}' is not a valid {what}.");

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;

    private static string Short(string text) =>
        text == null ? null : text.Length <= 160 ? text : text[..160] + "…";
    #endregion
}
