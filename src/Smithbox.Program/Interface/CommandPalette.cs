using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;

namespace StudioCore.Application;

/// <summary>
/// Quick open (Ctrl+P, UI Flexibility Plan.md §1, item 3): one search box over the editors, params, param rows,
/// maps and FMG entries of the selected project; picking a result goes there through the usual editor commands, so
/// Back returns from it. Rows and text are searched a few milliseconds a frame, so a large project doesn't stall.
/// </summary>
public static class CommandPalette
{
    private const int MaxResults = 200;

    /// <summary>Time a frame may spend searching rows and text</summary>
    private const double FrameBudgetSeconds = 0.003;

    /// <summary>Rows and text are searched once the query has this many characters</summary>
    private const int MinDeepQuery = 2;

    private sealed record Result(string Kind, string Text, string Detail, Action Run);

    private static bool _open;
    private static bool _focusInput;
    private static string _query = "";
    private static string _searchedQuery;
    private static ProjectEntry _searchedProject;
    private static readonly List<Result> _results = new();
    private static IEnumerator<Result> _deepSearch;
    private static int _selected;
    private static bool _scrollToSelected;
    private static int _openedFrame;

    public static bool IsOpen => _open;

    public static void Open()
    {
        _open = true;
        _focusInput = true;
        _openedFrame = ImGui.GetFrameCount();
        _selected = 0;
        _searchedQuery = null;
    }

    public static void Close()
    {
        _open = false;
        _deepSearch = null;
    }

    public static void Display(ProjectOrchestrator orchestrator)
    {
        if (!_open)
            return;

        var project = orchestrator.SelectedProject;
        if (project is not { Initialized: true, Handler: not null })
        {
            Close();
            return;
        }

        if (_searchedQuery != _query || !ReferenceEquals(_searchedProject, project))
            StartSearch(orchestrator, project);

        ContinueSearch();

        var viewport = ImGui.GetMainViewport();
        var scale = DPI.UIScale();
        var width = MathF.Min(640 * scale, viewport.WorkSize.X * 0.9f);

        ImGui.SetNextWindowPos(new Vector2(viewport.WorkPos.X + (viewport.WorkSize.X - width) * 0.5f,
            viewport.WorkPos.Y + 60 * scale));
        ImGui.SetNextWindowSize(new Vector2(width, 0));
        ImGui.SetNextWindowViewport(viewport.ID);

        var flags = ImGuiWindowFlags.NoDocking | ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize |
                    ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoCollapse |
                    // Up/Down are the result list's own keys: ImGui's keyboard navigation would also move focus off the field
                    ImGuiWindowFlags.NoNav;

        if (ImGui.Begin("##commandPalette", flags))
        {
            if (_focusInput)
            {
                ImGui.SetKeyboardFocusHere();
                _focusInput = false;
            }

            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##commandPaletteQuery", LOC.Get("PALETTE_Hint"), ref _query, 256);
            // The field is focused again once it has lost focus (Enter with no result, a click on the scrollbar), but
            // only with no mouse button down: focusing it while a result is being clicked would cancel the click
            if (!ImGui.IsItemActive() && !_focusInput && !ImGui.IsAnyMouseDown()
                && ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows))
                _focusInput = true;

            HandleKeys(ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows));

            if (!_open)
            {
                ImGui.End();
                return;
            }

            DrawResults(scale);

