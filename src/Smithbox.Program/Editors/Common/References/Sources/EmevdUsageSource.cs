using SoulsFormats;
using StudioCore.Editors.EmevdEditor;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages in event scripts (EMEVD): every instruction arg whose role (the layouts' roles, EmevdRoleLinks.Targets)
/// makes its value this reference, and every Initialize Event arg passed into an event that uses it with such a role
/// (EmevdValueRoles). Args a parameter sets are skipped (their value is the caller's). An entity in a map is looked for
/// in that map's file and the shared (common) files; an entity with no map in every file. Files not read yet are read
/// by the scan (EmevdFileWrapper.EnsureLoaded is locked); the events are read as the editor has them, unsaved edits
/// included.
/// </summary>
public sealed class EmevdUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_SCR_Source_Emevd");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        var data = project.Handler.EmevdData;
        if (data?.PrimaryBank == null || data.Catalog == null)
            return false;

        return t.Kind is RefKind.Entity or RefKind.EventFlag or RefKind.ParamRow or RefKind.Text or RefKind.Map or RefKind.Cutscene;
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var data = project.Handler.EmevdData;
        var bank = data.PrimaryBank;
        var catalog = data.Catalog;

        // An entity of a map: that map's file and the files with no map (common, common_func...)
        var files = bank.Files.ToList();
        if (t.Kind == RefKind.Entity && t.Sub != null)
            files = files.Where(f => EmevdRoleLinks.MapOf(f) is not { } map || map == t.Sub).ToList();

        var source = Name;

        return (token, found) =>
        {
            (object File, EMEVD.Event Event) Resolve(object from, long id)
            {
                var (file, ev) = bank.ResolveEvent(from as EmevdFileWrapper, id);
                return (file, ev);
            }

            foreach (var file in files)
            {
                token.ThrowIfCancellationRequested();
                if (!file.EnsureLoaded())
                    continue;

                List<EMEVD.Event> events;
                try
                {
                    events = file.Emevd.Events.ToList();
                }
                catch (InvalidOperationException)
                {
                    // Edited while copied: read it once more
                    try
                    {
                        events = file.Emevd.Events.ToList();
                    }
                    catch (InvalidOperationException)
                    {
                        continue;
                    }
                }

                foreach (var ev in events)
                {
                    token.ThrowIfCancellationRequested();

                    var script = EmevdScript.Build(catalog, ev);
                    foreach (var line in script.Lines)
                    {
                        if (!line.Decoded.Fits)
                            continue;

                        foreach (var arg in line.Decoded.Args)
                        {
                            if (arg.Def == null || line.Params.ContainsKey(arg.Offset))
                                continue;

                            foreach (var use in EmevdValueRoles.Uses(catalog, file, line, arg, Resolve))
                            {
                                var value = use.Path.Count == 0 ? EmevdRoleLinks.ValueOf(arg) : EmevdValueRoles.ValueAt(use, arg.Int);
                                if (!EmevdRoleLinks.Targets(use.Line, use.Arg, value, file).Any(x => Matches(x, t)))
                                    continue;

                                var fileName = file.Name;
                                var eventId = ev.ID;
                                var index = line.Index;
                                var detail = use.Path.Count == 0
                                    ? LOC.Get("REF_SCR_Usage_Emevd_Detail", line.Name, EmevdFormat.ArgName(arg))
                                    : LOC.Get("REF_SCR_Usage_Emevd_Detail_Passed", line.Name, EmevdFormat.ArgName(arg),
                                        use.Path[^1].Event.ID, use.Line.Name, EmevdFormat.ArgName(use.Arg));
                                found(new RefUsage(source, LOC.Get("REF_SCR_Usage_Emevd_Location", fileName, eventId, index), detail,
                                    () => RefNav.Send("emevd", "select", fileName, RefNav.N(eventId), RefNav.N(index))));
                                break;
                            }
                        }
                    }
                }
            }
        };
    }

    /// <summary>A reference an arg holds is the one searched for (an entity's map was settled by the file list)</summary>
    private static bool Matches(RefTarget found, RefTarget t)
    {
        if (found.Kind != t.Kind)
            return false;

        return t.Kind switch
        {
            RefKind.Entity or RefKind.EventFlag or RefKind.Cutscene => found.Id == t.Id,
            RefKind.ParamRow => found.Id == t.Id && found.Sub == t.Sub,
            RefKind.Text => found.Id == t.Id && string.Equals(found.Sub, t.Sub, StringComparison.OrdinalIgnoreCase),
            RefKind.Map => found.Sub == t.Sub,
            _ => false,
        };
    }
}
