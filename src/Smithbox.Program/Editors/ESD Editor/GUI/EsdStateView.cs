using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The state view: the selected machine's states as blocks. Each state is a hat block, with its entry / while / exit
/// commands, then its conditions as C-blocks (the transition's test as reporter chips, its target, its pass commands
/// and nested subconditions). Read-only in P1; see Claude/Documentation/EMEVD and ESD.md (ESD Editor).
/// </summary>
public class EsdStateView
{
    private readonly EsdEditorView View;

    // Rows of the machine on show, rebuilt when the machine changes or is edited
    private EsdFileWrapper CachedFile;
    private long? CachedMachine;
    private int CachedRevision = -1;
    private List<EsdRow> Rows = new();
    private HashSet<long> Unreached = new();
    private int CalledBy;
    private long StartId;

    // The code view (P3): the machine's structure, when the view is on
    private bool CachedCodeView;
    private EsdCode Code;

    public bool IsCodeView => CFG.Current.EsdEditor.EsdEditor_Code_View;

    /// <summary>
    /// Names the IDs the blocks show (an event flag's alias, a param row's name, a text entry, a machine's alias),
    /// or null when the cog menu's ID Names is off
    /// </summary>
    private EsdFormat.IdNamer IdNames
    {
        get
        {
            if (!CFG.Current.EsdEditor.EsdEditor_States_Display_Id_Names)
                return null;
            var cat = Catalog;
            return (def, index, value, argValue) => View.Links.IdName(def, index, value, argValue, cat);
        }
    }

    /// <summary>A command's arg i as a constant, or null (an item arg's type, for its param)</summary>
    private static Func<int, long?> CommandArgValue(ESD.CommandCall c) =>
        i => i >= 0 && i < c.Arguments.Count ? EsdExpr.Constant(EsdExpr.Decode(c.Arguments[i])) : null;

    /// <summary>The name of a command arg's ID, when the arg is just a literal with a role</summary>
    private static string CommandArgName(EsdFormat.IdNamer names, ESD.CommandCall c, EsdCallDef def, int i, EsdExprNode node) =>
        names != null && def != null && EsdExpr.Constant(node) is long v ? names(def, i, v, CommandArgValue(c)) : null;

    // The machine's problems (EsdChecks), by the condition or command they're on
    private List<EsdProblem> Problems = new();
    private HashSet<object> ProblemItems = new(ReferenceEqualityComparer.Instance);

    /// <summary>A chip a click can edit: a literal of an expression, or a transition's target</summary>
    private class ChipHit
    {
        public Vector2 Min, Max;
        public List<int> Path;
        public EsdExprNode Node;
        public EsdArgDef ArgDef;
        /// The command arg the chip is in (-1: a condition's test)
        public int Arg = -1;
    }

    // What the literal / target popups edit, set when a chip is clicked
    private ESD.Condition EditCondition;
    private ESD.CommandCall EditCommand;
    private int EditArg = -1;
    private List<int> EditPath;
    private EsdExprNode EditNode;
    private EsdArgDef EditArgDef;
    private string EditText = "";
    private bool OpenLiteralPopup;
    private ESD.Condition TargetCondition;
    private bool OpenTargetPopup;

    // The text editor popup (P4): a test or a command arg as text, compiled back on Enter
    private ESD.Condition TextCondition;
    private ESD.CommandCall TextCommand;
    private int TextArg = -1;
    private string TextValue = "";
    private bool OpenTextPopup;

    // Comment bubbles (EsdComments): drawn in a column right of the blocks, level with the block they're on
    private EsdComments Comments => View.Project.Handler.EsdData?.Comments;
    private List<EsdRow> CommentRowsFor;
    private int CommentVersion = -1;
    private bool HasComments;

    // The bubble being edited, in place in the column
    private object EditCommentBlock;
    private EsdFileWrapper EditCommentFile;
    private int EditCommentRow = -1;
    private string CommentText = "";
    private bool FocusComment;

    // The filter bar: rows whose names and values don't match draw grey; Go To steps through the matches
    private string FilterText = "";
    private bool FilterExact;
    private List<EsdRow> FilterRowsFor;
    private string FilterFor;
    private bool FilterExactFor;
    private bool[] RowMatches;
    private int MatchCount;
    private int GoToIndex = -1;

    private bool Filtering => !string.IsNullOrWhiteSpace(FilterText);

    private const float RowGap = 2f;

    // The command row being dragged (P4 drag and drop)
    private const string CommandPayload = "ESD_COMMAND";
    private EsdRow DragRow;

    public EsdStateView(EsdEditorView view)
    {
        View = view;
    }

    private EsdKindCatalog Catalog => View.Selection.SelectedFile is { } f ? View.Project.Handler.EsdData?.Catalog?.For(f.Kind) : null;

    private void Refresh()
    {
        var selection = View.Selection;
        var revision = selection.SelectedFile?.Container.Revision ?? -1;
        var codeView = IsCodeView;
        if (selection.SelectedFile == CachedFile && selection.SelectedMachine == CachedMachine && revision == CachedRevision && codeView == CachedCodeView)
            return;

        CachedFile = selection.SelectedFile;
        CachedMachine = selection.SelectedMachine;
        CachedRevision = revision;
        CachedCodeView = codeView;

        var machine = selection.Machine;
        StartId = machine != null && machine.Count > 0 ? machine.Keys.Min() : 0;
        Code = codeView && machine != null ? EsdStructure.Decompile(machine) : null;
        Rows = Code != null ? EsdStructure.Rows(Code, machine) : EsdLayout.Build(machine);
        Unreached = machine != null ? EsdLayout.Unreached(machine) : new();
        CalledBy = CachedFile?.Esd != null && CachedMachine is long id
            ? EsdLayout.Callers(CachedFile.Esd, id).Sum(c => c.Calls)
            : 0;

        Problems = CachedFile?.Esd != null && CachedMachine is long mid ? EsdChecks.Machine(CachedFile.Esd, mid, Catalog) : new();
        ProblemItems = new HashSet<object>(Problems.Select(p => p.Item), ReferenceEqualityComparer.Instance);
    }

    public void Draw()
    {
        Refresh();
        Comments?.EnsureLoaded(View.Selection.SelectedFile);
        UpdateMatches();
        DrawHeader();

        ImGui.BeginChild("esdStates",Vector2.Zero, ImGuiChildFlags.Borders, ImGuiWindowFlags.HorizontalScrollbar);

        if (View.Selection.Machine == null)
        {
            ImGui.TextDisabled(LOC.Get("ESD_States_No_Machine"));
        }
        else
        {
            HandleKeys();
            DrawRows();
        }

        ImGui.EndChild();
    }

    private void DrawHeader()
    {
        GUI.TitleHeader(LOC.Get("ESD_States_Header"), LOC.Get("ESD_States_Header_TT"));

        DrawFilterBar();

        var selection = View.Selection;

        // The machine's summary, under the bar: information only
        if (selection.Machine is { } machine && selection.SelectedMachine is long id)
        {
            ImGui.BeginChild("esdStatesHeader", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

            ImGui.Text(LOC.Get("ESD_States_Summary", EsdFormat.MachineLabel(selection.SelectedFile, id), machine.Count));

            if (CalledBy > 0)
            {
                ImGui.SameLine();
                ImGui.TextDisabled(LOC.Get("ESD_States_Called_By", CalledBy));
                GUI.Tooltip(LOC.Get("ESD_States_Called_By_TT"));
            }

            if (Unreached.Count > 0)
            {
                ImGui.SameLine();
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_States_Unreached", Unreached.Count));
                GUI.Tooltip(LOC.Get("ESD_States_Unreached_TT"));
            }

            if (Code != null && Code.Stats.GotoEdges > 0)
            {
                ImGui.SameLine();
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_Code_Raw", Code.Stats.GotoEdges));
                GUI.Tooltip(LOC.Get("ESD_Code_Raw_TT"));
            }

            if (Catalog == null)
            {
                ImGui.SameLine();
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_States_No_Catalogue"));
                GUI.Tooltip(LOC.Get("ESD_States_No_Catalogue_TT"));
            }

            if (Problems.Count > 0)
            {
                ImGui.SameLine();
                ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get("ESD_States_Problems", Problems.Count));
                GUI.Tooltip(string.Join("\n", Problems.Take(12).Select(ProblemText)) + (Problems.Count > 12 ? "\n…" : ""));
            }

            ImGui.EndChild();
        }
    }

    public static string ProblemText(EsdProblem p) => p.Kind switch
    {
        EsdProblemKind.MissingTarget => LOC.Get("ESD_Problem_Missing_Target", p.State, p.Value),
        EsdProblemKind.MissingMachine => LOC.Get("ESD_Problem_Missing_Machine", p.State, EsdLayout.MachineLabel(p.Value)),
        EsdProblemKind.ArgCount => LOC.Get("ESD_Problem_Arg_Count", p.State, p.Name, p.Value, p.Min, p.Max),
        _ => LOC.Get("ESD_Problem_Undecoded", p.State)
    };

    // --- filter ---

