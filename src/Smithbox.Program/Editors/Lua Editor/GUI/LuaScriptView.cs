using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using StudioCore.Keybinds;
using System.Numerics;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// The selected script, in one code editor (CodeEditorWidget) with the syntax problem (if any) on top. Reading, it is
/// read-only: select, copy and find (Ctrl+F); Ctrl+click a name to go to its definition; right-click a name, number or
/// string to search every script. Editing, the same editor takes typing, applied when it is left (a click elsewhere,
/// Escape, a save, selecting another script). Inside it, Ctrl+Z undoes word by word; each applied edit is then one
/// undo step of the script.
/// </summary>
public class LuaScriptView
{
    private readonly LuaEditorScreen Editor;

    public bool Editing { get; private set; }

    // The script the editor's text belongs to (it can differ from the selection for the frame a click elsewhere
    // selects another script: the editor applies to its own script first), the script revision it was filled from,
    // and the editor's document revision when it last matched the script
    private LuaScript EditScript;
    private int EditRevision = -1;
    private int SyncedBoxRevision = -1;
    private readonly CodeEditorWidget CodeBox = new(LuaLanguage.Instance);

    private int? PendingJump;

    public LuaScriptView(LuaEditorScreen editor)
    {
        Editor = editor;
        CodeBox.ShowCurrentLine = true;
        CodeBox.AutoComplete = true;
        CodeBox.Folding = true;
        CodeBox.Completions = ctx => Editor.Completion.Suggest(EditScript ?? Editor.SelectedScript, ctx);
        CodeBox.IsLink = IsDefinitionLink;
        CodeBox.LinkClicked = FollowDefinition;
        CodeBox.ContextMenuItems = TokenMenu;
        CodeBox.HoverDoc = w => LuaHoverDocs.For(w, CodeBox.State.Document, Editor.Project.Descriptor.ProjectType,
            Editor.Definitions);

        // A number that is a SpEffect, an animation or a goal ID (LuaReferences, the goal and logic lists): Ctrl+click
        // goes to it, right-click lists every action above "search all scripts". Names keep Ctrl+click to definition.
        RefUi.CodeLinks(CodeBox, () => Editor.Project, RefTargetsAt);
    }

    /// <summary>The editor holds text not yet applied to its script</summary>
    public bool HasPendingEdit => Editing && EditScript != null && EditScript.Text != null
        && CodeBox.State.Document.Revision != SyncedBoxRevision && CodeBox.GetText() != EditScript.Text;

    /// <summary>Applies the editor's text to its script (before a save, undo, or another script is selected)</summary>
    public void CommitPending()
    {
        if (HasPendingEdit)
        {
            EditScript.Commit(CodeBox.GetText());
            EditRevision = EditScript.Revision;
        }
        SyncedBoxRevision = CodeBox.State.Document.Revision;
    }

    /// <summary>Fills the editor from a script (its undo history starts again)</summary>
    private void FillEditor(LuaScript script)
    {
        // The same script again (a revert, a save): its folds stay
        var same = ReferenceEquals(EditScript, script);
        EditScript = script;
        CodeBox.SetText(script.Text, keepFolds: same);
        MarkedRevision = -1;
        EditRevision = script.Revision;
        SyncedBoxRevision = CodeBox.State.Document.Revision;
    }

    public void SetEditing(bool editing)
    {
        if (!editing)
            CommitPending();
        Editing = editing;
    }

    /// <summary>The caret's line (1-based) in the selected script, a jump not yet shown first; null when the editor
    /// holds another script (for Back / Forward)</summary>
    public int? CurrentLine
    {
        get
        {
            if (PendingJump is { } pending)
                return pending;
            if (EditScript == null || EditScript != Editor.SelectedScript)
                return null;
            return CodeBox.State.Primary.Caret.Line + 1;
        }
    }

    /// <summary>Shows a line (1-based), in the reader or the editor</summary>
    public void JumpTo(int line)
    {
        PendingJump = line;
    }