            // Clicking anywhere else closes it, as a popup would
            if (ImGui.GetFrameCount() > _openedFrame + 2 && !ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows))
                Close();
        }

        ImGui.End();
    }

    private static void HandleKeys(bool focused)
    {
        if (!focused)
            return;

        if (ImGui.IsKeyPressed(ImGuiKey.Escape))
        {
            Close();
            return;
        }

        if (_results.Count == 0)
            return;

        if (ImGui.IsKeyPressed(ImGuiKey.DownArrow))
        {
            _selected = Math.Min(_selected + 1, _results.Count - 1);
            _scrollToSelected = true;
        }

        if (ImGui.IsKeyPressed(ImGuiKey.UpArrow))
        {
            _selected = Math.Max(_selected - 1, 0);
            _scrollToSelected = true;
        }

        // Enter picks the highlighted result (the query itself is never "applied")
        if ((ImGui.IsKeyPressed(ImGuiKey.Enter) || ImGui.IsKeyPressed(ImGuiKey.KeypadEnter)))
            Pick(_results[Math.Clamp(_selected, 0, _results.Count - 1)]);
    }

    private static void DrawResults(float scale)
    {
        if (_results.Count == 0)
        {
            ImGui.TextDisabled(_deepSearch != null ? LOC.Get("PALETTE_Searching") : LOC.Get("PALETTE_No_Results"));
            return;
        }

        var height = MathF.Min(_results.Count, 14) * ImGui.GetTextLineHeightWithSpacing() + 8 * scale;

        if (ImGui.BeginChild("##commandPaletteResults", new Vector2(0, height)))
        {
            for (var i = 0; i < _results.Count; i++)
            {
                var r = _results[i];

                ImGui.PushID(i);
                if (ImGui.Selectable($"##result", i == _selected))
                {
                    ImGui.PopID();
                    Pick(r);
                    break;
                }

                if (i == _selected && _scrollToSelected)
                {
                    ImGui.SetScrollHereY();
                    _scrollToSelected = false;
                }

                ImGui.SameLine();
                ImGui.TextDisabled(r.Kind);
                ImGui.SameLine();
                ImGui.TextUnformatted(r.Text);

                if (!string.IsNullOrEmpty(r.Detail))
                {
                    ImGui.SameLine();
                    ImGui.TextDisabled(r.Detail);
                }

                ImGui.PopID();
            }
        }

        ImGui.EndChild();

        if (_deepSearch != null)
            ImGui.TextDisabled(LOC.Get("PALETTE_Searching"));
        else if (_results.Count >= MaxResults)
            ImGui.TextDisabled(LOC.Get("PALETTE_More_Results", MaxResults));
    }

    private static void Pick(Result r)
    {
        Close();

        try
        {
            r.Run();
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(CommandPalette), LOC.Get("PALETTE_Go_Failed", r.Text), e);
        }
    }

    #region Search

    private static void StartSearch(ProjectOrchestrator orchestrator, ProjectEntry project)
    {
        _searchedQuery = _query;
        _searchedProject = project;
        _results.Clear();
        _selected = 0;
        _deepSearch = null;

        var tokens = Tokens(_query);

        // Editors and params are few: listed at once, even for an empty query
        foreach (var entry in EditorRegistry.Entries)
        {
            if (!entry.IsAvailable(project))
                continue;

            var name = LOC.Get(entry.LabelKey);
            if (!Matches(tokens, name, entry.Id))
                continue;

            var id = entry.Id;
            Add(new Result(LOC.Get("PALETTE_Kind_Editor"), name, null, () => orchestrator.ActivateEditor(id)));
        }

        if (tokens.Length == 0)
            return;

        var paramBank = project.Handler.ParamData?.PrimaryBank;
        if (paramBank?.Params != null && EditorReady(project, "param"))
        {
            foreach (var name in paramBank.Params.Keys.OrderBy(k => k))
            {
                if (!Matches(tokens, name))
                    continue;

                var param = name;
                Add(new Result(LOC.Get("PALETTE_Kind_Param"), name, null, () => RefNav.Send("param", "select", "-1", param)));
            }
        }

        if (EditorReady(project, "map") && project.Locator?.MapFiles?.Entries != null)
        {
            foreach (var entry in project.Locator.MapFiles.Entries)
            {
                var map = entry.Filename;
                var alias = AliasHelper.GetMapNameAlias(project, map);
                if (!Matches(tokens, map, alias))
                    continue;

                Add(new Result(LOC.Get("PALETTE_Kind_Map"), map, alias, () => RefNav.Send("map", "load", map)));
            }
        }

        if (_query.Trim().Length >= MinDeepQuery)
            _deepSearch = DeepSearch(project, tokens).GetEnumerator();
    }

    private static void ContinueSearch()
    {
        if (_deepSearch == null)
            return;

        var watch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            while (_results.Count < MaxResults)
            {
                if (!_deepSearch.MoveNext())
                {
                    _deepSearch = null;
                    return;
                }

                if (_deepSearch.Current != null)
                    Add(_deepSearch.Current);

                if (watch.Elapsed.TotalSeconds > FrameBudgetSeconds)
                    return;
            }

            _deepSearch = null;
        }
        catch (Exception e)
        {
            // A bank changed under the search (a reload): stop, keeping what was found
            Smithbox.LogError(typeof(CommandPalette), LOC.Get("PALETTE_Search_Failed"), e);
            _deepSearch = null;
        }
    }

    /// <summary>Param rows and FMG entries, yielding null now and then so the frame budget is checked</summary>
    private static IEnumerable<Result> DeepSearch(ProjectEntry project, string[] tokens)
    {
        var checkedSince = 0;

        var paramBank = project.Handler.ParamData?.PrimaryBank;
        if (paramBank?.Params != null && EditorReady(project, "param"))
        {
            foreach (var (paramName, param) in paramBank.Params.OrderBy(p => p.Key).ToList())
            {
                foreach (var row in param.Rows)
                {
                    if (++checkedSince >= 2000)
                    {
                        checkedSince = 0;
                        yield return null;
                    }

                    if (!RowMatches(tokens, paramName, row))
                        continue;

                    var p = paramName;
                    var id = row.ID;
                    var text = $"{p} {id.ToString(CultureInfo.InvariantCulture)}";
                    yield return new Result(LOC.Get("PALETTE_Kind_Row"), text, row.Name,
                        () => RefActions.RunDefault(project, RefTarget.Row(p, id)));
                }
            }
        }

        var textBank = project.Handler.TextData?.PrimaryBank;
        if (textBank?.Containers != null && EditorReady(project, "text"))
        {
            var category = CFG.Current.TextEditor.TextEditor_Primary_Category;

            foreach (var (fileEntry, container) in textBank.Containers.ToList())
            {
                if (container.FmgWrappers == null || container.ContainerDisplayCategory != category
                    || container.IsContainerUnused())
                    continue;

                foreach (var fmg in container.FmgWrappers.ToList())
                {
                    foreach (var entry in fmg.File.Entries)
                    {
                        if (++checkedSince >= 2000)
                        {
                            checkedSince = 0;
                            yield return null;
                        }

                        if (string.IsNullOrEmpty(entry.Text) || !TextMatches(tokens, entry))
                            continue;

                        var file = fileEntry.Filename;
                        var fmgName = fmg.Name;
                        var entryId = entry.ID;
                        var shown = OneLine(entry.Text);
                        yield return new Result(LOC.Get("PALETTE_Kind_Text"), shown, $"{fmgName} {entryId} ({file})",
                            () => RefNav.Send("text", "select", category.ToString(), file, fmgName, RefNav.N(entryId)));
                    }
                }
            }
        }
    }

    private static bool RowMatches(string[] tokens, string paramName, Andre.Formats.Param.Row row)
    {
        foreach (var token in tokens)
        {
            if (paramName.Contains(token, StringComparison.OrdinalIgnoreCase))
                continue;
            if (row.Name != null && row.Name.Contains(token, StringComparison.OrdinalIgnoreCase))
                continue;
            if (IsNumber(token) && row.ID.ToString(CultureInfo.InvariantCulture) == token)
                continue;
            return false;
        }

        // A match on the param name alone would list every row of the param: the param itself is listed instead
        return tokens.Any(t => row.Name != null && row.Name.Contains(t, StringComparison.OrdinalIgnoreCase)
                               || IsNumber(t) && row.ID.ToString(CultureInfo.InvariantCulture) == t);
    }

    private static bool TextMatches(string[] tokens, SoulsFormats.FMG.Entry entry)
    {
        foreach (var token in tokens)
        {
            if (entry.Text.Contains(token, StringComparison.OrdinalIgnoreCase))
                continue;
            if (IsNumber(token) && entry.ID.ToString(CultureInfo.InvariantCulture) == token)
                continue;
            return false;
        }

        return true;
    }

    private static bool Matches(string[] tokens, params string[] fields)
    {
        foreach (var token in tokens)
        {
            if (!fields.Any(f => f != null && f.Contains(token, StringComparison.OrdinalIgnoreCase)))
                return false;
        }

        return true;
    }

    private static string[] Tokens(string query) =>
        query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static bool IsNumber(string token) => token.Length > 0 && token.All(c => char.IsDigit(c) || c == '-');

    private static bool EditorReady(ProjectEntry project, string endpoint) => RefNav.Ready(project, endpoint);

    private static string OneLine(string text)
    {
        var oneLine = text.Replace("\r", "").Replace('\n', ' ');
        return oneLine.Length > 70 ? oneLine[..67] + "..." : oneLine;
    }

    private static void Add(Result r)
    {
        if (_results.Count < MaxResults)
            _results.Add(r);
    }

    #endregion
}
