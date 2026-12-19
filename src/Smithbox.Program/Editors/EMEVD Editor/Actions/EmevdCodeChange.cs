using SoulsFormats;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// A Code window apply (EmevdCode.Read): the file's event list replaced by the script's (kept, edited and new events
/// in script order), and each kept event that changed given its new ID, rest behaviour, instructions and parameters.
/// Lists are replaced, never changed in place, so undo puts the old ones back exactly. AfterExecute runs after every
/// execute (the view sets the script's comments there), AfterUndo after every undo.
/// </summary>
public class EmevdCodeChange : EditorAction
{
    private readonly EmevdFileWrapper File;
    private readonly List<EMEVD.Event> OldEvents;
    private readonly List<EMEVD.Event> NewEvents;
    private readonly List<(EmevdEventContent Old, EmevdEventContent New)> Changes;

    public Action AfterExecute;
    public Action AfterUndo;

    public EmevdCodeChange(EmevdFileWrapper file, EmevdCodeResult result)
    {
        File = file;
        OldEvents = file.Emevd.Events;
        NewEvents = result.Events;
        Changes = result.Changes;
    }

    public override ActionEvent Execute()
    {
        File.Emevd.Events = NewEvents;
        foreach (var (_, now) in Changes)
            now.Apply();

        File.MarkChanged();
        AfterExecute?.Invoke();
        return ActionEvent.NoEvent;
    }

    public override ActionEvent Undo()
    {
        File.Emevd.Events = OldEvents;
        foreach (var (old, _) in Changes)
            old.Apply();

        File.MarkUndone();
        AfterUndo?.Invoke();
        return ActionEvent.NoEvent;
    }
}
