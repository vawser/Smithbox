using StudioCore.Editors.Common;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// The FMG name a reference to a Text Editor entry uses (<see cref="RefTarget.Text"/>): the name param metadata
/// (FmgRef) and the script layouts give, which <see cref="TextFinder.GetTextResult"/> resolves. That is the FMG's
/// internal name without its DLC suffix (Title_Goods for Title_Goods_DLC2; the finder matches by "contains"), and in
/// DS2, which has no BND IDs, the container's file name.
/// </summary>
public static class TextRefNames
{
    private static readonly Regex DlcSuffix = new(@"_DLC\d*$", RegexOptions.Compiled);

    /// <summary>The reference name of an FMG, or null when it has none (e.g. the DES sample FMGs)</summary>
    public static string FmgRefName(ProjectEntry project, TextContainerWrapper container, TextFmgWrapper fmg)
    {
        if (project?.Profile == null || container == null || fmg == null)
            return null;

        if (project.Profile.Ds2Layout)
            return container.FileEntry?.Filename;

        var internalName = TextUtils.GetFmgInternalName(project, container, fmg.ID, fmg.Name);
        if (string.IsNullOrEmpty(internalName))
            return null;

        return DlcSuffix.Replace(internalName, "");
    }

    /// <summary>The reference to an entry of an FMG, or none when the FMG has no reference name</summary>
    public static RefTarget Target(ProjectEntry project, TextContainerWrapper container, TextFmgWrapper fmg, long entryId)
    {
        var name = FmgRefName(project, container, fmg);
        return name == null ? default : RefTarget.Text(name, entryId);
    }
}
