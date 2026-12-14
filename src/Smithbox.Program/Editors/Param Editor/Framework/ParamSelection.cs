using Andre.Formats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.ParamEditor;

public class ParamSelection
{
    public ParamEditorScreen Editor;
    public ProjectEntry Project;

    private static string _globalRowSearchString = "";
    private static string _globalPropSearchString = "";
    private readonly Dictionary<string, ParamSelectionState> _paramStates = new();

    private readonly List<(string, Param.Row)> pastStack = new();
    private string _activeParam;

    public string ActiveStayParam;

    public ParamSelection(ParamEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;
    }

    private void PushHistory(string newParam, Param.Row newRow)
    {
        if (pastStack.Count > 0)
        {
            (string, Param.Row) prev = pastStack[pastStack.Count - 1];

            if (prev.Item1 == newParam && prev.Item2 == null)
            {
                pastStack[pastStack.Count - 1] = (prev.Item1, newRow);
            }

            prev = pastStack[pastStack.Count - 1];

            if (prev.Item1 == newParam && prev.Item2 == newRow)
            {
                return;
            }
        }

        if (_activeParam != null)
        {
            pastStack.Add((_activeParam, _paramStates[_activeParam].activeRow));
        }

        if (pastStack.Count >= 6)
        {
            pastStack.RemoveAt(0);
        }
    }

    public void PopHistory()
    {
        if (pastStack.Count > 0)
        {
            (string, Param.Row) past = pastStack[pastStack.Count - 1];
            pastStack.RemoveAt(pastStack.Count - 1);

            if (past.Item2 == null && pastStack.Count > 0)
            {
                past = pastStack[pastStack.Count - 1];
                pastStack.RemoveAt(pastStack.Count - 1);
            }

            SetActiveParam(past.Item1, true);
            SetActiveRow(past.Item2, true, true);
        }
    }

    public bool HasHistory()
    {
        return pastStack.Count > 0;
    }

    public bool ActiveParamExists()
    {
        return _activeParam != null;
    }

    public string GetActiveParam()
    {
        return _activeParam;
    }

    public void SetActiveParam(string param, bool isHistory = false)
    {
        if (!isHistory)
        {
            PushHistory(param, null);
        }

        _activeParam = param;

        if (!_paramStates.ContainsKey(_activeParam))
        {
            _paramStates.Add(_activeParam, new ParamSelectionState());
        }
    }

    public ref string GetCurrentRowSearchString()
    {
        if (_activeParam == null)
        {
            return ref _globalRowSearchString;
        }

        return ref _paramStates[_activeParam].currentRowSearchString;
    }

    public ref string GetCurrentPropSearchString()
    {
        if (_activeParam == null)
        {
            return ref _globalPropSearchString;
        }

        return ref _paramStates[_activeParam].currentPropSearchString;
    }

    public void SetCurrentRowSearchString(string s)
    {
        if (_activeParam == null)
        {
            return;
        }

        _paramStates[_activeParam].currentRowSearchString = s;
        _paramStates[_activeParam].selectionCacheDirty = true;
    }

    public void SetCurrentPropSearchString(string s)
    {
        if (_activeParam == null)
        {
            return;
        }

        _paramStates[_activeParam].currentPropSearchString = s;
    }

    public bool RowSelectionExists()
    {
        return _activeParam != null && _paramStates[_activeParam].GetRows().Count > 0;
    }

    public Param.Row GetActiveRow()
    {
        if (_activeParam == null)
        {
            return null;
        }

        return _paramStates[_activeParam].activeRow;
    }

    public Param.Row GetCompareRow()
    {
        if (_activeParam == null)
        {
            return null;
        }

        return _paramStates[_activeParam].compareRow;
    }

    public Param.Column GetCompareCol()
    {
        if (_activeParam == null)
        {
            return null;
        }

        return _paramStates[_activeParam].compareCol;
    }

