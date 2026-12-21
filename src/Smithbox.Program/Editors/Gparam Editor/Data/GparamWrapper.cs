using SoulsFormats;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.GparamEditor;

/// <summary>
/// A wrapper class that associates a GPARAM file entry with its loaded GPARAM object
/// and the editing state of that object.
/// </summary>
public class GparamWrapper
{
    public FileDictionaryEntry FileEntry { get; set; }

    /// <summary>
    /// The loaded GPARAM object. This is null until the file has been loaded.
    /// </summary>
    public GPARAM Gparam { get; set; }

    /// <summary>
    /// Whether the GPARAM has been modified since it was last loaded or saved
    /// </summary>
    public bool IsDirty
    {
        get => Edits.IsDirty;
        set => Edits.Set(value);
    }

    /// <summary>The state behind <see cref="IsDirty"/>, for a save to clear only what it wrote</summary>
    public readonly EditState Edits = new();

    public GparamWrapper(FileDictionaryEntry fileEntry)
    {
        FileEntry = fileEntry;
        Gparam = null;
        IsDirty = false;
    }

    /// <summary>
    /// Whether the GPARAM object has been loaded for this file
    /// </summary>
    public bool IsLoaded()
    {
        return Gparam != null;
    }
}
