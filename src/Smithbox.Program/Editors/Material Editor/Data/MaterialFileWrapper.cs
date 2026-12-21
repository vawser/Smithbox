using SoulsFormats;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.MaterialEditor;

/// <summary>
/// A wrapper class that associates a material file within a binder
/// with the editing state of that file.
/// </summary>
public abstract class MaterialFileWrapper
{
    /// <summary>
    /// The name of this file within its binder
    /// </summary>
    public string Key { get; set; }

    /// <summary>
    /// Undoing back to the loaded or saved state is clean
    /// </summary>
    public UndoEditState Edits { get; } = new();

    /// <summary>
    /// Whether the material has been modified since it was last loaded or saved.
    /// Setting it true marks it modified with no edit; setting it false marks the current state as saved.
    /// </summary>
    public bool IsDirty
    {
        get => Edits.IsDirty;
        set
        {
            if (value)
                Edits.MarkUnsaved();
            else
                Edits.MarkSaved();
        }
    }

    /// <summary>
    /// Called by an action when it is done or redone
    /// </summary>
    public void MarkChanged()
    {
        Edits.MarkChanged();
        Revision++;
        MaterialPreview.Queue(Key);
    }

    /// <summary>
    /// Called by an action when it is undone
    /// </summary>
    public void MarkUndone()
    {
        Edits.MarkUndone();
        Revision++;
        MaterialPreview.Queue(Key);
    }

    /// <summary>
    /// Counts every edit and undo, for caches of what's worked out from the file (the vanilla compare)
    /// </summary>
    public int Revision { get; private set; }

    protected MaterialFileWrapper(string key)
    {
        Key = key;
    }
}

public class MTDFileWrapper : MaterialFileWrapper
{
    public MTD MTD { get; set; }

    public MTDFileWrapper(string key, MTD mtd) : base(key)
    {
        MTD = mtd;
    }
}

public class MATBINFileWrapper : MaterialFileWrapper
{
    public MATBIN MATBIN { get; set; }

    public MATBINFileWrapper(string key, MATBIN matbin) : base(key)
    {
        MATBIN = matbin;
    }
}
