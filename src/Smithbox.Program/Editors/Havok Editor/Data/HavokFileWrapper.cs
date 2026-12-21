using Havok.Shared;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// A wrapper class that associates a Havok file within a binder
/// with the editing state of that file.
/// </summary>
public class HavokFileWrapper
{
    /// <summary>
    /// The name of this file within its binder
    /// </summary>
    public string Key { get; set; }

    /// <summary>
    /// The file as read by the unified Havok library: its root, and the profile and compendium it is written back
    /// with. Null until the file is loaded.
    /// </summary>
    public Havok.HavokDocument Document { get; set; }

    /// <summary>
    /// The root container of the Havok file, null until the file is loaded
    /// </summary>
    public IRootContainer Root => Document?.Root as IRootContainer;

    /// <summary>
    /// Whether the file has been modified since it was last loaded or saved
    /// </summary>
    public bool IsDirty
    {
        get => Edits.IsDirty;
        set => Edits.Set(value);
    }

    public EditState Edits { get; } = new();

    public HavokFileWrapper(string key)
    {
        Key = key;
    }

    public bool IsLoaded()
    {
        return Root != null;
    }
}
