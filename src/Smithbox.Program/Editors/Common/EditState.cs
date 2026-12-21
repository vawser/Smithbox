#nullable enable
namespace StudioCore.Editors.Common;

/// <summary>
/// Whether a file has unsaved edits, with a version that goes up on every edit. A save that runs in the background
/// notes the version before it serializes the file and clears the state only if the version hasn't moved, so an edit
/// made while the save runs stays unsaved. (Params have their own: ParamDirtyTracker.)
/// </summary>
public sealed class EditState
{
    private readonly object _lock = new();
    private bool _isDirty;
    private long _version;
    private int _saves;

    public bool IsDirty
    {
        get
        {
            lock (_lock)
                return _isDirty;
        }
    }

    /// <summary>
    /// Goes up each time a save starts serializing the file, so a caller that changes it for a moment (a live
    /// preview) can tell whether a save may have written that change
    /// </summary>
    public int SavesStarted
    {
        get
        {
            lock (_lock)
                return _saves;
        }
    }

    /// <summary>Call right before serializing: the version to pass to <see cref="ClearIfUnchanged"/> once written</summary>
    public long BeginSave()
    {
        lock (_lock)
        {
            _saves++;
            return _version;
        }
    }

    public void Set(bool dirty)
    {
        lock (_lock)
        {
            _isDirty = dirty;

            if (dirty)
                _version++;
        }
    }

    /// <summary>
    /// Clears the state once a save has written the file as it was at <paramref name="version"/> (from
    /// <see cref="BeginSave"/>). Returns false, and leaves it unsaved, if it was edited since.
    /// </summary>
    public bool ClearIfUnchanged(long version)
    {
        lock (_lock)
        {
            if (_version != version)
                return false;

            _isDirty = false;
            return true;
        }
    }
}