    /// <summary>
    /// The cog menu, the filter with Go To, then the quick action bar: Back, Add State, Duplicate and Jump to
    /// Selection. Delete stays in the menus, away from a stray click.
    /// </summary>
    private void DrawFilterBar()
    {
        var selection = View.Selection;
        var commands = View.Commands;
        var machine = selection.Machine;
        var row = machine != null ? commands.SelectedRow : null;
        var blockKind = row?.Kind is EsdRowKind.State or EsdRowKind.Command or EsdRowKind.Condition;
        var canAddState = machine != null && machine.Count > 0;

        EditorQuickBar.BeginHeader("esdStatesFilter");

        if (EditorQuickBar.CogMenu("esdStatesCogMenu"))
        {
            if (EditorQuickBar.MenuItem("ESD_States_Back", "esdBackMenu", LOC.Get("ESD_States_Back_TT"), selection.CanGoBack))
                selection.GoBack();

            if (EditorQuickBar.MenuItem("ESD_Filter_Go_To", "esdGoToMenu", LOC.Get("ESD_Filter_Go_To_TT"), Filtering && machine != null))
                GoToNextMatch();

            if (EditorQuickBar.MenuItem("ESD_Cog_Jump_To_Selection", "esdStatesJumpMenu", LOC.Get("ESD_States_Jump_TT"), row != null))
                selection.ScrollToItem = true;

            if (EditorQuickBar.MenuItem("ESD_Edit_Add_State", "esdAddStateMenu", LOC.Get("ESD_Edit_Add_State_TT"), canAddState))
                commands.AddState(machine.Keys.Max());

            if (EditorQuickBar.MenuItem("ESD_States_Duplicate_Block", "esdDuplicateBlockMenu", LOC.Get("ESD_States_Duplicate_Block_TT"), blockKind))
                commands.Duplicate();

            // A state some transition still targets (or the start state) can't be deleted: its refusal is the tooltip
            var deleteRefusal = row?.Kind == EsdRowKind.State ? commands.DeleteStateRefusal(row.StateId) : null;
            if (EditorQuickBar.MenuItem("ESD_States_Delete_Block", "esdDeleteBlockMenu",
                string.IsNullOrEmpty(deleteRefusal) ? LOC.Get("ESD_States_Delete_Block_TT") : deleteRefusal,
                blockKind && deleteRefusal == null))
                commands.Delete();

            ImGui.Separator();

            if (EditorQuickBar.Checkbox("ESD_Code_Toggle", "esdCodeViewCog", ref CFG.Current.EsdEditor.EsdEditor_Code_View, "ESD_Code_Toggle_TT"))
                selection.ScrollToItem = true;

            EditorQuickBar.Checkbox("ESD_Comments_Toggle", "esdShowCommentsCog", ref CFG.Current.EsdEditor.EsdEditor_Show_Comments, "ESD_Comments_Toggle_TT");

            EditorQuickBar.Checkbox("ESD_Id_Names_Toggle", "esdShowIdNamesCog", ref CFG.Current.EsdEditor.EsdEditor_States_Display_Id_Names, "ESD_Id_Names_Toggle_TT");

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        ImGui.BeginDisabled(machine == null);

        ImGui.Checkbox("##esdStatesFilterExact", ref FilterExact);
        GUI.Tooltip(LOC.Get("EDITOR_List_Filter_Exact_Match_TT"));

        // The filter stretches to leave room for Go To, the match count, Clear and the four quick action buttons
        ImGui.SameLine();
        var goToLabel = $"{LOC.Get("ESD_Filter_Go_To")}##esdStatesFilterGoTo";
        var count = Filtering ? LOC.Get("ESD_Filter_Matches", MatchCount) : "";
        var style = ImGui.GetStyle();
        var iconW = DPI.IconButtonSize.X + style.ItemSpacing.X;
        var rightW = ImGui.CalcTextSize(LOC.Get("ESD_Filter_Go_To")).X + style.FramePadding.X * 2 + style.ItemSpacing.X
            + (count.Length > 0 ? ImGui.CalcTextSize(count).X + style.ItemSpacing.X : 0f)
            + iconW * 5;
        ImGui.SetNextItemWidth(Math.Max(120f * DPI.UIScale(), ImGui.GetContentRegionAvail().X - rightW));
        ImGui.InputTextWithHint("##esdStatesFilterText", LOC.Get("ESD_Filter_Hint"), ref FilterText, 255);
        GUI.Tooltip(LOC.Get("ESD_Filter_TT", EditorFilters.SplitChr, EditorFilters.OR_Chr));

        // The filter applies as it's typed; Enter in the field also goes to the next match
        var enterGoTo = ImGui.IsItemDeactivated() && ImGui.IsKeyPressed(ImGuiKey.Enter, false);

        ImGui.SameLine();
        ImGui.BeginDisabled(!Filtering);
        if ((ImGui.Button(goToLabel) || enterGoTo) && Filtering)
        {
            UpdateMatches();
            GoToNextMatch();
        }
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("ESD_Filter_Go_To_TT"));

        if (count.Length > 0)
        {
            ImGui.SameLine();
            if (MatchCount == 0)
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, count);
            else
                ImGui.TextDisabled(count);
        }

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("esdStatesFilterClear", ref FilterText);

        ImGui.EndDisabled();

