using StudioCore.Editors.MaterialEditor;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages of a material by models: the Material Editor's Used By scan (<see cref="MaterialUsage"/>), which reads the
/// material table of every FLVER in the model containers and caches it in the project folder. Only once a scan has
/// run (the Used By tool starts one); models are read as saved, so unsaved Model Editor changes aren't seen, and the
/// list may be out of date when model files changed after the scan. Cheap: a dictionary lookup.
/// </summary>
public sealed class MaterialUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_DAT_Source_Models");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        return t.Kind == RefKind.Material
            && !string.IsNullOrEmpty(t.Sub)
            && project.Handler.MaterialEditor?.Usage is { HasScan: true };
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var usage = project.Handler.MaterialEditor?.Usage;
        if (usage == null)
            return null;

        var shortName = MaterialBank.ShortNameOf(t.Sub);
        var stale = usage.IsStale;

        foreach (var use in usage.UsesOf(shortName).ToList())
        {
            var container = use.ContainerName;
            var kind = use.Kind;
            var location = LOC.Get("REF_DAT_Usage_Model", kind, container);
            var detail = use.Flver == use.ContainerName ? "" : use.Flver;
            if (stale)
                detail = string.IsNullOrEmpty(detail) ? LOC.Get("REF_DAT_Usage_Model_Stale") : $"{detail} · {LOC.Get("REF_DAT_Usage_Model_Stale")}";

            report(new RefUsage(Name, location, detail, () =>
            {
                if (string.IsNullOrEmpty(kind))
                    RefNav.Send("model", "load", container);
                else
                    RefNav.Send("model", "load", container, kind);
            }));
        }

        return null;
    }
}