    public void Draw()
    {
        var script = Editor.SelectedScript;

        EditorQuickBar.BeginHeader("luaScriptView");
        CogMenu(script);
        ImGui.SameLine();
        QuickActionBar(script);
        EditorQuickBar.EndHeader();

        if (script == null)
        {
            ImGui.TextDisabled(LOC.Get("LUA_Script_None_Selected"));
            return;
        }

        var text = script.Text;
        if (text == null)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, script.LoadError ?? "");
            return;
        }

        DrawHeader(script);

        DrawScript(script);
    }

    private static bool CanEdit(LuaScript script) => script?.Text != null;

    /// <summary>The line of the script's syntax problem (or of a character Shift-JIS can't hold), if it has one</summary>
    private static int? ProblemLine(LuaScript script)
    {
        if (script?.Text == null)
            return null;
        var parse = script.Parse;
        if (parse != null && !parse.IsValid)
            return parse.Problems[0].Line;
        if (LuaLexer.FindUnencodable(script.Text) is { } bad)
            return bad.Line;
        return null;
    }

    private string SaveTooltip => LOC.Get("LUA_Menubar_Save_TT", Editor.Bank?.GetDirtyFiles().Count ?? 0);

    private string EditModeLabelKey => Editing ? "LUA_Script_Button_Read" : "LUA_Script_Button_Edit";

    private void CogMenu(LuaScript script)
    {
        if (!EditorQuickBar.CogMenu("luaScriptCogMenu"))
            return;

        // Actions
        if (EditorQuickBar.MenuItem(EditModeLabelKey, "luaScriptEditModeMenu", LOC.Get("LUA_Edit_Toggle_Editing_TT"), CanEdit(script)))
            SetEditing(!Editing);

        if (EditorQuickBar.MenuItem("EDITOR_Menubar_Action_Undo", "luaScriptUndoMenu", null, Editor.CanUndo, InputManager.GetHint(KeybindID.Undo)))
            Editor.Undo();

        if (EditorQuickBar.MenuItem("EDITOR_Menubar_Action_Redo", "luaScriptRedoMenu", null, Editor.CanRedo, InputManager.GetHint(KeybindID.Redo)))
            Editor.Redo();

        if (EditorQuickBar.MenuItem("EDITOR_Menubar_Action_Save", "luaScriptSaveMenu", SaveTooltip, Editor.CanSave, InputManager.GetHint(KeybindID.Save)))
            Editor.Save();

        // New, duplicate, delete
        if (script != null)
        {
            ImGui.Separator();
            Editor.Commands.ScriptMenuItems(script);
        }

        ImGui.Separator();

        // Direct toggles
        EditorQuickBar.Checkbox("LUA_View_Line_Numbers", "luaScriptLineNumbers", ref CFG.Current.LuaEditor.LuaEditor_Show_Line_Numbers, "LUA_Script_Line_Numbers_TT");
        EditorQuickBar.Checkbox("LUA_View_Readable_Names", "luaScriptReadableNames", ref CFG.Current.LuaEditor.LuaEditor_Readable_Names, "LUA_View_Readable_Names_TT");

        // Only where the Lua library runs (Windows)
        if (LuaCompile.IsAvailable)
            EditorQuickBar.Checkbox("LUA_Edit_Compile_On_Save", "luaScriptCompileOnSave", ref CFG.Current.LuaEditor.LuaEditor_Compile_On_Save, "LUA_Edit_Compile_On_Save_TT");

        ImGui.EndPopup();
    }

    private void QuickActionBar(LuaScript script)
    {
        if (EditorQuickBar.Button(Editing ? Icons.Book : Icons.Pencil, "luaScriptEditMode",
                $"{LOC.Get(EditModeLabelKey)}\n{LOC.Get("LUA_Edit_Toggle_Editing_TT")}", CanEdit(script)))
            SetEditing(!Editing);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Undo, "luaScriptUndo", LOC.Get("LUA_Script_Undo_TT", InputManager.GetHint(KeybindID.Undo)), Editor.CanUndo))
            Editor.Undo();

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Repeat, "luaScriptRedo", LOC.Get("LUA_Script_Redo_TT", InputManager.GetHint(KeybindID.Redo)), Editor.CanRedo))
            Editor.Redo();

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.FloppyO, "luaScriptSave", $"{LOC.Get("EDITOR_Menubar_Action_Save")} ({InputManager.GetHint(KeybindID.Save)})\n{SaveTooltip}", Editor.CanSave))
            Editor.Save();

        // Only while the script has a problem
        if (ProblemLine(script) is { } line)
        {
            ImGui.SameLine();
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Invalid_Text_Color);
            var jump = EditorQuickBar.Button(Icons.ExclamationTriangle, "luaScriptProblem", LOC.Get("LUA_Script_Go_To_Problem_TT", line));
            ImGui.PopStyleColor();
            if (jump)
                JumpTo(line);
        }
    }

    private void DrawHeader(LuaScript script)
    {
        ImGui.Text($"{script.Container.Name} / {script.EntryName}");
        ImGui.SameLine();
        ImGui.TextDisabled(script.IsBytecode ? LOC.Get("LUA_Script_State_Bytecode") : LOC.Get("LUA_Script_State_Text"));
        GUI.Tooltip(script.IsBytecode ? LOC.Get("LUA_Script_State_Bytecode_TT") : LOC.Get("LUA_Script_State_Text_TT"));
        if (script.IsDirty)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_ModifiedFilter_Text, LOC.Get("LUA_Script_State_Unsaved"));
        }

        // The decompiler couldn't place all of the bytecode: the text is missing code, so it can't be saved
        if (script.IsDecompileIncomplete)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, $"{Icons.ExclamationTriangle} {LOC.Get("LUA_Script_State_Incomplete")}");
            GUI.Tooltip(LOC.Get("LUA_Script_State_Incomplete_TT"));
        }

        // The syntax problem Lua would report (checked on the applied text; it is also why a save is refused)
        var parse = script.Parse;
        if (parse != null && !parse.IsValid)
        {
            var p = parse.Problems[0];
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get("LUA_Data_Problem_At", p.Line, p.Column, p.Message));
            if (ImGui.IsItemClicked())
                JumpTo(p.Line);
            GUI.Tooltip(LOC.Get("LUA_Script_Problem_TT"));
        }
        else if (LuaLexer.FindUnencodable(script.Text) is { } bad)
        {
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get("LUA_Data_Unencodable", bad.Line, bad.Column, bad.Char));
            if (ImGui.IsItemClicked())
                JumpTo(bad.Line);
        }

        if (Editor.Definitions.Status is { } status)
            ImGui.TextDisabled(status);

        ImGui.Separator();
    }

    /// <summary>
    /// The script in the code editor: read-only while reading, editable in Edit mode. One editor serves both, so
    /// switching modes keeps the caret and scroll position.
    /// </summary>
    private void DrawScript(LuaScript selected)
    {
        if (EditScript == null)
        {
            FillEditor(selected);
        }
        else if (!CodeBox.IsActive || !Editing)
        {
            // Another script was selected: the editor follows it
            if (EditScript != selected)
            {
                CommitPending();
                FillEditor(selected);
            }
            // The text changed outside the editor (undo, redo)
            else if (EditRevision != selected.Revision)
            {
                FillEditor(selected);
            }
        }

        if (PendingJump is { } jump && EditScript == selected)
        {
            CodeBox.GoToLine(jump - 1);
            PendingJump = null;
        }

        UpdateMarkers();

        CodeBox.ReadOnly = !Editing;
        CodeBox.ShowLineNumbers = CFG.Current.LuaEditor.LuaEditor_Show_Line_Numbers;
        CodeBox.Draw("##luaScriptEdit", new Vector2(-1, -1));

        if (CodeBox.Committed)
            CommitPending();
    }

    // The applied text the markers were made for (its script revision): the editor shows that text unless typing moved
    // on, and the markers follow the typing's line changes
    private int MarkedRevision = -1;

    /// <summary>The applied script's syntax problems, and a character Shift-JIS can't hold, as markers in the editor</summary>
    private void UpdateMarkers()
    {
        if (EditScript?.Text == null || MarkedRevision == EditScript.Revision)
            return;
        MarkedRevision = EditScript.Revision;

        var markers = new List<CodeMarker>();
        var parse = EditScript.Parse;
        if (parse != null)
            foreach (var p in parse.Problems)
                markers.Add(new CodeMarker(p.Line - 1, p.Column - 1, p.Column - 1, CodeMarkerKind.Error, p.Message));
        if (LuaLexer.FindUnencodable(EditScript.Text) is { } bad)
            markers.Add(new CodeMarker(bad.Line - 1, bad.Column - 1, bad.Column, CodeMarkerKind.Error, LOC.Get("LUA_Data_Unencodable", bad.Line, bad.Column, bad.Char)));
        CodeBox.SetMarkers(markers);
    }

    // Ctrl+click: a name (not a keyword, string, number or comment) goes to its definition
    private static bool IsDefinitionLink(CodeWordHit word) =>
        word.IsWord && word.Kind is CodeTokenKind.Default or CodeTokenKind.Function or CodeTokenKind.Constant or CodeTokenKind.Builtin;

    private void FollowDefinition(CodeWordHit word)
    {
        if (EditScript != null)
            Editor.Definitions.GoTo(EditScript, word.Text);
    }

    // The references of the last parse read (the parse is cached per revision, so a new one means new text)
    private LuaParseResult ReferencesParse;
    private LuaReferences References;
    private List<LuaListConstant> ListConstants;

    /// <summary>
    /// What a number refers to, from the applied text's parse: a SpEffect or animation ID where LuaReferences reads
    /// one on that line (the animation of the script's battle goal character, else the viewer's character), or a goal
    /// or logic ID in aicommon's goal and logic lists (NAME = id).
    /// </summary>
    private IReadOnlyList<RefTarget> RefTargetsAt(CodeWordHit w)
    {
        var script = EditScript;
        if (script?.Text == null || w.Kind != CodeTokenKind.Number
            || !long.TryParse(w.Text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var value))
            return Array.Empty<RefTarget>();

        var parse = script.Parse;
        if (parse?.Tree == null)
            return Array.Empty<RefTarget>();

        if (!ReferenceEquals(parse, ReferencesParse))
        {
            ReferencesParse = parse;
            References = LuaReferences.Read(parse);
            ListConstants = IsListScript(script) ? LuaScriptStructure.ListConstants(parse) : null;
        }

        // Parse lines are 1-based
        var line = w.Start.Line + 1;
        var list = new List<RefTarget>();

        if (References.SpEffects.Any(r => r.Id == value && r.Uses.Any(u => u.Line == line)))
            list.Add(RefTarget.SpEffect(value));

        if (References.Animations.Any(r => r.Id == value && r.Uses.Any(u => u.Line == line))
            && (script.CharacterId ?? Editor.Viewer.Self?.AnimationName) is { } character)
            list.Add(RefTarget.Animation(character, value));

        if (ListConstants != null && ListConstants.Any(c => c.Value == value && line >= c.FirstLine && line <= c.LastLine))
            list.Add(RefTarget.LuaGoal(value));

        return list;
    }

    /// <summary>aicommon's goal list or logic list: NAME = goal (logic) ID</summary>
    public static bool IsListScript(LuaScript script) =>
        script.EntryName.StartsWith(LuaScriptStructure.GoalListPrefix, StringComparison.OrdinalIgnoreCase)
        || script.EntryName.StartsWith(LuaScriptStructure.LogicListPrefix, StringComparison.OrdinalIgnoreCase);

    // Right-click: a name, number or string can be searched for in every script
    private void TokenMenu(CodeWordHit? hit)
    {
        if (hit is not { } word)
            return;

        string token = word.Kind switch
        {
            CodeTokenKind.String => word.Text.Trim('"', '\'', '[', ']', '='),
            CodeTokenKind.Number => word.Text,
            CodeTokenKind.Keyword or CodeTokenKind.Comment or CodeTokenKind.Operator => null,
            _ => word.IsWord ? word.Text : null,
        };
        if (string.IsNullOrEmpty(token))
            return;

        if (ImGui.Selectable($"{LOC.Get("LUA_Script_Search_All", token)}##luaScriptSearchAll"))
        {
            CFG.Current.Interface.Interface_LuaEditor_ToolWindow = true;
            Editor.ToolWindow.GlobalSearch.SearchFor(token, true);
        }
        GUI.Tooltip(LOC.Get("LUA_Script_Search_All_TT"));
    }
}