        // Quick action bar
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.ArrowLeft, "esdBack", LOC.Get("ESD_States_Back_TT"), selection.CanGoBack))
            selection.GoBack();

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Plus, "esdAddStateQuick", LOC.Get("ESD_Edit_Add_State_TT"), canAddState))
            commands.AddState(machine.Keys.Max());

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Clone, "esdDuplicateBlockQuick", LOC.Get("ESD_States_Duplicate_Block_TT"), blockKind))
            commands.Duplicate();

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Crosshairs, "esdStatesJumpQuick", LOC.Get("ESD_States_Jump_TT"), row != null))
            selection.ScrollToItem = true;

        EditorQuickBar.EndHeader();
    }

    /// <summary>Recomputes which rows match the filter, when the rows or the filter changed</summary>
    private void UpdateMatches()
    {
        if (ReferenceEquals(FilterRowsFor, Rows) && FilterFor == FilterText && FilterExactFor == FilterExact && RowMatches?.Length == Rows.Count)
            return;

        FilterRowsFor = Rows;
        FilterFor = FilterText;
        FilterExactFor = FilterExact;
        RowMatches = new bool[Rows.Count];
        MatchCount = 0;

        if (!Filtering)
        {
            GoToIndex = -1;
            return;
        }

        var cat = Catalog;
        for (var r = 0; r < Rows.Count; r++)
        {
            var row = Rows[r];
            if (row.Kind == EsdRowKind.ConditionEnd)
                continue;

            RowMatches[r] = RowMatchesFilter(row, cat);

            // A condition's foot follows its header
            if (row.Kind == EsdRowKind.Condition && row.EndRow >= 0 && row.EndRow < Rows.Count)
                RowMatches[row.EndRow] = RowMatches[r];

            if (RowMatches[r] && Selectable(row))
                MatchCount++;
        }
    }

    /// <summary>The names and values a row shows, matched against the filter</summary>
    private bool RowMatchesFilter(EsdRow row, EsdKindCatalog cat)
    {
        var fields = new List<string>();
        var file = View.Selection.SelectedFile;

        void AddState(long id)
        {
            fields.Add(LOC.Get("ESD_States_State_Title", id));
            fields.Add(id.ToString());
            if (file != null && View.Selection.SelectedMachine is long m && file.StateNames.TryGetValue((m, id), out var name))
                fields.Add(name);
        }

        switch (row.Kind)
        {
            case EsdRowKind.Function:
                if (View.Selection.SelectedMachine is long machine)
                    fields.Add(EsdFormat.MachineLabel(file, machine));
                break;
            case EsdRowKind.State:
                AddState(row.StateId);
                break;
            case EsdRowKind.Section:
                fields.Add(EsdFormat.ListName(row.List));
                break;
            case EsdRowKind.Command:
                {
                    var c = row.Command;
                    var def = EsdLayout.KindOf(c) == EsdCommandKind.Game ? cat?.Command(c.CommandBank, c.CommandID) : null;
                    fields.Add(EsdFormat.CommandName(cat, c));
                    fields.Add($"{c.CommandBank}:{c.CommandID}");
                    fields.Add(c.CommandID.ToString());
                    var names = IdNames;
                    for (var i = 0; i < c.Arguments.Count; i++)
                    {
                        var node = EsdExpr.Decode(c.Arguments[i]);
                        fields.Add(node != null ? EsdFormat.ArgText(cat, def, i, node, names, CommandArgValue(c)) : EsdFormat.Hex(c.Arguments[i]));
                    }
                    break;
                }
            case EsdRowKind.Condition:
                {
                    var c = row.Condition;
                    var always = EsdExpr.IsAlways(c.Evaluator);
                    fields.Add(row.Branch != null ? CodeLabel(row.Branch.Label) : LOC.Get(always ? "ESD_States_Always" : "ESD_States_If"));
                    if (!always)
                        fields.Add(EsdFormat.ExprText(cat, c.Evaluator, IdNames));
                    if (c.TargetState is long target)
                        AddState(target);
                    break;
                }
        }

        fields.RemoveAll(string.IsNullOrEmpty);
        if (fields.Count == 0)
            return false;

        // Each field on its own (so exact matching works on a single name or value), and, when not exact, all of the
        // row's text together (so "a+b" can find a and b in different chips of the same block)
        if (fields.Any(f => EditorFilters.IsMatch(FilterText, f, FilterExact)))
            return true;
        return !FilterExact && EditorFilters.IsMatch(FilterText, string.Join("\n", fields), false);
    }

    private bool IsDimmed(int r) => Filtering && RowMatches != null && r < RowMatches.Length && !RowMatches[r];

    /// <summary>Selects the next matching block after the last one gone to (or the selection), wrapping round</summary>
    private void GoToNextMatch()
    {
        if (MatchCount == 0 || Rows.Count == 0)
            return;

        var start = GoToIndex >= 0 && GoToIndex < Rows.Count && View.Selection.IsSelected(Rows[GoToIndex]) ? GoToIndex : SelectedRow();
        for (var step = 1; step <= Rows.Count; step++)
        {
            // start is -1 with nothing selected: the search begins at the first row
            var r = (start + step) % Rows.Count;
            if (!RowMatches[r] || !Selectable(Rows[r]))
                continue;

            GoToIndex = r;
            View.Selection.SelectRow(Rows[r]);
            View.Selection.ScrollToItem = true;
            return;
        }
    }

    /// <summary>
    /// Turns the vertices drawn since `from` grey (their brightness kept, squeezed toward mid-grey), so a block that
    /// doesn't match the filter reads as greyed out whatever colours it was drawn with
    /// </summary>
    private static unsafe void Grey(ImDrawListPtr drawList, int from)
    {
        var vtx = drawList.VtxBuffer;
        var data = vtx.Data;
        for (var i = from; i < vtx.Size; i++)
        {
            var col = data[i].Col;
            var r = col & 0xFF;
            var g = (col >> 8) & 0xFF;
            var b = (col >> 16) & 0xFF;
            var a = col & 0xFF000000;
            var lum = (uint)Math.Clamp((r * 0.299f + g * 0.587f + b * 0.114f) * 0.45f + 45f, 0f, 255f);
            data[i].Col = a | (lum << 16) | (lum << 8) | lum;
        }
    }

    private bool Selectable(EsdRow row) =>row.Kind is EsdRowKind.State or EsdRowKind.Command or EsdRowKind.Condition;

    private int SelectedRow()
    {
        for (var r = 0; r < Rows.Count; r++)
            if (View.Selection.IsSelected(Rows[r]))
                return r;
        return -1;
    }

    /// <summary>The row of the selection in the current rows, or null</summary>
    public EsdRow FindSelectedRow()
    {
        Refresh();
        var at = SelectedRow();
        return at >= 0 ? Rows[at] : null;
    }

    private void HandleKeys()
    {
        if (!ImGui.IsWindowFocused() || ImGui.IsAnyItemActive())
            return;

        var selection = View.Selection;
        var at = SelectedRow();

        void Step(int dir)
        {
            var r = at;
            do { r += dir; } while (r >= 0 && r < Rows.Count && !Selectable(Rows[r]));
            if (r >= 0 && r < Rows.Count)
            {
                selection.SelectRow(Rows[r]);
                selection.ScrollToItem = true;
            }
        }

        if (ImGui.IsKeyPressed(ImGuiKey.DownArrow))
            Step(1);
        if (ImGui.IsKeyPressed(ImGuiKey.UpArrow) && at > 0)
            Step(-1);
        if (ImGui.IsKeyPressed(ImGuiKey.Enter) && at >= 0)
            Follow(Rows[at]);
        if (ImGui.IsKeyPressed(ImGuiKey.Backspace))
            selection.GoBack();

        // F2: the selected test (or a command's first arg) as text
        if (ImGui.IsKeyPressed(ImGuiKey.F2) && at >= 0)
        {
            var row = Rows[at];
            if (row.Kind == EsdRowKind.Condition)
                OpenTextEditor(row.Condition, null, -1);
            else if (row.Kind == EsdRowKind.Command && row.Command.Arguments.Count > 0)
                OpenTextEditor(null, row.Command, 0);
        }
    }

    /// <summary>Double-click / Enter: a transition goes to its target state, a call to its machine</summary>
    private void Follow(EsdRow row)
    {
        var selection = View.Selection;

        if (row.Kind == EsdRowKind.Condition && row.Condition.TargetState is long target)
            selection.GoToState(target);
        else if (row.Kind == EsdRowKind.Command && EsdLayout.KindOf(row.Command) == EsdCommandKind.CallMachine)
            selection.GoToMachine(row.Command.CommandID);
    }

    private float RowHeight(EsdRow row, float lineH, float blockH)
    {
        return row.Kind switch
        {
            EsdRowKind.Function => blockH + 8f,
            EsdRowKind.State when row.Step?.Inline == true => lineH + 6f,
            EsdRowKind.State => blockH + 6f,
            EsdRowKind.Section => lineH + 2f,
            EsdRowKind.ConditionEnd => 7f * DPI.UIScale(),
            _ => blockH
        };
    }

    private void DrawRows()
    {
        var selection = View.Selection;
        var drawList = ImGui.GetWindowDrawList();

        var lineH = ImGui.GetTextLineHeight();
        var padY = 3f;
        var blockH = lineH + padY * 2 + 4f;
        var indent = 18f * DPI.UIScale();
        var armW = 10f * DPI.UIScale();
        var stateGap = 10f * DPI.UIScale();

        var origin = ImGui.GetCursorScreenPos();
        var width = ImGui.GetContentRegionAvail().X;

        // The comment column takes the right of the view while the machine has comments (or one is being written)
        var showComments = CFG.Current.EsdEditor.EsdEditor_Show_Comments && Comments != null && (MachineHasComments() || EditCommentBlock != null);
        var commentW = 240f * DPI.UIScale();
        var commentGap = 16f * DPI.UIScale();
        var blocksW = Math.Max(width - (showComments ? commentW + commentGap : 0f), 420f * DPI.UIScale());

        var x0 = origin.X + 4f;
        var x1 = origin.X + blocksW - 4f;
        var cx0 = x1 + commentGap;
        var cx1 = cx0 + commentW;

        // Row tops as a prefix sum, with a gap before every state but the first
        var tops = new float[Rows.Count + 1];
        for (var r = 0; r < Rows.Count; r++)
        {
            // In the code view only states drawn at their own place (not inside a transition) get the gap
            var gap = Rows[r].Kind == EsdRowKind.State && r > 0 && Rows[r].Step?.Inline != true ? stateGap : 0f;
            tops[r] += gap;
            tops[r + 1] = tops[r] + RowHeight(Rows[r], lineH, blockH) + RowGap;
        }

        var totalH = tops[^1] + 8f;
        var scrollY = ImGui.GetScrollY();
        var viewH = ImGui.GetWindowHeight();

        if (selection.ScrollToItem)
        {
            selection.ScrollToItem = false;
            var at = SelectedRow();
            if (at >= 0)
            {
                var y = tops[at];
                if (y < scrollY || y + blockH > scrollY + viewH)
                    ImGui.SetScrollY(Math.Max(0, y - viewH / 3));
            }
        }

        // Rows on screen
        var first = Math.Max(0, Array.BinarySearch(tops, scrollY) is var b && b >= 0 ? b : ~b - 1);
        var last = first;
        while (last < Rows.Count - 1 && tops[last + 1] < scrollY + viewH)
            last++;

        float RowX(int r) => x0 + Rows[r].Depth * indent;

        // Condition C-block arms crossing the view: from under the header to its foot
        for (var r = 0; r < Rows.Count; r++)
        {
            var row = Rows[r];
            if (row.Kind != EsdRowKind.Condition || row.EndRow < 0 || row.EndRow < first || r > last)
                continue;

            var color = ImGui.GetColorU32(ConditionColor(row));
            var x = RowX(r);
            var armVtx = drawList.VtxBuffer.Size;
            drawList.AddRectFilled(new Vector2(x, origin.Y + tops[r] + blockH), new Vector2(x + armW, origin.Y + tops[row.EndRow]), color);
            if (IsDimmed(r))
                Grey(drawList, armVtx);
        }

        for (var r = first; r <= last && r < Rows.Count; r++)
        {
            var row = Rows[r];
            var min = new Vector2(RowX(r), origin.Y + tops[r]);
            var h = RowHeight(row, lineH, blockH);
            var max = new Vector2(x1, min.Y + h);
            var rowVtx = drawList.VtxBuffer.Size;

            switch (row.Kind)
            {
                case EsdRowKind.Function:
                    DrawFunction(drawList, row, min, max, lineH);
                    break;
                case EsdRowKind.State when row.Step?.Inline == true:
                    DrawInlineState(drawList, row, min, max, lineH, x1);
                    break;
                case EsdRowKind.State:
                    DrawState(drawList, row, min, max, lineH, padY);
                    break;
                case EsdRowKind.Section:
                    DrawSection(drawList, row, min, lineH);
                    break;
                case EsdRowKind.Command:
                    DrawCommand(drawList, row, min, max, lineH, padY);
                    break;
                case EsdRowKind.Condition:
                    DrawCondition(drawList, row, min, max, lineH, padY);
                    break;
                case EsdRowKind.ConditionEnd:
                    var footMax = new Vector2(Math.Min(min.X + 140f * DPI.UIScale(), x1), max.Y);
                    drawList.AddRectFilled(min, footMax, ImGui.GetColorU32(ConditionColor(row)), 4f, ImDrawFlags.RoundCornersBottom);
                    break;
            }

            if (IsDimmed(r))
                Grey(drawList, rowVtx);
        }

        if (showComments)
        {
            var editorH = Math.Max(blockH, lineH * 6f + 8f);
            var editorBottom = DrawCommentColumn(drawList, tops, first, last, lineH, blockH, editorH, x1, cx0, cx1, origin);
            totalH = Math.Max(totalH, editorBottom - origin.Y + 8f);
        }
        else if (EditCommentBlock != null && !CFG.Current.EsdEditor.EsdEditor_Show_Comments)
        {
            // Comments hidden while one was open (an editor opened this frame, from a block's menu, shows next frame)
            EndCommentEdit(true);
        }

        // Reserve the whole column, so the scrollbar covers every row
        ImGui.SetCursorScreenPos(origin);
        ImGui.Dummy(new Vector2((showComments ? cx1 : x1) - origin.X + 4f, totalH));

        DrawPopups();
    }

    // --- comments ---

    private bool MachineHasComments()
    {
        var comments = Comments;
        if (comments == null)
            return false;

        if (!ReferenceEquals(CommentRowsFor, Rows) || CommentVersion != comments.Version)
        {
            CommentRowsFor = Rows;
            CommentVersion = comments.Version;
            HasComments = Rows.Any(r => comments.Has(EsdComments.AnchorOf(r)));
        }
        return HasComments;
    }

    /// <summary>Opens the in-place editor on the row's block comment (a new one if it has none)</summary>
    public void BeginComment(EsdRow row)
    {
        var block = EsdComments.AnchorOf(row);
        if (block == null || Comments == null)
            return;

        if (EditCommentBlock != null && !ReferenceEquals(EditCommentBlock, block))
            EndCommentEdit(true);

        EditCommentBlock = block;
        EditCommentFile = View.Selection.SelectedFile;
        EditCommentRow = Rows.IndexOf(row);
        CommentText = Comments.Get(block) ?? "";
        FocusComment = true;
        CFG.Current.EsdEditor.EsdEditor_Show_Comments = true;
    }

    /// <summary>
    /// Closes the editor. keepChange: the editor went away without the field being left (its block scrolled out of the
    /// rows, the comments were hidden): a typed change is kept rather than lost.
    /// </summary>
    private void EndCommentEdit(bool keepChange)
    {
        if (keepChange && EditCommentBlock != null && CommentText != (Comments?.Get(EditCommentBlock) ?? ""))
            Comments?.Set(EditCommentFile, EditCommentBlock, CommentText);

        EditCommentBlock = null;
        EditCommentFile = null;
        EditCommentRow = -1;
        FocusComment = false;
    }

    /// <summary>
    /// The comment column: a bubble level with each commented block on screen, then the editor if one is open. Returns
    /// the bottom of what it drew past the rows (the editor can reach below the last row).
    /// </summary>
    private float DrawCommentColumn(ImDrawListPtr drawList, float[] tops, int first, int last, float lineH, float blockH, float editorH,
        float x1, float cx0, float cx1, Vector2 origin)
    {
        var comments = Comments;
        var bottom = 0f;

        // The editor's row: where it was opened, else wherever its block is now (a rebuild moves rows)
        var editRow = -1;
        Vector2 editMin = default, editMax = default;
        if (EditCommentBlock != null)
        {
            editRow = EditCommentRow >= 0 && EditCommentRow < Rows.Count && ReferenceEquals(EsdComments.AnchorOf(Rows[EditCommentRow]), EditCommentBlock)
                ? EditCommentRow
                : Rows.FindIndex(r => ReferenceEquals(EsdComments.AnchorOf(r), EditCommentBlock));

            if (editRow < 0 || View.Selection.SelectedFile != EditCommentFile)
            {
                EndCommentEdit(true);
            }
            else
            {
                EditCommentRow = editRow;
                editMin = new Vector2(cx0, origin.Y + tops[editRow]);
                editMax = new Vector2(cx1, editMin.Y + editorH);
            }
        }

        var bubbleColor = ImGui.GetColorU32(EsdFormat.CommentColor);
        var textColor = ImGui.GetColorU32(new Vector4(0.10f, 0.09f, 0.05f, 1f));
        var lineColor = ImGui.GetColorU32(EsdFormat.Darken(EsdFormat.CommentColor, 0.7f));

        for (var r = first; r <= last && r < Rows.Count; r++)
        {
            var row = Rows[r];
            var block = EsdComments.AnchorOf(row);
            var text = comments.Get(block);
            if (text == null || r == editRow)
                continue;

            var h = RowHeight(row, lineH, blockH);
            var min = new Vector2(cx0, origin.Y + tops[r]);
            var max = new Vector2(cx1, min.Y + h);
            var midY = (min.Y + max.Y) * 0.5f;

            // A line from the block to the bubble's tail
            drawList.AddLine(new Vector2(x1 + 2f, midY), new Vector2(cx0 - 6f, midY), lineColor, 1f);
            drawList.AddTriangleFilled(new Vector2(cx0, midY - 5f), new Vector2(cx0 - 7f, midY), new Vector2(cx0, midY + 5f), bubbleColor);
            drawList.AddRectFilled(min, max, bubbleColor, 6f);
            if (View.Selection.IsSelected(row))
                drawList.AddRect(min, max, ImGui.GetColorU32(new Vector4(1, 1, 1, 1)), 6f, ImDrawFlags.None, 2f);

            drawList.PushClipRect(min, max, true);
            var preview = FirstLine(text, cx1 - cx0 - 16f, out var cut);
            drawList.AddText(new Vector2(min.X + 8f, min.Y + (h - lineH) * 0.5f), textColor, cut ? preview + "…" : preview);
            drawList.PopClipRect();

            // A bubble under the open editor doesn't take clicks
            if (EditCommentBlock != null && min.Y < editMax.Y && max.Y > editMin.Y)
                continue;

            ImGui.SetCursorScreenPos(min);
            ImGui.InvisibleButton($"##esdComment{r}", max - min);
            if (ImGui.IsItemHovered())
                GUI.Tooltip(LOC.Get("ESD_Comment_Bubble_TT", text) + (row.SharedCount > 1 ? "\n" + LOC.Get("ESD_Comment_Shared_TT", row.SharedCount) : ""));
            if (ImGui.IsItemClicked())
            {
                View.Selection.SelectRow(row);
                BeginComment(row);
            }

            if (ImGui.BeginPopupContextItem($"##esdComment{r}_menu"))
            {
                if (ImGui.MenuItem(LOC.Get("ESD_Comment_Edit")))
                    BeginComment(row);
                if (ImGui.MenuItem(LOC.Get("ESD_Comment_Remove")))
                    comments.Set(View.Selection.SelectedFile, block, null);
                ImGui.EndPopup();
            }
        }

        if (EditCommentBlock != null)
            bottom = DrawCommentEditor(drawList, editMin, editMax, x1, lineH, lineColor);

        return bottom;
    }

    /// <summary>The open comment's text box, over its bubble's place. Leaving it after an edit keeps the text; Escape discards.</summary>
    private float DrawCommentEditor(ImDrawListPtr drawList, Vector2 min, Vector2 max, float x1, float lineH, uint lineColor)
    {
        var midY = min.Y + lineH * 0.5f + 4f;
        drawList.AddLine(new Vector2(x1 + 2f, midY), new Vector2(min.X - 6f, midY), lineColor, 1f);

        if (FocusComment)
        {
            // A narrow view puts the column past the right edge: bring the editor into view
            var winX = ImGui.GetWindowPos().X;
            var winW = ImGui.GetWindowWidth();
            if (max.X > winX + winW - ImGui.GetStyle().ScrollbarSize)
                ImGui.SetScrollFromPosX(max.X - winX + 8f, 1f);
        }

        ImGui.SetCursorScreenPos(min);
        var focusing = FocusComment;
        if (FocusComment)
        {
            ImGui.SetKeyboardFocusHere();
            FocusComment = false;
        }

        ImGui.PushStyleColor(ImGuiCol.FrameBg, EsdFormat.Darken(EsdFormat.CommentColor, 0.35f));
        ImGui.InputTextMultiline("##esdCommentEdit", ref CommentText, 4096, max - min);
        ImGui.PopStyleColor();

        var hovered = ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem);
        var active = ImGui.IsItemActive();
        var clickedAway = !hovered && (ImGui.IsMouseClicked(ImGuiMouseButton.Left) || ImGui.IsMouseClicked(ImGuiMouseButton.Right));

        if (GUI.InputCommitted())
        {
            Comments?.Set(EditCommentFile, EditCommentBlock, CommentText);
            EndCommentEdit(false);
        }
        else if (ImGui.IsItemDeactivated())
        {
            if (ImGui.IsKeyPressed(ImGuiKey.Escape, false))
            {
                EndCommentEdit(false);
            }
            else if (clickedAway)
            {
                EndCommentEdit(false);
            }
            else
            {
                // Focus taken away without the user leaving (a closing menu hands focus back to its window): take it back
                FocusComment = true;
            }
        }
        else if (!active && !focusing && clickedAway)
        {
            // Never focused (or focus didn't take), and the user clicked elsewhere: nothing was typed
            EndCommentEdit(false);
        }

        var hint = LOC.Get("ESD_Comment_Hint");
        var hintPos = new Vector2(min.X, max.Y + 2f);
        drawList.AddText(hintPos, ImGui.GetColorU32(ImGuiCol.TextDisabled), hint);
        return hintPos.Y + lineH;
    }

    /// <summary>The text's first line, cut to fit a width; cut is true when anything was left out</summary>
    private static string FirstLine(string text, float width, out bool cut)
    {
        var nl = text.IndexOfAny(new[] { '\r', '\n' });
        var line = nl >= 0 ? text[..nl] : text;
        cut = nl >= 0 && text[nl..].Trim().Length > 0;

        var ellipsis = ImGui.CalcTextSize("…").X;
        if (ImGui.CalcTextSize(line).X <= width - (cut ? ellipsis : 0f))
            return line;

        cut = true;
        var lo = 0;
        var hi = line.Length;
        while (lo < hi)
        {
            var mid = (lo + hi + 1) / 2;
            if (ImGui.CalcTextSize(line[..mid]).X <= width - ellipsis)
                lo = mid;
            else
                hi = mid - 1;
        }
        return line[..lo].TrimEnd();
    }

    private static Vector4 ConditionColor(EsdRow row) =>
        row.Branch?.Label == EsdBranchLabel.CallDone ? EsdFormat.Darken(EsdFormat.CallColor, 0.85f)
        : EsdExpr.IsAlways(row.Condition.Evaluator) ? EsdFormat.AlwaysColor : EsdFormat.ConditionColor;

    /// <summary>
    /// The block's button: selects on click, follows on double-click, offers the edit menu on right-click. Returns
    /// whether it's hovered, and whether it was clicked this frame (the chip under the click is found after drawing).
    /// </summary>
    private unsafe (bool Hovered, bool Clicked) BlockButton(EsdRow row, Vector2 min, Vector2 max, string id)
    {
        ImGui.SetCursorScreenPos(min);
        ImGui.InvisibleButton(id, max - min);

        var hovered = ImGui.IsItemHovered();
        var clicked = ImGui.IsItemClicked();

        // Drag a command onto another command (before it), a state (end of its entry list) or a transition (end of
        // its pass list)
        if (row.Kind == EsdRowKind.Command && ImGui.BeginDragDropSource())
        {
            DragRow = row;
            byte dummy = 0;
            ImGui.SetDragDropPayload(CommandPayload, &dummy, 1);
            ImGui.Text(LOC.Get("ESD_Edit_Drag_Command", EsdFormat.CommandName(Catalog, row.Command)));
            ImGui.EndDragDropSource();
        }

        if (row.Kind is EsdRowKind.Command or EsdRowKind.State or EsdRowKind.Condition && ImGui.BeginDragDropTarget())
        {
            var payload = ImGui.AcceptDragDropPayload(CommandPayload);
            if (!payload.IsNull && DragRow != null)
            {
                var (list, index) = EsdEditCommands.DropTarget(row);
                if (list != null)
                    View.Commands.MoveCommandTo(DragRow, list, index, row.StateId);
                DragRow = null;
            }

            var fromPalette = ImGui.AcceptDragDropPayload(EsdPaletteTool.CommandPayload);
            if (!fromPalette.IsNull && View.ToolWindow.PaletteTool.DragCommand is { } make)
            {
                View.Commands.DropCommand(row, make());
                View.ToolWindow.PaletteTool.DragCommand = null;
            }
            ImGui.EndDragDropTarget();
        }

        if (clicked)
            View.Selection.SelectRow(row);

        if (hovered && ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left))
            Follow(row);

        if (ImGui.BeginPopupContextItem($"{id}_menu"))
        {
            if (!View.Selection.IsSelected(row))
                View.Selection.SelectRow(row);
            View.Commands.ContextMenu(row);
            ImGui.EndPopup();
        }

        return (hovered, clicked);
    }

    private void Outline(ImDrawListPtr drawList, EsdRow row, Vector2 min, Vector2 max, float rounding, ImDrawFlags flags)
    {
        var item = row.Kind == EsdRowKind.Command ? (object)row.Command : row.Condition;

        if (View.Selection.IsSelected(row))
            drawList.AddRect(min, max, ImGui.GetColorU32(new Vector4(1, 1, 1, 1)), rounding, flags, 2f);
        else if (item != null && ProblemItems.Contains(item))
            drawList.AddRect(min, max, ImGui.GetColorU32(UI.Current.ImGui_Invalid_Text_Color), rounding, flags, 2f);
    }

    /// <summary>
    /// After a block is drawn, while a palette expression is dragged over it: highlights the value chip (or, for a
    /// transition, the block) it would go into, and drops it there on release
    /// </summary>
    private void ExprDrop(ImDrawListPtr drawList, List<ChipHit> hits, Vector2 min, Vector2 max, ESD.Condition cond, ESD.CommandCall cmd)
    {
        var palette = View.ToolWindow.PaletteTool;
        if (!palette.DraggingExpr)
            return;

        var m = ImGui.GetMousePos();
        bool Inside(Vector2 a, Vector2 b) => m.X >= a.X && m.X <= b.X && m.Y >= a.Y && m.Y <= b.Y;
        // The drag source is the active item, so hover has to look past it
        if (!Inside(min, max) || !ImGui.IsWindowHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem))
            return;

        var hit = hits.LastOrDefault(h => h.Node != null && Inside(h.Min, h.Max));
        var highlight = ImGui.GetColorU32(new Vector4(1f, 0.85f, 0.2f, 1f));
        if (hit != null)
            drawList.AddRect(hit.Min, hit.Max, highlight, (hit.Max.Y - hit.Min.Y) * 0.5f, ImDrawFlags.None, 2f);
        else if (cmd == null && cond != null)
            drawList.AddRect(min, max, highlight, 4f, ImDrawFlags.None, 2f);
        else
            return;

        if (!ImGui.IsMouseReleased(ImGuiMouseButton.Left))
            return;

        if (hit != null)
            View.Commands.DropExpression(hit.Arg >= 0 ? null : cond, cmd, hit.Arg, hit.Path, palette.DragExpr, palette.DragWrapOp);
        else
            View.Commands.DropExpression(cond, null, -1, null, palette.DragExpr, palette.DragWrapOp);
        palette.EndExprDrag();
    }

    /// <summary>After a block is drawn: a click on one of its chips opens that chip's editor</summary>
    private void ClickChip(List<ChipHit> hits, bool clicked, ESD.Condition cond, ESD.CommandCall cmd)
    {
        if (!clicked)
            return;

        var m = ImGui.GetMousePos();
        var hit = hits.LastOrDefault(h => m.X >= h.Min.X && m.X <= h.Max.X && m.Y >= h.Min.Y && m.Y <= h.Max.Y);
        if (hit == null)
            return;

        if (hit.Node == null)
        {
            // A transition's target chip
            TargetCondition = cond;
            OpenTargetPopup = true;
            return;
        }

        EditCondition = cond;
        EditCommand = cmd;
        EditArg = hit.Arg;
        EditPath = hit.Path;
        EditNode = hit.Node;
        EditArgDef = hit.ArgDef;
        EditText = hit.Node.Kind switch
        {
            EsdExprKind.Int => hit.Node.IntValue.ToString(),
            EsdExprKind.String => hit.Node.StringValue ?? "",
            _ => EsdFormat.Number(hit.Node.FloatValue)
        };
        OpenLiteralPopup = true;
    }

    private void DrawPopups()
    {
        if (OpenLiteralPopup)
        {
            ImGui.OpenPopup("##esdLiteralPopup");
            OpenLiteralPopup = false;
        }

        if (ImGui.BeginPopup("##esdLiteralPopup"))
        {
            DrawLiteralPopup();
            ImGui.EndPopup();
        }

        if (OpenTargetPopup)
        {
            ImGui.OpenPopup("##esdTargetPopup");
            OpenTargetPopup = false;
        }

        if (ImGui.BeginPopup("##esdTargetPopup"))
        {
            DrawTargetPopup();
            ImGui.EndPopup();
        }

        if (OpenTextPopup)
        {
            ImGui.OpenPopup("##esdTextPopup");
            OpenTextPopup = false;
        }

        if (ImGui.BeginPopup("##esdTextPopup"))
        {
            DrawTextPopup();
            ImGui.EndPopup();
        }

        // Right-click on empty space: add a state at the end
        if (View.Selection.Machine != null && ImGui.BeginPopupContextWindow("##esdStatesMenu", ImGuiPopupFlags.MouseButtonRight | ImGuiPopupFlags.NoOpenOverItems))
        {
            if (ImGui.MenuItem(LOC.Get("ESD_Edit_Add_State")))
                View.Commands.AddState(View.Selection.Machine.Keys.Max());
            GUI.Tooltip(LOC.Get("ESD_Edit_Add_State_TT"));
            ImGui.EndPopup();
        }
    }

    /// <summary>Opens the text editor on a condition's test, or on one arg of a command</summary>
    public void OpenTextEditor(ESD.Condition cond, ESD.CommandCall cmd, int arg)
    {
        TextCondition = cmd == null ? cond : null;
        TextCommand = cmd;
        TextArg = arg;
        var bytes = TextBytes;
        var node = bytes != null ? EsdExpr.Decode(bytes) : null;
        TextValue = node != null ? EsdExprText.Format(node, Catalog) : "";
        OpenTextPopup = true;
    }

    private byte[] TextBytes => TextCommand != null
        ? (TextArg >= 0 && TextArg < TextCommand.Arguments.Count ? TextCommand.Arguments[TextArg] : null)
        : TextCondition?.Evaluator;

    private void DrawTextPopup()
    {
        var old = TextBytes;
        if (old == null)
        {
            ImGui.CloseCurrentPopup();
            return;
        }

        var cat = Catalog;
        ImGui.TextDisabled(LOC.Get(TextCommand != null ? "ESD_Text_Header_Arg" : "ESD_Text_Header_Test"));

        ImGui.SetNextItemWidth(520f * DPI.UIScale());
        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();
        ImGui.InputText("##esdExprText", ref TextValue, 4096);

        // Leaving the field after an edit applies it, unless the click that left it was on a suggestion (below)
        var committed = GUI.InputCommitted();

        // Live check: the error and where, or what it compiles to
        var bytes = EsdExprText.Recompile(old, TextValue, cat, out var error);
        if (bytes == null)
        {
            var at = Math.Clamp(error.Position, 0, TextValue.Length);
            GUI.WrappedTextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get(error.Message) + "  " + LOC.Get("ESD_Text_At", at + 1));
            if (at < TextValue.Length)
                ImGui.TextDisabled($"…{TextValue[at..Math.Min(TextValue.Length, at + 24)]}");
        }
        else
        {
            var same = bytes.AsSpan().SequenceEqual(old);
            ImGui.TextDisabled(same ? LOC.Get("ESD_Text_Unchanged") : LOC.Get("ESD_Text_Compiles", bytes.Length));
            if (!same && TextCondition != null && EsdLayout_IsShared(TextCondition))
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_Edit_Shared_Warning"));
        }

        // Functions whose name contains the word being typed: a click puts the call in its place
        if (cat != null)
        {
            var end = TextValue.Length;
            var start = end;
            while (start > 0 && (char.IsLetterOrDigit(TextValue[start - 1]) || TextValue[start - 1] == '_'))
                start--;
            var word = TextValue[start..end];
            if (word.Length >= 2 && !char.IsDigit(word[0]))
            {
                var matches = cat.Functions.Values
                    .Where(f => f.Name != null && f.Name.Contains(word, StringComparison.OrdinalIgnoreCase) && EsdExprText.FunctionName(cat, f.Id) == f.Name)
                    .OrderBy(f => f.Name.StartsWith(word, StringComparison.OrdinalIgnoreCase) ? 0 : 1).ThenBy(f => f.Name)
                    .Take(8).ToList();
                foreach (var f in matches)
                {
                    if (ImGui.Selectable($"{f.Name}({string.Join(", ", f.Args.Select(a => a.Name))})##esdTextFn{f.Id}", false, ImGuiSelectableFlags.NoAutoClosePopups))
                        TextValue = TextValue[..start] + f.Name + "(";
                    if (ImGui.IsItemActive())
                        committed = false;
                    if (ImGui.IsItemHovered() && !string.IsNullOrEmpty(f.Comment))
                        GUI.Tooltip(f.Comment);
                }
            }
        }

        ImGui.TextDisabled(LOC.Get("ESD_Text_Hint"));

        if (committed && bytes != null)
        {
            if (TextCommand != null)
                View.Commands.SetArgument(TextCommand, TextArg, bytes);
            else
                View.Commands.SetEvaluator(TextCondition, bytes);
            ImGui.CloseCurrentPopup();
        }
    }

    private byte[] EditBytes => EditCommand != null
        ? (EditArg >= 0 && EditArg < EditCommand.Arguments.Count ? EditCommand.Arguments[EditArg] : null)
        : EditCondition?.Evaluator;

    private void CommitLiteral(long? i = null, double? f = null, string s = null)
    {
        var bytes = EditBytes;
        if (bytes == null || EditPath == null)
            return;

        var updated = EsdEdits.SetLiteral(bytes, EditPath, i, f, s);
        if (updated == null)
            return;

        if (EditCommand != null)
            View.Commands.SetArgument(EditCommand, EditArg, updated);
        else
            View.Commands.SetEvaluator(EditCondition, updated);
    }

    private void DrawLiteralPopup()
    {
        if (EditNode == null || EditBytes == null)
        {
            ImGui.CloseCurrentPopup();
            return;
        }

        var cat = Catalog;
        ImGui.Text(EditArgDef != null ? $"{EditArgDef.Name}" : LOC.Get("ESD_Edit_Value"));
        if (EditArgDef != null)
        {
            ImGui.SameLine();
            ImGui.TextDisabled(EditArgDef.Role != null ? $"{EditArgDef.Type} · {EditArgDef.Role}" : EditArgDef.Type);
        }

        // What the value refers to, with its links (P5)
        if (EditNode.Kind == EsdExprKind.Int)
        {
            var (role, def, sel) = View.Links.RoleAt(EditBytes, EditPath, EditCommand, EditArg, cat);
            if (role.Kind != EsdRoleKind.None && View.Links.Describe(role, EditNode.IntValue, def, sel, cat) is { } about)
            {
                ImGui.TextColored(UI.Current.ImGui_AliasName_Text, $"{Icons.Link} {about}");
                // Hover: what it is and the hint; Ctrl+click: go to it; right-click: every action
                RefUi.Item(View.Project, View.Links.Targets(role, EditNode.IntValue, def, sel, cat), "esdLiteralRef");
                View.Links.Buttons("esdLiteralLink", role, EditNode.IntValue, def, sel, cat);
            }
        }

        // An enum arg: its values to pick from
        var e = EditArgDef?.Enum != null ? cat?.FindEnum(EditArgDef.Enum) : null;
        var comboClicked = false;
        if (e != null && EditNode.Kind == EsdExprKind.Int)
        {
            ImGui.SetNextItemWidth(220f * DPI.UIScale());
            var current = e.ValueName(EditNode.IntValue) ?? EditNode.IntValue.ToString();
            var comboOpen = ImGui.BeginCombo("##esdEnumValue", current);

            // Opening the combo leaves the text field: pick from the combo rather than apply the typed text
            comboClicked = ImGui.IsItemActive();

            if (comboOpen)
            {
                foreach (var (value, name) in e.Values.OrderBy(v => v.Key))
                {
                    if (ImGui.Selectable($"{name} ({value})", value == EditNode.IntValue))
                    {
                        CommitLiteral(i: value);
                        ImGui.CloseCurrentPopup();
                    }
                }
                ImGui.EndCombo();
            }
        }

        ImGui.SetNextItemWidth(220f * DPI.UIScale());
        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();

        ImGui.InputText("##esdLiteralText", ref EditText, 256);

        // Leaving the field after an edit applies it
        if (GUI.InputCommitted() && !comboClicked)
        {
            var ok = EditNode.Kind switch
            {
                EsdExprKind.Int => ParseInt(EditText, out var v) && Commit(() => CommitLiteral(i: v)),
                EsdExprKind.Float or EsdExprKind.Double => double.TryParse(EditText, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var d) && Commit(() => CommitLiteral(f: d)),
                EsdExprKind.String => Commit(() => CommitLiteral(s: EditText)),
                _ => false
            };

            if (ok)
                ImGui.CloseCurrentPopup();
        }

        var hint = EditNode.Kind switch
        {
            EsdExprKind.Int => LOC.Get("ESD_Edit_Int_Hint"),
            EsdExprKind.Float or EsdExprKind.Double => LOC.Get("ESD_Edit_Float_Hint"),
            _ => LOC.Get("ESD_Edit_String_Hint")
        };
        ImGui.TextDisabled(hint);

        if (EditCondition != null && EditCommand == null && EsdLayout_IsShared(EditCondition))
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_Edit_Shared_Warning"));
    }

    private static bool Commit(Action a) { a(); return true; }

    private bool EsdLayout_IsShared(ESD.Condition c) => Rows.Any(r => r.Kind == EsdRowKind.Condition && ReferenceEquals(r.Condition, c) && r.SharedCount > 1);

    /// <summary>A whole number in decimal or 0x hex, within the s32 range bytecode holds</summary>
    private static bool ParseInt(string text, out long value)
    {
        text = text.Trim();
        var ok = text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            ? long.TryParse(text[2..], System.Globalization.NumberStyles.HexNumber, null, out value)
            : long.TryParse(text, out value);
        return ok && value >= int.MinValue && value <= int.MaxValue;
    }

    private void DrawTargetPopup()
    {
        var machine = View.Selection.Machine;
        if (TargetCondition == null || machine == null)
        {
            ImGui.CloseCurrentPopup();
            return;
        }

        ImGui.TextDisabled(LOC.Get("ESD_Edit_Target_Header"));
        ImGui.BeginChild("##esdTargetList", new Vector2(220f * DPI.UIScale(), Math.Min(300f * DPI.UIScale(), (machine.Count + 1) * ImGui.GetTextLineHeightWithSpacing() + 8f * DPI.UIScale())));

        foreach (var id in machine.Keys.OrderBy(k => k))
        {
            var file = View.Selection.SelectedFile;
            var label = LOC.Get("ESD_States_State_Title", id);
            if (file != null && View.Selection.SelectedMachine is long m && file.StateNames.TryGetValue((m, id), out var name))
                label += $"  {name}";

            if (ImGui.Selectable($"{label}##esdTarget{id}", TargetCondition.TargetState == id))
            {
                View.Commands.SetTarget(TargetCondition, id);
                ImGui.CloseCurrentPopup();
            }
        }

        if (TargetCondition.Subconditions.Count > 0 && ImGui.Selectable(LOC.Get("ESD_Edit_Target_None"), TargetCondition.TargetState == null))
        {
            View.Commands.SetTarget(TargetCondition, null);
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndChild();
    }

    private void DrawState(ImDrawListPtr drawList, EsdRow row, Vector2 min, Vector2 max, float lineH, float padY)
    {
        var (hovered, _) = BlockButton(row, min, max, $"##esdState{row.StateId}");

        var isStart = row.StateId == StartId;
        var color = isStart ? EsdFormat.StartStateColor : EsdFormat.StateColor;
        if (hovered)
            color = EsdFormat.Darken(color, 1.15f);

        drawList.AddRectFilled(min, max, ImGui.GetColorU32(color), 10f, ImDrawFlags.RoundCornersTop);
        Outline(drawList, row, min, max, 10f, ImDrawFlags.RoundCornersTop);

        drawList.PushClipRect(min, max, true);

        var pos = new Vector2(min.X + 10f, min.Y + (max.Y - min.Y - lineH) * 0.5f);
        var title = LOC.Get("ESD_States_State_Title", row.StateId);
        drawList.AddText(pos, ImGui.GetColorU32(new Vector4(1, 1, 1, 1)), title);
        pos.X += ImGui.CalcTextSize(title).X + 10f;

        var file = View.Selection.SelectedFile;
        if (file != null && View.Selection.SelectedMachine is long m && file.StateNames.TryGetValue((m, row.StateId), out var name))
        {
            drawList.AddText(pos, ImGui.GetColorU32(UI.Current.ImGui_AliasName_Text), name);
            pos.X += ImGui.CalcTextSize(name).X + 10f;
        }

        var chipH = lineH + 2f;
        var chipY = min.Y + (max.Y - min.Y - chipH) * 0.5f;

        if (isStart)
            pos.X = TextChip(drawList, new Vector2(pos.X, chipY), LOC.Get("ESD_States_Start_Chip"), EsdFormat.TargetChipColor, true, chipH) + 6f;

        if (Unreached.Contains(row.StateId))
            pos.X = TextChip(drawList, new Vector2(pos.X, chipY), LOC.Get("ESD_States_Unreached_Chip"), new Vector4(0.95f, 0.65f, 0.35f, 1f), true, chipH) + 6f;

        var chipTip = CodeChips(drawList, row, pos.X, chipY, chipH);

        drawList.PopClipRect();

        if (hovered)
        {
            var s = row.State;
            var tip = row.Step != null && !isStart
                ? LOC.Get("ESD_Code_Placed_TT", row.StateId, s.EntryCommands.Count, s.WhileCommands.Count, s.ExitCommands.Count, s.Conditions.Count)
                : LOC.Get(isStart ? "ESD_States_State_Start_TT" : "ESD_States_State_TT", s.EntryCommands.Count, s.WhileCommands.Count, s.ExitCommands.Count, s.Conditions.Count);
            GUI.Tooltip(chipTip != null ? tip + "\n" + chipTip : tip);
        }
    }

    /// <summary>The code view's chips for a state (loop / waits / stops); returns their tooltip lines, or null</summary>
    private string CodeChips(ImDrawListPtr drawList, EsdRow row, float x, float chipY, float chipH)
    {
        var step = row.Step;
        if (step == null)
            return null;

        var lines = new List<string>();
        var chipColor = new Vector4(0.85f, 0.85f, 0.90f, 1f);

        void Add(string chip, string tip)
        {
            x = TextChip(drawList, new Vector2(x, chipY), LOC.Get(chip), chipColor, true, chipH) + 6f;
            lines.Add(LOC.Get(tip));
        }

        if (step.LoopHead)
            Add("ESD_Code_Loop_Chip", "ESD_Code_Loop_TT");
        if (step.Waits)
            Add("ESD_Code_Waits_Chip", "ESD_Code_Waits_TT");
        if (step.Stops)
            Add("ESD_Code_Stops_Chip", "ESD_Code_Stops_TT");

        return lines.Count > 0 ? string.Join("\n", lines) : null;
    }

    /// <summary>The code view's hat block: the machine as a function, with the args it reads</summary>
    private void DrawFunction(ImDrawListPtr drawList, EsdRow row, Vector2 min, Vector2 max, float lineH)
    {
        var id = View.Selection.SelectedMachine ?? 0;
        drawList.AddRectFilled(min, max, ImGui.GetColorU32(EsdFormat.Darken(EsdFormat.CallColor, 0.8f)), 10f, ImDrawFlags.RoundCornersTop);
        drawList.PushClipRect(min, max, true);

        var chipH = lineH + 2f;
        var chipY = min.Y + (max.Y - min.Y - chipH) * 0.5f;
        var pos = new Vector2(min.X + 10f, min.Y + (max.Y - min.Y - lineH) * 0.5f);

        var title = LOC.Get("ESD_Code_Function", EsdFormat.MachineLabel(View.Selection.SelectedFile, id));
        drawList.AddText(pos, ImGui.GetColorU32(new Vector4(1, 1, 1, 1)), title);
        var x = pos.X + ImGui.CalcTextSize(title).X + 10f;

        if (row.Args == 0)
            drawList.AddText(new Vector2(x, pos.Y), ImGui.GetColorU32(new Vector4(1, 1, 1, 0.6f)), LOC.Get("ESD_Code_No_Args"));
        for (var i = 0; i < row.Args; i++)
            x = TextChip(drawList, new Vector2(x, chipY), $"arg{i}", EsdFormat.ArgChipColor, true, chipH) + 5f;

        drawList.PopClipRect();

        if (ImGui.IsMouseHoveringRect(min, max) && ImGui.IsWindowHovered())
            GUI.Tooltip(LOC.Get("ESD_Code_Function_TT", EsdLayout.MachineLabel(id), row.Args));
    }

    /// <summary>A state drawn inside the one transition reaching it: a small pill, so its commands read as that branch's code</summary>
    private void DrawInlineState(ImDrawListPtr drawList, EsdRow row, Vector2 min, Vector2 max, float lineH, float x1)
    {
        var title = LOC.Get("ESD_States_State_Title", row.StateId);
        var file = View.Selection.SelectedFile;
        string name = null;
        if (file != null && View.Selection.SelectedMachine is long m && file.StateNames.TryGetValue((m, row.StateId), out var n))
            name = n;

        // Measure the pill: title, name, then the chips
        var chipH = lineH;
        var width = ImGui.CalcTextSize(title).X + 16f + (name != null ? ImGui.CalcTextSize(name).X + 8f : 0f);
        var step = row.Step;
        foreach (var (on, key) in new[] { (step.LoopHead, "ESD_Code_Loop_Chip"), (step.Waits, "ESD_Code_Waits_Chip"), (step.Stops, "ESD_Code_Stops_Chip") })
            if (on)
                width += ImGui.CalcTextSize(LOC.Get(key)).X + 16f;

        var pillMax = new Vector2(Math.Min(min.X + width, x1), max.Y - 2f);
        var (hovered, _) = BlockButton(row, min, pillMax, $"##esdState{row.StateId}");

        var color = EsdFormat.Darken(EsdFormat.StateColor, hovered ? 0.95f : 0.8f);
        drawList.AddRectFilled(min, pillMax, ImGui.GetColorU32(color), 6f);
        Outline(drawList, row, min, pillMax, 6f, ImDrawFlags.RoundCornersAll);

        drawList.PushClipRect(min, pillMax, true);
        var pos = new Vector2(min.X + 8f, min.Y + (pillMax.Y - min.Y - lineH) * 0.5f);
        drawList.AddText(pos, ImGui.GetColorU32(new Vector4(1, 1, 1, 0.85f)), title);
        pos.X += ImGui.CalcTextSize(title).X + 8f;
        if (name != null)
        {
            drawList.AddText(pos, ImGui.GetColorU32(UI.Current.ImGui_AliasName_Text), name);
            pos.X += ImGui.CalcTextSize(name).X + 8f;
        }
        var chipTip = CodeChips(drawList, row, pos.X, min.Y + (pillMax.Y - min.Y - chipH) * 0.5f, chipH);
        drawList.PopClipRect();

        if (hovered)
        {
            var s = row.State;
            var tip = LOC.Get("ESD_Code_Inline_TT", row.StateId, s.EntryCommands.Count, s.WhileCommands.Count, s.ExitCommands.Count, s.Conditions.Count);
            GUI.Tooltip(chipTip != null ? tip + "\n" + chipTip : tip);
        }
    }

    private void DrawSection(ImDrawListPtr drawList, EsdRow row, Vector2 min, float lineH)
    {
        var text = EsdFormat.ListName(row.List);
        var max = new Vector2(min.X + ImGui.CalcTextSize(text).X + 16f, min.Y + lineH + 2f);
        drawList.AddRectFilled(min, max, ImGui.GetColorU32(EsdFormat.SectionColor), 3f);
        drawList.AddText(new Vector2(min.X + 8f, min.Y + 1f), ImGui.GetColorU32(new Vector4(1, 1, 1, 0.9f)), text);
    }

    private void DrawCommand(ImDrawListPtr drawList, EsdRow row, Vector2 min, Vector2 max, float lineH, float padY)
    {
        var cat = Catalog;
        var c = row.Command;
        var kind = EsdLayout.KindOf(c);
        var def = kind == EsdCommandKind.Game ? cat?.Command(c.CommandBank, c.CommandID) : null;

        var (hovered, clicked) = BlockButton(row, min, max, $"##esdCmd{row.StateId}_{row.GetHashCode()}");
        var hits = new List<ChipHit>();

        var color = kind switch
        {
            EsdCommandKind.CallMachine => EsdFormat.CallColor,
            EsdCommandKind.Return => EsdFormat.ReturnColor,
            EsdCommandKind.Game when def != null => EsdFormat.CommandColor,
            _ => EsdFormat.UnknownCommandColor
        };
        if (hovered)
            color = EsdFormat.Darken(color, 1.15f);

        drawList.AddRectFilled(min, max, ImGui.GetColorU32(color), 4f);
        Outline(drawList, row, min, max, 4f, ImDrawFlags.None);

        drawList.PushClipRect(min, max, true);

        var chipH = lineH + 2f;
        var y = min.Y + (max.Y - min.Y - lineH) * 0.5f;
        var chipY = min.Y + (max.Y - min.Y - chipH) * 0.5f;
        var x = min.X + 8f;

        var name = EsdFormat.CommandName(cat, c);
        drawList.AddText(new Vector2(x, y), ImGui.GetColorU32(new Vector4(1, 1, 1, 1)), name);
        x += ImGui.CalcTextSize(name).X + 8f;

        // A call to a machine the file doesn't have
        if (kind == EsdCommandKind.CallMachine && View.Selection.SelectedFile?.Esd?.StateGroups.ContainsKey(c.CommandID) == false)
            x = TextChip(drawList, new Vector2(x, chipY), LOC.Get("ESD_States_Missing_Chip"), UI.Current.ImGui_Invalid_Text_Color, true, chipH) + 6f;

        var names = IdNames;
        for (var i = 0; i < c.Arguments.Count; i++)
        {
            var argDef = def != null && i < def.Args.Count ? def.Args[i] : null;
            var node = EsdExpr.Decode(c.Arguments[i]);
            x = node != null
                ? Chip(drawList, new Vector2(x, chipY), node, cat, argDef, 0, chipH, true, new List<int>(), hits, i, names,
                    CommandArgName(names, c, def, i, node)) + 5f
                : TextChip(drawList, new Vector2(x, chipY), $"<{EsdFormat.Hex(c.Arguments[i])}>", EsdFormat.StatusChipColor, false, chipH) + 5f;
        }

        drawList.PopClipRect();

        ExprDrop(drawList, hits, min, max, null, c);
        ClickChip(hits, clicked, null, c);

        if (hovered)
            CommandTooltip(cat, c, def, kind);
    }

    private void DrawCondition(ImDrawListPtr drawList, EsdRow row, Vector2 min, Vector2 max, float lineH, float padY)
    {
        var cat = Catalog;
        var c = row.Condition;

        var (hovered, clicked) = BlockButton(row, min, max, $"##esdCond{row.StateId}_{row.GetHashCode()}");
        var hits = new List<ChipHit>();

        var color = ConditionColor(row);
        if (hovered)
            color = EsdFormat.Darken(color, 1.15f);

        var flags = row.EndRow >= 0 ? ImDrawFlags.RoundCornersTop | ImDrawFlags.RoundCornersBottomRight : ImDrawFlags.RoundCornersAll;
        drawList.AddRectFilled(min, max, ImGui.GetColorU32(color), 4f, flags);
        Outline(drawList, row, min, max, 4f, flags);

        drawList.PushClipRect(min, max, true);

        var chipH = lineH + 2f;
        var y = min.Y + (max.Y - min.Y - lineH) * 0.5f;
        var chipY = min.Y + (max.Y - min.Y - chipH) * 0.5f;
        var x = min.X + 8f;
        var white = ImGui.GetColorU32(new Vector4(1, 1, 1, 1));

        var always = EsdExpr.IsAlways(c.Evaluator);
        var branch = row.Branch;
        var label = branch != null ? CodeLabel(branch.Label) : LOC.Get(always ? "ESD_States_Always" : "ESD_States_If");
        drawList.AddText(new Vector2(x, y), white, label);
        x += ImGui.CalcTextSize(label).X + 8f;

        // The code view leaves out the test of "always" and of a call's done test: the label says it
        if (branch != null && (always || branch.Label == EsdBranchLabel.CallDone))
        {
        }
        else if (!always)
        {
            var node = EsdExpr.Decode(c.Evaluator);
            x = node != null
                ? Chip(drawList, new Vector2(x, chipY), node, cat, null, 0, chipH, true, new List<int>(), hits, -1, IdNames) + 8f
                : TextChip(drawList, new Vector2(x, chipY), $"<{EsdFormat.Hex(c.Evaluator)}>", EsdFormat.StatusChipColor, false, chipH) + 8f;
        }

        if (branch != null && c.TargetState is long codeTarget)
        {
            // Code view: an inlined target is the block's content; anything else is a jump chip (a click picks another)
            var (chip, chipColor) = branch.Flow switch
            {
                // Just an arrow: the target's pill is right below, but the chip still takes a click to retarget
                EsdFlow.Inline => (Icons.ArrowDown, new Vector4(0.70f, 0.70f, 0.74f, 1f)),
                EsdFlow.Next => (LOC.Get("ESD_Code_Next_Chip", codeTarget, Icons.ArrowDown), new Vector4(0.80f, 0.80f, 0.82f, 1f)),
                EsdFlow.Forward => (LOC.Get("ESD_Code_Forward_Chip", codeTarget, Icons.ArrowRight), EsdFormat.TargetChipColor),
                EsdFlow.Repeat => (LOC.Get("ESD_Code_Repeat_Chip", codeTarget, Icons.Repeat), new Vector4(0.80f, 0.90f, 0.75f, 1f)),
                EsdFlow.Goto => (LOC.Get("ESD_Code_Goto_Chip", codeTarget), new Vector4(0.95f, 0.65f, 0.35f, 1f)),
                EsdFlow.Missing => (LOC.Get("ESD_States_State_Title", codeTarget), UI.Current.ImGui_Invalid_Text_Color),
                _ => (null, default)
            };

            if (chip != null)
            {
                var chipX = x;
                x = TextChip(drawList, new Vector2(x, chipY), chip, chipColor, true, chipH) + 8f;
                hits.Add(new ChipHit { Min = new Vector2(chipX, chipY), Max = new Vector2(x - 8f, chipY + chipH) });
            }
        }
        else if (c.TargetState is long target)
        {
            var arrow = LOC.Get("ESD_States_Goes_To");
            drawList.AddText(new Vector2(x, y), white, arrow);
            x += ImGui.CalcTextSize(arrow).X + 6f;

            // Red when the machine has no such state; a click picks another
            var missing = View.Selection.Machine?.ContainsKey(target) == false;
            var chipX = x;
            x = TextChip(drawList, new Vector2(x, chipY), LOC.Get("ESD_States_State_Title", target),
                missing ? UI.Current.ImGui_Invalid_Text_Color : EsdFormat.TargetChipColor, true, chipH) + 8f;
            hits.Add(new ChipHit { Min = new Vector2(chipX, chipY), Max = new Vector2(x - 8f, chipY + chipH) });
        }
        else if (c.Subconditions.Count > 0 && branch == null)
        {
            var then = LOC.Get("ESD_States_Then");
            drawList.AddText(new Vector2(x, y), ImGui.GetColorU32(new Vector4(1, 1, 1, 0.75f)), then);
            x += ImGui.CalcTextSize(then).X + 8f;
        }

        if (row.SharedCount > 1)
            TextChip(drawList, new Vector2(x, chipY), LOC.Get("ESD_States_Shared_Chip", row.SharedCount), EsdFormat.SharedChipColor, true, chipH);

        drawList.PopClipRect();

        ExprDrop(drawList, hits, min, max, c, null);
        ClickChip(hits, clicked, c, null);

        if (hovered)
        {
            var text = branch?.Label == EsdBranchLabel.CallDone ? LOC.Get("ESD_Code_Call_Done_TT")
                : always ? LOC.Get("ESD_States_Always_TT") : EsdFormat.ExprText(cat, c.Evaluator);
            var lines = new List<string> { text };
            if (branch != null && c.TargetState is long ct)
                lines.Add(branch.Flow switch
                {
                    EsdFlow.Inline => LOC.Get("ESD_Code_Inline_Target_TT", ct),
                    EsdFlow.Next => LOC.Get("ESD_Code_Next_TT", ct),
                    EsdFlow.Repeat => LOC.Get("ESD_Code_Repeat_TT", ct),
                    EsdFlow.Goto => LOC.Get("ESD_Code_Goto_TT", ct),
                    _ => LOC.Get("ESD_Code_Forward_TT", ct)
                });
            else if (c.TargetState is long t)
                lines.Add(LOC.Get("ESD_States_Goes_To_TT", t));
            else if (c.Subconditions.Count > 0)
                lines.Add(LOC.Get("ESD_States_Then_TT"));
            if (row.SharedCount > 1)
                lines.Add(LOC.Get("ESD_States_Shared_TT", row.SharedCount));
            GUI.Tooltip(string.Join("\n", lines));
        }
    }

    private static string CodeLabel(EsdBranchLabel label) => label switch
    {
        EsdBranchLabel.If => LOC.Get("ESD_Code_If"),
        EsdBranchLabel.ElseIf => LOC.Get("ESD_Code_Else_If"),
        EsdBranchLabel.Else => LOC.Get("ESD_Code_Else"),
        EsdBranchLabel.When => LOC.Get("ESD_Code_When"),
        EsdBranchLabel.Then => LOC.Get("ESD_Code_Then"),
        EsdBranchLabel.GoTo => LOC.Get("ESD_Code_Go_To"),
        _ => LOC.Get("ESD_Code_Call_Done")
    };

    private void CommandTooltip(EsdKindCatalog cat, ESD.CommandCall c, EsdCallDef def, EsdCommandKind kind)
    {
        var lines = new List<string> { $"{c.CommandBank}:{c.CommandID}  {EsdFormat.CommandName(cat, c)}" };

        switch (kind)
        {
            case EsdCommandKind.CallMachine:
                lines.Add(LOC.Get("ESD_States_Call_TT"));
                break;
            case EsdCommandKind.Return:
                lines.Add(LOC.Get("ESD_States_Return_TT"));
                break;
            case EsdCommandKind.Game when def == null:
                lines.Add(LOC.Get(cat == null ? "ESD_States_No_Catalogue_TT" : "ESD_States_Unknown_Command_TT"));
                break;
            case EsdCommandKind.Other:
                lines.Add(LOC.Get("ESD_States_Other_Bank_TT"));
                break;
        }

        if (!string.IsNullOrEmpty(def?.Comment))
            lines.Add(def.Comment);

        for (var i = 0; i < c.Arguments.Count; i++)
        {
            var argDef = def != null && i < def.Args.Count ? def.Args[i] : null;
            var node = EsdExpr.Decode(c.Arguments[i]);
            var value = node != null ? EsdFormat.ArgText(cat, def, i, node, IdNames, CommandArgValue(c)) : $"<{EsdFormat.Hex(c.Arguments[i])}>";
            lines.Add(argDef != null ? $"  {argDef.Name} ({argDef.Type}): {value}" : $"  arg{i}: {value}");
        }

        if (def != null && (c.Arguments.Count < def.RequiredArgs || c.Arguments.Count > def.Args.Count))
            lines.Add(LOC.Get("ESD_States_Arg_Count_TT", c.Arguments.Count, def.RequiredArgs, def.Args.Count));

        GUI.Tooltip(string.Join("\n", lines));
    }

    /// <summary>A rounded chip holding text; returns its right edge</summary>
    private static float TextChip(ImDrawListPtr drawList, Vector2 pos, string text, Vector4 color, bool darkText, float h)
    {
        var w = ImGui.CalcTextSize(text).X + 10f;
        drawList.AddRectFilled(pos, new Vector2(pos.X + w, pos.Y + h), ImGui.GetColorU32(color), h * 0.5f);
        var tc = darkText ? new Vector4(0.08f, 0.08f, 0.08f, 1f) : new Vector4(1, 1, 1, 1);
        drawList.AddText(new Vector2(pos.X + 5f, pos.Y + (h - ImGui.GetTextLineHeight()) * 0.5f), ImGui.GetColorU32(tc), text);
        return pos.X + w;
    }

    /// <summary>
    /// An expression as nested reporter chips: a call holds its args, an operator its two sides. With draw false it
    /// only measures. Returns the right edge. names (null: none) names the literal IDs of calls; idName is the name of
    /// this node's own ID, when it is a literal with a role.
    /// </summary>
    private static float Chip(ImDrawListPtr drawList, Vector2 pos, EsdExprNode n, EsdKindCatalog cat, EsdArgDef argDef, int depth, float h, bool draw,
        List<int> path, List<ChipHit> hits, int arg, EsdFormat.IdNamer names = null, string idName = null)
    {
        // Markers that don't change the value draw as what they mark (the path still steps through them)
        while (n.Kind == EsdExprKind.Unary && n.Op is 0xA6 or 0xB7)
        {
            n = n.Children[0];
            path = new List<int>(path) { 0 };
        }

        var inner = Math.Max(h - 4f, ImGui.GetTextLineHeight());
        var textY = pos.Y + (h - ImGui.GetTextLineHeight()) * 0.5f;
        var innerY = pos.Y + (h - inner) * 0.5f;
        List<int> Child(int i) => new(path) { i };

        switch (n.Kind)
        {
            case EsdExprKind.Call:
                {
                    var id = n.FunctionId;
                    var def = id != null ? cat?.Function(id.Value) : null;
                    var name = id != null ? EsdFormat.FunctionName(cat, id.Value) : "call";
                    var color = def != null ? EsdFormat.FunctionChipColor : EsdFormat.UnknownFunctionChipColor;

                    // The names of the call's literal ID args, looked up once for the measuring and drawing passes
                    string[] argNames = null;
                    if (names != null && def != null)
                    {
                        long? ArgValue(int i) => i >= 0 && i + 1 < n.Children.Count ? EsdExpr.Constant(n.Children[i + 1]) : null;
                        argNames = new string[n.Children.Count];
                        for (var k = 1; k < n.Children.Count; k++)
                            if (EsdExpr.Constant(n.Children[k]) is long v)
                                argNames[k] = names(def, k - 1, v, ArgValue);
                    }

                    return Composite(drawList, pos, h, color, draw, (x, d) =>
                    {
                        x = Label(drawList, x, textY, name, d) + 4f;
                        for (var k = 1; k < n.Children.Count; k++)
                        {
                            var ad = def != null && k - 1 < def.Args.Count ? def.Args[k - 1] : null;
                            x = Chip(drawList, new Vector2(x, innerY), n.Children[k], cat, ad, depth + 1, inner, d, Child(k), hits, arg, names, argNames?[k]) + 3f;
                        }
                        return x;
                    });
                }
            case EsdExprKind.Binary:
                return Composite(drawList, pos, h, EsdFormat.OperatorChipColor, draw, (x, d) =>
                {
                    x = Chip(drawList, new Vector2(x, innerY), n.Children[0], cat, null, depth + 1, inner, d, Child(0), hits, arg, names) + 4f;
                    x = Label(drawList, x, textY, EsdExpr.BinaryName(n.Op), d) + 4f;
                    return Chip(drawList, new Vector2(x, innerY), n.Children[1], cat, null, depth + 1, inner, d, Child(1), hits, arg, names);
                });
            case EsdExprKind.Unary when n.Op is >= 0xA7 and <= 0xAE:
                return Composite(drawList, pos, h, EsdFormat.RegisterChipColor, draw, (x, d) =>
                {
                    x = Label(drawList, x, textY, $"r{n.Op - 0xA7} =", d) + 4f;
                    return Chip(drawList, new Vector2(x, innerY), n.Children[0], cat, null, depth + 1, inner, d, Child(0), hits, arg, names);
                });
            case EsdExprKind.Unary when n.Op == 0xB8 && EsdExpr.Constant(n.Children[0]) is long argIndex:
                return Leaf(drawList, pos, h, $"arg{argIndex}", EsdFormat.ArgChipColor, true, draw);
            case EsdExprKind.Unary:
                return Composite(drawList, pos, h, EsdFormat.StatusChipColor, draw, (x, d) =>
                {
                    x = Label(drawList, x, textY, n.Op == 0xB8 ? "arg" : $"op{n.Op:X2}", d) + 4f;
                    return Chip(drawList, new Vector2(x, innerY), n.Children[0], cat, null, depth + 1, inner, d, Child(0), hits, arg, names);
                });
            case EsdExprKind.Leaf:
                return Leaf(drawList, pos, h, EsdExpr.Text(n), EsdFormat.StatusChipColor, false, draw);
            case EsdExprKind.Int when argDef?.Enum != null && cat?.FindEnum(argDef.Enum)?.ValueName(n.IntValue) is { } enumName:
                return LiteralLeaf(drawList, pos, h, enumName, EsdFormat.EnumChipColor, draw, n, path, hits, argDef, arg);
            default:
                return LiteralLeaf(drawList, pos, h, n.Kind == EsdExprKind.Int ? EsdFormat.WithIdName(EsdExpr.Text(n), idName) : EsdExpr.Text(n), EsdFormat.LiteralChipColor, draw, n, path, hits, argDef, arg);
        }
    }

    /// <summary>A literal's chip, recorded so a click on it can edit the value</summary>
    private static float LiteralLeaf(ImDrawListPtr drawList, Vector2 pos, float h, string text, Vector4 color, bool draw,
        EsdExprNode n, List<int> path, List<ChipHit> hits, EsdArgDef argDef, int arg)
    {
        var right = Leaf(drawList, pos, h, text, color, true, draw);
        if (draw && hits != null && n.IsLiteral)
            hits.Add(new ChipHit { Min = pos, Max = new Vector2(right, pos.Y + h), Path = path, Node = n, ArgDef = argDef, Arg = arg });
        return right;
    }

    private static float Composite(ImDrawListPtr drawList, Vector2 pos, float h, Vector4 color, bool draw, Func<float, bool, float> content)
    {
        // Measure first, so the background goes under the children
        var right = content(pos.X + 6f, false) + 6f;
        if (!draw)
            return right;

        drawList.AddRectFilled(pos, new Vector2(right, pos.Y + h), ImGui.GetColorU32(color), h * 0.5f);
        content(pos.X + 6f, true);
        return right;
    }

    private static float Leaf(ImDrawListPtr drawList, Vector2 pos, float h, string text, Vector4 color, bool darkText, bool draw)
    {
        if (!draw)
            return pos.X + ImGui.CalcTextSize(text).X + 10f;
        return TextChip(drawList, pos, text, color, darkText, h);
    }

    private static float Label(ImDrawListPtr drawList, float x, float y, string text, bool draw)
    {
        if (draw)
            drawList.AddText(new Vector2(x, y), ImGui.GetColorU32(new Vector4(1, 1, 1, 1)), text);
        return x + ImGui.CalcTextSize(text).X;
    }
}