    public void SetActiveRow(Param.Row row, bool clearSelection, bool isHistory = false)
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];

            if (s.activeRow != null)
            {
                Editor.Project.Handler.ParamData.PrimaryBank.RefreshParamRowDiffs(Editor, s.activeRow, _activeParam);
            }

            if (!isHistory)
            {
                PushHistory(_activeParam, s.activeRow);
            }

            s.activeRow = row;
            s.ClearRows();

            // A null row means "no active row": never put null into the selection, or every
            // selection-based operation (copy, duplicate, delete) would act on it
            if (row != null)
                s.AddRow(row);

            if (s.activeRow != null)
                Editor.Project.Handler.ParamData.PrimaryBank.RefreshParamRowDiffs(Editor, s.activeRow, _activeParam);

            s.selectionCacheDirty = true;

            // WIP: add icon clear for future icon support here
        }
    }

    public bool IsDirty()
    {
        ParamSelectionState s = _paramStates[_activeParam];

        return s.selectionCacheDirty;
    }

    public void SetCompareRow(Param.Row row)
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];
            s.compareRow = row;
        }
    }
    public void ClearCompareRow()
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];
            s.compareRow = null;
        }
    }

    public void SetCompareCol(Param.Column col)
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];
            s.compareCol = col;
        }
    }
    public void ClearCompareCol()
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];
            s.compareCol = null;
        }
    }

    public void ToggleRowInSelection(Param.Row row)
    {
        if (_activeParam != null && row != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];

            if (!s.RemoveRow(row))
            {
                s.AddRow(row);
            }

            s.selectionCacheDirty = true;
        }
        //Do not perform vanilla diff here, will be very slow when making large selections
    }

    public void ClearRowSelection()
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];

            s.ClearRows();
            s.selectionCacheDirty = true;
        }
    }

    public void AddRowToSelection(Param.Row row)
    {
        if (_activeParam != null && row != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];

            if (s.AddRow(row))
            {
                s.selectionCacheDirty = true;
            }
        }
        //Do not perform vanilla diff here, will be very slow when making large selections
    }

    public void RemoveRowFromSelection(Param.Row row)
    {
        if (_activeParam != null)
        {
            _paramStates[_activeParam].RemoveRow(row);
            _paramStates[_activeParam].selectionCacheDirty = true;
        }
    }

    public void RemoveRowFromAllSelections(Param.Row row)
    {
        foreach (ParamSelectionState state in _paramStates.Values)
        {
            state.RemoveRow(row);

            if (state.activeRow == row)
            {
                state.activeRow = null;
            }

            state.selectionCacheDirty = true;
        }
    }

    /// <summary>
    /// Points every selection, active row and compare row that holds <paramref name="oldRow"/> at
    /// <paramref name="newRow"/> instead. Used when an action swaps a row object for another (replace-mode paste or
    /// import), so the views keep showing and editing the row that is actually in the param.
    /// </summary>
    public void ReplaceRowInAllSelections(Param.Row oldRow, Param.Row newRow)
    {
        if (oldRow == null || newRow == null || oldRow == newRow)
            return;

        foreach (ParamSelectionState state in _paramStates.Values)
        {
            if (state.ReplaceRow(oldRow, newRow))
            {
                state.selectionCacheDirty = true;
            }

            if (state.activeRow == oldRow)
            {
                state.activeRow = newRow;
            }

            if (state.compareRow == oldRow)
            {
                state.compareRow = newRow;
            }
        }
    }

    public List<Param.Row> GetSelectedRows()
    {
        if (_activeParam == null)
        {
            return null;
        }

        return _paramStates[_activeParam].GetRows();
    }

    public bool[] GetSelectionCache(List<Param.Row> rows, string cacheVer)
    {
        if (_activeParam == null)
        {
            return null;
        }

        ParamSelectionState s = _paramStates[_activeParam];
        // We maintain this flag as clearing the cache properly is slow for the number of times we modify selection
        if (s.selectionCacheDirty)
        {
            CacheBank.RemoveCache(Editor, s);
        }

        return CacheBank.GetCached(Editor, s, "selectionCache" + cacheVer, () =>
        {
            s.selectionCacheDirty = false;
            // A set lookup per row: List.Contains here made a large selection cost rows x selected
            HashSet<Param.Row> selected = s.GetRowSet();
            return rows.Select(x => selected.Contains(x)).ToArray();
        });
    }

    public void CleanSelectedRows()
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];
            s.ClearRows();
            if (s.activeRow != null)
            {
                s.AddRow(s.activeRow);
            }

            s.selectionCacheDirty = true;
        }
    }

    public void CleanAllSelectionState()
    {
        foreach (ParamSelectionState s in _paramStates.Values)
        {
            s.selectionCacheDirty = true;
        }

        _activeParam = null;
        _paramStates.Clear();
    }

    public void SortSelection()
    {
        if (_activeParam != null)
        {
            ParamSelectionState s = _paramStates[_activeParam];
            Param p = Editor.Project.Handler.ParamData.PrimaryBank.Params[_activeParam];
            // Index the param once: IndexOfRow is a linear search, so calling it from the comparer made sorting a large
            // selection quadratic in the param size. A row that isn't in the param still throws, as IndexOfRow did.
            var indices = new Dictionary<Param.Row, int>(p.Rows.Count);
            for (var i = 0; i < p.Rows.Count; i++)
            {
                indices[p.Rows[i]] = i;
            }

            int IndexOf(Param.Row r) => r != null && indices.TryGetValue(r, out var i) ? i : p.IndexOfRow(r);

            s.GetRows().Sort((a, b) => IndexOf(a) - IndexOf(b));
        }
    }
}

