using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages of a GPARAM file by cutscenes: a cutscene's bank 0 GPARAM parameters read the file with its own name
/// (sAA_BB_CCCC.gparam for sAA_BB_CCCC, see CutsceneParameterLinks.GparamFileFor), so the cutscene of the same name
/// uses it. A map's GPARAM (mAA_BB_0000, bank 1) is not listed: which cutscenes use bank 1 is only known by reading
/// each cutscene's parameters. Cheap: compares the names of the Cutscene Editor's file list.
/// </summary>
public sealed class GparamUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_DAT_Source_Cutscenes");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        return t.Kind == RefKind.Gparam
            && !string.IsNullOrEmpty(t.Sub)
            && t.Sub.StartsWith('s')
            && project.Handler.CutsceneData?.Files != null;
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var files = project.Handler.CutsceneData?.Files;
        if (files == null)
            return null;

        foreach (var file in files.ToList())
        {
            var name = file?.Name;
            if (name == null || !name.Equals(t.Sub, StringComparison.OrdinalIgnoreCase))
                continue;

            report(new RefUsage(Name, LOC.Get("REF_DAT_Usage_Cutscene", name), LOC.Get("REF_DAT_Usage_Gparam_Own"),
                () => RefNav.Send("cutscene", "select", name)));
        }

        return null;
    }
}
