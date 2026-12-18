namespace StudioCore.Interface.CodeEditor;

public enum CodeEditKind
{
    Other,
    Typing,
    Backspace,
    Delete,
    Paste,
    Cut,
    Indent,
    Outdent,
    Comment,
    DuplicateLines,
    DeleteLines,
    Replace
}

/// <summary>
/// One primitive change: at <see cref="Start"/>, <see cref="Removed"/> was replaced by <see cref="Inserted"/>.
/// Both use "\n" line breaks. Positions are those of the document as it was when the edit was applied.
/// </summary>
public sealed record CodeEdit(CodePosition Start, string Removed, string Inserted)
{
    public CodePosition RemovedEnd => CodeText.EndOf(Start, Removed);

    public CodePosition InsertedEnd => CodeText.EndOf(Start, Inserted);
}

/// <summary>
/// One undo step: the edits of one command (one per cursor, or several for line commands), applied in order, with the
/// cursors before and after so undo and redo put the caret back where the user left it.
/// </summary>
public sealed class CodeUndoGroup
{
    public CodeEditKind Kind { get; }
    public List<CodeEdit> Edits { get; } = new();
    public CodeCursor[] Before { get; }
    public int PrimaryBefore { get; }
    public CodeCursor[] After { get; set; }
    public int PrimaryAfter { get; set; }

    /// <summary>
    /// When the last edit was added (ms, from the editor's clock).
    /// </summary>
    public long Time { get; set; }

    /// <summary>
    /// No further edits merge into this step (set when the caret is moved, the editor loses focus, and so on).
    /// </summary>
    public bool Sealed { get; set; }

    public CodeUndoGroup(CodeEditKind kind, CodeCursor[] before, int primaryBefore)
    {
        Kind = kind;
        Before = before;
        PrimaryBefore = primaryBefore;
    }
}

/// <summary>
/// Undo and redo history of a code editor. Consecutive typing, backspaces or deletes merge into one step while the
/// caret has not been moved in between, less than <see cref="MergeWindowMs"/> has passed, and (for typing) no new word
/// has been started after whitespace. So "local x = 1" typed in one go undoes as "local ", "x ", "= ", "1".
/// </summary>
public sealed class CodeUndoStack
{
    private readonly List<CodeUndoGroup> UndoList = new();
    private readonly List<CodeUndoGroup> RedoList = new();

    /// <summary>
    /// The most steps kept; the oldest are dropped past this.
    /// </summary>
    public int Capacity { get; set; } = 10000;

    public long MergeWindowMs { get; set; } = 1500;

    public bool CanUndo => UndoList.Count > 0;
    public bool CanRedo => RedoList.Count > 0;
    public int UndoCount => UndoList.Count;
    public int RedoCount => RedoList.Count;

    public void Clear()
    {
        UndoList.Clear();
        RedoList.Clear();
    }

    /// <summary>
    /// Stops the latest step from taking in further edits.
    /// </summary>
    public void Seal()
    {
        if (UndoList.Count > 0)
            UndoList[^1].Sealed = true;
    }

    /// <summary>
    /// Records a finished command: merged into the latest step when allowed, otherwise added as a new step.
    /// Clears the redo history.
    /// </summary>
    public void Push(CodeUndoGroup group, long now)
    {
        if (RedoList.Count == 0 && UndoList.Count > 0 && CanMerge(UndoList[^1], group, now))
        {
            var top = UndoList[^1];
            top.Edits.AddRange(group.Edits);
            top.After = group.After;
            top.PrimaryAfter = group.PrimaryAfter;
            top.Time = now;
            return;
        }

        RedoList.Clear();
        Seal();
        group.Time = now;
        UndoList.Add(group);
        if (UndoList.Count > Capacity)
            UndoList.RemoveRange(0, UndoList.Count - Capacity);
    }

    public CodeUndoGroup PopUndo()
    {
        if (UndoList.Count == 0)
            return null;

        var group = UndoList[^1];
        UndoList.RemoveAt(UndoList.Count - 1);
        group.Sealed = true;
        RedoList.Add(group);
        return group;
    }

    public CodeUndoGroup PopRedo()
    {
        if (RedoList.Count == 0)
            return null;

        var group = RedoList[^1];
        RedoList.RemoveAt(RedoList.Count - 1);
        group.Sealed = true;
        UndoList.Add(group);
        return group;
    }

    private bool CanMerge(CodeUndoGroup top, CodeUndoGroup next, long now)
    {
        if (top.Sealed || top.Kind != next.Kind)
            return false;
        if (next.Kind != CodeEditKind.Typing && next.Kind != CodeEditKind.Backspace && next.Kind != CodeEditKind.Delete)
            return false;
        if (now - top.Time > MergeWindowMs)
            return false;
        if (!SameCursors(top.After, next.Before))
            return false;

        if (next.Kind == CodeEditKind.Typing && top.Edits.Count > 0 && next.Edits.Count > 0)
        {
            // A word typed after whitespace starts a new step
            var last = top.Edits[^1].Inserted;
            var first = next.Edits[0].Inserted;
            if (last.Length > 0 && char.IsWhiteSpace(last[^1]) && first.Length > 0 && !char.IsWhiteSpace(first[0]))
                return false;
        }

        return true;
    }

    private static bool SameCursors(CodeCursor[] a, CodeCursor[] b)
    {
        if (a == null || b == null || a.Length != b.Length)
            return false;
        for (var i = 0; i < a.Length; i++)
        {
            if (!a[i].SamePlace(b[i]))
                return false;
        }
        return true;
    }
}