internal class ParamSelectionState
{
    internal Param.Row activeRow;
    internal Param.Column compareCol;
    internal Param.Row compareRow;
    internal string currentPropSearchString = "";
    internal string currentRowSearchString = "";
    internal bool selectionCacheDirty = true;

    // The selection in order, with a set of the same rows beside it for lookups: List.Contains made Ctrl+A,
    // Shift ranges and the selection cache quadratic on large params. Change the selection only through the methods
    // below, so the two stay the same.
    private readonly List<Param.Row> selectionRows = new();
    private readonly HashSet<Param.Row> selectionSet = new();

    /// <summary>
    /// The selected rows, in selection order. Callers read it; GetRowSet rebuilds the set if one changed it anyway.
    /// </summary>
    internal List<Param.Row> GetRows() => selectionRows;

    internal HashSet<Param.Row> GetRowSet()
    {
        SyncSet();
        return selectionSet;
    }

    internal bool AddRow(Param.Row row)
    {
        SyncSet();
        if (!selectionSet.Add(row))
            return false;

        selectionRows.Add(row);
        return true;
    }

    internal bool RemoveRow(Param.Row row)
    {
        SyncSet();
        if (!selectionSet.Remove(row))
            return false;

        selectionRows.Remove(row);
        return true;
    }

    internal void ClearRows()
    {
        selectionRows.Clear();
        selectionSet.Clear();
    }

    /// <summary>
    /// Puts <paramref name="newRow"/> where <paramref name="oldRow"/> was, or just drops oldRow if newRow is already
    /// selected. False if oldRow wasn't selected.
    /// </summary>
    internal bool ReplaceRow(Param.Row oldRow, Param.Row newRow)
    {
        SyncSet();
        var index = selectionRows.IndexOf(oldRow);
        if (index < 0)
            return false;

        selectionSet.Remove(oldRow);
        if (selectionSet.Add(newRow))
        {
            selectionRows[index] = newRow;
        }
        else
        {
            selectionRows.RemoveAt(index);
        }

        return true;
    }

    // GetRows hands out the list itself, so a caller could add or remove rows behind the set's back. A count
    // mismatch catches that (the list never holds duplicates); sorting the list in place leaves the set valid.
    private void SyncSet()
    {
        if (selectionSet.Count == selectionRows.Count)
            return;

        selectionSet.Clear();
        selectionSet.UnionWith(selectionRows);

        if (selectionSet.Count != selectionRows.Count)
        {
            // Duplicates came in from outside: keep the first of each, as AddRow would have
            var seen = new HashSet<Param.Row>();
            selectionRows.RemoveAll(r => !seen.Add(r));
        }
    }
}
