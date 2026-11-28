using StudioCore.Editors.Common;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// One file's part of an EMEVD Merge (Claude/Documentation/EMEVD Merge Plan.md §7): swaps in what
/// <see cref="EmevdMerge.Prepare"/> worked out, and back on undo. The file counts one edit either way.
/// </summary>
public class EmevdMergeAction : EditorAction
{
    private readonly EmevdFileWrapper File;
    private readonly EmevdMergeFileChange Change;

    public EmevdMergeAction(EmevdFileWrapper file, EmevdMergeFileChange change)
    {
        File = file;
        Change = change;
    }

    public override ActionEvent Execute()
    {
        Change.Do();
        File.MarkChanged();
        return ActionEvent.NoEvent;
    }

    public override ActionEvent Undo()
    {
        Change.Undo();
        File.MarkUndone();
        return ActionEvent.NoEvent;
    }
}
