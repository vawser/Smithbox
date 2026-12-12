using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.Common;

public class CompoundAction : EditorAction
{
    private readonly List<EditorAction> Actions;

    private Action<bool> PostExecutionAction;

    public CompoundAction(List<EditorAction> actions)
    {
        Actions = actions;
    }

    public bool HasActions => Actions.Any();

    /// <summary>
    /// True if every child action is a <typeparamref name="T"/> (nested compound actions are checked too)
    /// </summary>
    public bool ContainsOnly<T>() where T : EditorAction
    {
        return Actions.All(a => a == null || a is T || (a is CompoundAction c && c.ContainsOnly<T>()));
    }

    public void SetPostExecutionAction(Action<bool> action)
    {
        PostExecutionAction = action;
    }

    public override ActionEvent Execute()
    {
        var evt = ActionEvent.NoEvent;
        for (var i = 0; i < Actions.Count; i++)
        {
            EditorAction act = Actions[i];
            if (act == null)
                continue;

            try
            {
                evt |= act.Execute();
            }
            catch
            {
                // The steps already run are undone (last first), so a failed compound leaves the data as it was
                // rather than half-changed with no undo step for it
                RollBack(i - 1, a => a.Undo());
                throw;
            }
        }

        if (PostExecutionAction != null)
        {
            PostExecutionAction.Invoke(false);
        }

        return evt;
    }

    public override ActionEvent Undo()
    {
        var evt = ActionEvent.NoEvent;
        for (var i = Actions.Count - 1; i >= 0; i--)
        {
            EditorAction act = Actions[i];
            if (act == null)
                continue;

            try
            {
                evt |= act.Undo();
            }
            catch
            {
                // The steps already undone are run again (first first), so the compound stays fully done and
                // remains a valid undo step
                for (var j = i + 1; j < Actions.Count; j++)
                {
                    try { Actions[j]?.Execute(); }
                    catch { /* best effort: the original exception is reported */ }
                }

                throw;
            }
        }

        if (PostExecutionAction != null)
        {
            PostExecutionAction.Invoke(true);
        }

        return evt;
    }

    /// <summary>Undoes the steps from <paramref name="last"/> down to the first, ignoring their own failures</summary>
    private void RollBack(int last, Func<EditorAction, ActionEvent> undo)
    {
        for (var j = last; j >= 0; j--)
        {
            try
            {
                if (Actions[j] != null)
                    undo(Actions[j]);
            }
            catch
            {
                // Best effort: the original exception is the one reported
            }
        }
    }
}


