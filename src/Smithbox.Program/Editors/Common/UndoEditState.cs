#nullable enable
using System.Collections.Generic;

namespace StudioCore.Editors.Common;

/// <summary>
/// Whether a file differs from its saved copy, for editors whose actions report being done and undone: undoing back
/// to the saved state makes it clean again. Every edit leads to a new state, so after a save, an undo followed by
/// another edit is still unsaved (counting edits minus undos would call that clean). A redo can't be told from a new
/// edit, so redoing back to the saved state counts as unsaved.
/// Main thread only.
/// </summary>
public sealed class UndoEditState
{
    private const long NoState = -1;

    // The states an undo returns to, oldest first
    private readonly Stack<long> _undo = new();
    private long _last;
    private long _current;
    private long _saved;

    public bool IsDirty => _current != _saved;

    /// <summary>An action was done or redone</summary>
    public void MarkChanged()
    {
        _undo.Push(_current);
        _current = ++_last;
    }

    /// <summary>An action was undone</summary>
    public void MarkUndone()
    {
        // Undoing past the state it was loaded in leads to one that was never saved
        _current = _undo.Count > 0 ? _undo.Pop() : ++_last;
    }

    /// <summary>Unsaved until the next save, with no edit</summary>
    public void MarkUnsaved() => _saved = NoState;

    /// <summary>Call right before serializing: what to pass to <see cref="EndSave"/> once written</summary>
    public long BeginSave() => _current;

    /// <summary>
    /// The state noted by <see cref="BeginSave"/> is what the file now holds. Edits made since stay unsaved.
    /// </summary>
    public void EndSave(long state) => _saved = state;

    /// <summary>The current state is the saved one</summary>
    public void MarkSaved() => _saved = _current;
}
