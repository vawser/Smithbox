using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// The Script window: the shown behavior file's paired action scripts (HavokScriptIndex), with line numbers, a
/// function list, find, and Back. Call sites and callbacks elsewhere jump here (ShowLine). The script is shown in a
/// code editor (CodeEditorWidget), read-only until Edit; then typing is applied when the editor is left (a click
/// elsewhere, Escape, a save), and inside it Ctrl+Z undoes word by word. The editor's Save writes the edited scripts to the project as source text.
/// See Claude/Documentation/Behavior.md (Havok behavior views).
/// </summary>
public class HavokScriptView
{
    private readonly HavokEditorView View;
    private readonly HavokBehaviorView Owner;

    private HavokScript Script;

    // Editing: the script the editor's text belongs to (it can differ from Script for the frame another script is
    // picked: the editor applies to its own script first), and the revision of the text it was filled from
    private bool Editing;
    private HavokScript EditScript;
    private int EditRevision = -1;
    private int SyncedBoxRevision = -1;
    private readonly CodeEditorWidget CodeBox = new(LuaLanguage.Instance);
    private int HighlightLine = -1;
    private bool ScrollToHighlight;

    private readonly Stack<(HavokScript Script, int Line)> History = new();

    private string Find = "";
    private string FindFor = null;
    private HavokScript FindIn;
    private List<int> FindMatches = new();
    private int FindIndex = -1;

    private string FunctionFilter = "";

    // Check: run in the background on the shown script (HavokScriptCheck); the result is for CheckedScript only
    private HavokScript CheckedScript;
    private Task<HavokScriptCheck.Result> CheckTask;
    private HavokScriptCheck.Result CheckResult;
    // The checked script's revision when the check ran, and the result its markers show (null: none)
    private int CheckedRevision = -1;
    private HavokScriptCheck.Result MarkedResult;

    // Name official strings: how many env("…") / act("…") calls in OfficialScript (at OfficialRevision) pass an
    // official (Japanese) name, counted when the cog menu is open and the text changed
    private HavokScript OfficialScript;
    private int OfficialRevision = -1;
    private int OfficialCount;

    /// <summary>Set by a jump, so the window is brought to the front</summary>
    public bool FocusRequested;

    public HavokScriptView(HavokEditorView view, HavokBehaviorView owner)
    {
        View = view;
        Owner = owner;
        CodeBox.Completions = ctx => HavokCompletionSource.Suggest(ctx, View.Project.Descriptor.ProjectType,
            CurrentScripts(), Owner.Symbols);
        CodeBox.HoverDoc = w => HavokHoverDocs.For(w, CodeBox.State.Document, View.Project.Descriptor.ProjectType,
            CurrentScripts());

        // An env() / act() argument the annotations name as a SpEffect or animation ID: Ctrl+click goes to it,
        // right-click lists every action
        RefUi.CodeLinks(CodeBox, () => View.Project, RefTargetsAt);
    }

    /// <summary>The scripts paired with the shown behavior file</summary>
    public List<HavokScript> CurrentScripts()
        => Owner.Scripts.ScriptsFor(View.Selection.BinderFileEntry, View.Selection.FilePath);

    /// <summary>
    /// Shows a script at a line (0-based), remembering where it was for Back
    /// </summary>
    public void ShowLine(HavokScript script, int line)
    {
        if (script == null)
            return;

        if (Script != null)
            History.Push((Script, HighlightLine));

        Script = script;
        HighlightLine = line;
        ScrollToHighlight = true;
        FocusRequested = true;
    }

    /// <summary>The editor holds text not yet applied to its script</summary>
    public bool HasPendingEdit => Editing && EditScript != null && EditScript.IsReady
        && CodeBox.State.Document.Revision != SyncedBoxRevision && CodeBox.GetText() != EditScript.Text;

    /// <summary>The script the editor holds unapplied text for, or null</summary>
    public HavokScript PendingScript => HasPendingEdit ? EditScript : null;

    /// <summary>Applies the editor's text to its script (before a save, or when it is left)</summary>
    public void CommitPending()
    {
        if (HasPendingEdit)
            ApplyEdit();
    }

    private void ApplyEdit()
    {
        EditScript.Commit(CodeBox.GetText());
        EditRevision = EditScript.Revision;
        SyncedBoxRevision = CodeBox.State.Document.Revision;

        // The line numbers moved: the find, the check and the highlight are for the old text
        FindFor = null;

        if (ReferenceEquals(CheckedScript, EditScript))
        {
            CheckedScript = null;
            CheckResult = null;
        }

        Owner.Scripts.Changed();
    }

    private HavokScriptAnnotations Annotations()
        => HavokScriptAnnotations.For(View.Project.Descriptor.ProjectType);

    /// <summary>The shown script's env("…") / act("…") calls passing an official (Japanese) name (0 if the game has no names)</summary>
    private int OfficialNameCount()
    {
        if (Script == null || !Script.IsReady || Script.Error != null)
            return 0;

        if (!ReferenceEquals(OfficialScript, Script) || OfficialRevision != Script.Revision)
        {
            OfficialScript = Script;
            OfficialRevision = Script.Revision;
            OfficialCount = Annotations()?.CountOfficialNames(Script.Text) ?? 0;
        }

        return OfficialCount;
    }

    /// <summary>
    /// Replaces the shown script's env("&lt;official name&gt;", …) / act("&lt;official name&gt;", …) strings with the
    /// annotation names (HavokScriptAnnotations.ReplaceOfficialNames), as an edit: unsaved until the editor's Save,
    /// and Revert undoes it
    /// </summary>
    private void NameOfficialStrings()
    {
        var annotations = Annotations();

        if (annotations == null || !Script.IsReady || Script.Error != null)
            return;

        // The editor's typing first, so the replacement works on it (and the editor then fills from the result)
        CommitPending();
        EditScript = null;

        var text = annotations.ReplaceOfficialNames(Script.Text, out var replaced);

        if (replaced == 0)
            return;

        Script.Commit(text);
        FindFor = null;

        if (ReferenceEquals(CheckedScript, Script))
        {
            CheckedScript = null;
            CheckResult = null;
        }

        Owner.Scripts.Changed();
        Smithbox.Log(this, LOC.Get("HAVOK_Script_Name_Official_Log", replaced, Script.Name));
    }

    private void SetEditing(bool editing)
    {
        if (!editing)
            CommitPending();

        Editing = editing;
    }

    public void DisplayWindow()
    {
        var scripts = CurrentScripts();

        if (scripts.Count == 0)
        {
            GUI.WrappedText(LOC.Get("HAVOK_Script_None"));
            return;
        }

        // Another behavior file shown: its first script
        if (Script == null || !scripts.Any(s => ReferenceEquals(s, Script)))
        {
            CommitPending();
            EditScript = null;
            Script = scripts[0];
            History.Clear();
            HighlightLine = -1;
        }

        if (!DisplayHeader(scripts))
            return;

        if (!Script.IsReady)
        {
            ImGui.TextDisabled(LOC.Get("HAVOK_Script_Loading", Script.Name));
            return;
        }

        if (Script.Error != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get("HAVOK_Script_Failed", Script.Name, Script.Error));
            return;
        }

        DisplayCheck();

        DisplayScript();
    }

    /// <summary>Fills the editor from a script (its undo history starts again)</summary>
    private void FillEditor(HavokScript script)
    {
        // The same script again (a revert, a save): its folds stay
        var same = ReferenceEquals(EditScript, script);
        EditScript = script;
        CodeBox.SetText(script.Text, keepFolds: same);
        MarkedResult = null;
        EditRevision = script.Revision;
        SyncedBoxRevision = CodeBox.State.Document.Revision;
    }

    /// <summary>
    /// The script in the code editor: read-only while reading, editable in Edit mode. One editor serves both, so
    /// switching modes keeps the caret and scroll position. The caret's line is the highlighted line (Back returns to it).
    /// </summary>
    private void DisplayScript()
    {
        if (EditScript == null)
        {
            FillEditor(Script);
        }
        else if (!CodeBox.IsActive || !Editing)
        {
            // Another script was picked: the editor follows it
            if (!ReferenceEquals(EditScript, Script))
            {
                CommitPending();
                FillEditor(Script);
            }
            // The text changed outside the editor (Revert, a save)
            else if (EditRevision != Script.Revision)
            {
                FillEditor(Script);
            }
        }

        // A jump (call site, Back, function list) moves the caret there
        if (ScrollToHighlight && HighlightLine >= 0 && ReferenceEquals(EditScript, Script))
        {
            CodeBox.GoToLine(HighlightLine);
            ScrollToHighlight = false;
        }

        UpdateMarkers();

        CodeBox.ReadOnly = !Editing;
        CodeBox.ShowCurrentLine = true;
        CodeBox.AutoComplete = true;
        CodeBox.Folding = true;
        CodeBox.Draw("##havokScriptEdit", new System.Numerics.Vector2(-1, -1));

        if (CodeBox.Committed)
            CommitPending();

        // A click in the script moves the highlighted line
        if (!ScrollToHighlight && ReferenceEquals(EditScript, Script))
            HighlightLine = CodeBox.State.Primary.Caret.Line;
    }

    /// <summary>
    /// The check's problems as markers on their lines, while the text is the one checked (an applied edit makes the
    /// result stale, and Close clears it)
    /// </summary>
    private void UpdateMarkers()
    {
        var result = CheckResult != null && ReferenceEquals(CheckedScript, EditScript) && EditScript.Revision == CheckedRevision ? CheckResult : null;
        if (ReferenceEquals(result, MarkedResult))
            return;
        MarkedResult = result;

        var lines = EditScript?.Lines ?? Array.Empty<string>();
        CodeBox.SetMarkers(result?.Problems.Where(p => p.Line > 0 && p.Line <= lines.Length).Select(p =>
        {
            var text = lines[p.Line - 1];
            var indent = text.Length - text.TrimStart().Length;
            var kind = p.Severity == HavokScriptCheck.Severity.Error ? CodeMarkerKind.Error : CodeMarkerKind.Warning;
            return new CodeMarker(p.Line - 1, indent, Math.Max(indent + 1, text.TrimEnd().Length), kind, p.Message);
        }));
    }

    private void StartCheck(List<HavokScript> scripts)
    {
        // The check runs on the text being edited
        CommitPending();

        var script = Script;
        var text = string.Join("\n", script.Lines);

        // The character's other scripts load with it in game: run first, so the names they define are there
        var companions = scripts
            .Where(s => !ReferenceEquals(s, script) && s.IsReady && s.Error == null)
            .Select(s => (s.Name, string.Join("\n", s.Lines)))
            .ToList();

        CheckedScript = script;
        CheckResult = null;
        CheckedRevision = script.Revision;
        CheckTask = Task.Run(() => HavokScriptCheck.Run(text, script.Name, companions));
    }

    /// <summary>The check's result for the shown script: passed, or each problem with a jump to its line</summary>
    private void DisplayCheck()
    {
        if (CheckTask is { IsCompleted: true } && CheckResult == null)
            CheckResult = CheckTask.IsFaulted ? null : CheckTask.Result;

        if (!ReferenceEquals(CheckedScript, Script))
            return;

        if (CheckTask is { IsCompleted: false })
        {
            ImGui.TextDisabled(LOC.Get("HAVOK_Script_Checking_Name", Script.Name));
            return;
        }

        var result = CheckResult;

        if (result == null)
            return;

        var lineHeight = ImGui.GetTextLineHeightWithSpacing();
        var rows = 1 + Math.Min(result.Problems.Count, 6);
        ImGui.BeginChild("havokScriptCheck", new System.Numerics.Vector2(0, rows * lineHeight + ImGui.GetStyle().WindowPadding.Y * 2), ImGuiChildFlags.Borders);

        var errors = result.Problems.Count(p => p.Severity == HavokScriptCheck.Severity.Error);
        var warnings = result.Problems.Count - errors;

        if (errors == 0)
        {
            ImGui.TextColored(UI.Current.ImGui_Benefit_Text_Color, LOC.Get("HAVOK_Script_Check_Passed", result.Functions, result.Names, result.Time.TotalSeconds.ToString("0.00")));
        }
        else
        {
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get("HAVOK_Script_Check_Failed", errors, warnings));
        }

        GUI.Tooltip(LOC.Get("HAVOK_Script_Check_Limits_TT"));

        ImGui.SameLine();
        if (ImGui.SmallButton($"{LOC.Get("HAVOK_Script_Check_Close")}##scriptCheckClose"))
        {
            CheckedScript = null;
            CheckResult = null;
        }

        for (var i = 0; i < result.Problems.Count; i++)
        {
            var p = result.Problems[i];
            var colour = p.Severity == HavokScriptCheck.Severity.Error ? UI.Current.ImGui_Invalid_Text_Color : UI.Current.ImGui_ModifiedFilter_Text;
            var text = p.Line > 0 ? LOC.Get("HAVOK_Script_Check_At_Line", p.Line, p.Message) : p.Message;

            ImGui.PushStyleColor(ImGuiCol.Text, colour);
            if (ImGui.Selectable($"{text}##scriptCheckProblem{i}") && p.Line > 0 && p.Line <= Script.Lines.Length)
                ShowLine(Script, p.Line - 1);
            ImGui.PopStyleColor();
        }

        ImGui.EndChild();
    }

    /// <summary>False when Reload dropped the scripts this frame</summary>
    private bool DisplayHeader(List<HavokScript> scripts)
    {
        // Two rows, the child sized to them: the script with the actions on it, and finding in it
        ImGui.BeginChild("havokScriptHeader", System.Numerics.Vector2.Zero, ImGuiChildFlags.Borders | ImGuiChildFlags.AutoResizeY);

        var groupGap = 16f * DPI.UIScale();
        var canEdit = Script.IsReady && Script.Error == null;
        var checking = CheckTask != null && !CheckTask.IsCompleted;
        var annotate = CFG.Current.BehaviorEditor.BehaviorEditor_Script_Annotate;

        // What the cog menu and the quick action bar asked for, done once both are drawn
        var toggleEdit = false;
        var revert = false;
        var check = false;
        var reload = false;
        var back = false;
        var nameOfficial = false;

        if (EditorQuickBar.CogMenu("havokScriptCogMenu"))
        {
            back |= EditorQuickBar.MenuItem("HAVOK_Cog_Back", "scriptBackMenu", LOC.Get("HAVOK_Script_Back_TT"), History.Count > 0);

            ImGui.Separator();

            // Editing: Edit / Read, Revert
            toggleEdit |= EditorQuickBar.MenuItem(Editing ? "HAVOK_Script_Read" : "HAVOK_Script_Edit", "scriptEditMenu",
                LOC.Get("HAVOK_Script_Edit_TT"), canEdit);

            revert |= EditorQuickBar.MenuItem("HAVOK_Script_Revert", "scriptRevertMenu", LOC.Get("HAVOK_Script_Revert_TT"), Script.IsDirty);

            ImGui.Separator();

            // Check, then reading: Reload, Annotate
            check |= EditorQuickBar.MenuItem(checking ? "HAVOK_Script_Checking" : "HAVOK_Script_Check", "scriptCheckMenu",
                LOC.Get("HAVOK_Script_Check_TT"), !checking && canEdit);

            reload |= EditorQuickBar.MenuItem("HAVOK_Script_Reload", "scriptReloadMenu", LOC.Get("HAVOK_Script_Reload_TT"));

            if (EditorQuickBar.Checkbox("HAVOK_Script_Annotate", "scriptAnnotateMenu", ref annotate, "HAVOK_Script_Annotate_TT"))
                reload = true;

            nameOfficial |= EditorQuickBar.MenuItem("HAVOK_Script_Name_Official", "scriptNameOfficialMenu",
                LOC.Get("HAVOK_Script_Name_Official_TT", OfficialNameCount()), canEdit && OfficialNameCount() > 0);

            ImGui.EndPopup();
        }

        // Back, the script
        ImGui.SameLine();
        ImGui.BeginDisabled(History.Count == 0);
        if (ImGui.ArrowButton("##scriptBack", ImGuiDir.Left))
            back = true;
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("HAVOK_Script_Back_TT"));

        ImGui.SameLine();
        ImGui.SetNextItemWidth(260f * DPI.UIScale());

        if (ImGui.BeginCombo("##scriptPick", Script.Name))
        {
            foreach (var script in scripts)
            {
                var name = script.IsDirty ? $"{script.Name} *" : script.Name;

                if (ImGui.Selectable($"{name}##pick_{script.Path}", ReferenceEquals(script, Script)))
                {
                    // Editing stays on: the box applies to its script, then follows the picked one
                    if (!ReferenceEquals(script, Script) && Editing)
                    {
                        History.Push((Script, HighlightLine));
                        Script = script;
                        HighlightLine = -1;
                    }
                    else if (!ReferenceEquals(script, Script))
                    {
                        ShowLine(script, 0);
                    }
                }
            }

            ImGui.EndCombo();
        }

        GUI.Tooltip(LOC.Get("HAVOK_Script_Pick_TT"));

        // Quick action bar: Edit / Read, Revert (always there, disabled with nothing to revert, so the buttons after
        // it don't move), Check, Reload (Annotate is in the cog menu)
        ImGui.SameLine(0, groupGap);
        toggleEdit |= EditorQuickBar.Button(Editing ? Icons.Eye : Icons.Pencil, "scriptEditToggle",
            $"{LOC.Get(Editing ? "HAVOK_Script_Read" : "HAVOK_Script_Edit")}\n{LOC.Get("HAVOK_Script_Edit_TT")}", canEdit);

        ImGui.SameLine();
        revert |= EditorQuickBar.Button(Icons.Undo, "scriptRevert", LOC.Get("HAVOK_Script_Revert_TT"), Script.IsDirty);

        ImGui.SameLine();
        check |= EditorQuickBar.Button(Icons.CheckCircle, "scriptCheck",
            checking ? LOC.Get("HAVOK_Script_Checking") : LOC.Get("HAVOK_Script_Check_TT"), !checking && canEdit);

        ImGui.SameLine();
        reload |= EditorQuickBar.Button(Icons.Refresh, "scriptReload", LOC.Get("HAVOK_Script_Reload_TT"));

        // Where it came from: game / project, and how it is shown (decompiled, annotated)
        var source = LOC.Get(Script.FromProject ? "HAVOK_Script_From_Project" : "HAVOK_Script_From_Game");

        if (!Script.IsText)
            source += " · " + LOC.Get(Script.IsAnnotated ? "HAVOK_Script_Decompiled_Annotated" : "HAVOK_Script_Decompiled");

        ImGui.SameLine(0, groupGap);
        ImGui.AlignTextToFramePadding();
        ImGui.TextDisabled(source);
        GUI.Tooltip(LOC.Get("HAVOK_Script_Source_TT"));

        if (Script.IsDirty)
        {
            ImGui.SameLine(0, groupGap);
            ImGui.TextColored(UI.Current.ImGui_ModifiedFilter_Text, LOC.Get("HAVOK_Script_Unsaved"));
            GUI.Tooltip(LOC.Get("HAVOK_Script_Unsaved_TT"));
        }

        // Annotate: name the env/act IDs; the scripts are read again (below) to apply it
        CFG.Current.BehaviorEditor.BehaviorEditor_Script_Annotate = annotate;

        if (reload)
        {
            CommitPending();
            EditScript = null;
            Owner.Scripts.Reload();
            Script = null;
            History.Clear();
            FindFor = null;
            ImGui.EndChild();
            return false;
        }

        if (back && History.Count > 0)
        {
            var (script, line) = History.Pop();
            Script = script;
            HighlightLine = line;
            ScrollToHighlight = true;
        }

        // Edit: a text box over the whole script; the editor's Save writes it
        if (toggleEdit)
            SetEditing(!Editing);

        // Revert: back to the text as read or last saved
        if (revert)
        {
            Script.Revert();
            Owner.Scripts.Changed();
            FindFor = null;

            // The editor fills again from the reverted text, leaving it without applying its typing
            EditScript = null;
        }

        // Check: load and run the script's top level, as the game does when it loads it
        if (check)
            StartCheck(scripts);

        // Name official strings: env("<Japanese name>", …) → env(<annotation name>, …), as an edit (Revert undoes it)
        if (nameOfficial)
            NameOfficialStrings();

        if (Script.IsReady && Script.Error == null)
        {
            // Row 2: Functions, Find
            ImGui.SetNextItemWidth(260f * DPI.UIScale());

            if (ImGui.BeginCombo("##scriptFunctions", LOC.Get("HAVOK_Script_Functions", Script.Functions.Count), ImGuiComboFlags.HeightLarge))
            {
                if (ImGui.IsWindowAppearing())
                {
                    FunctionFilter = "";
                    ImGui.SetKeyboardFocusHere();
                }

                ImGui.SetNextItemWidth(-1);
                ImGui.InputTextWithHint("##scriptFunctionFilter", LOC.Get("HAVOK_BehaviorIndex_Search_Hint"), ref FunctionFilter, 255);

                var shown = Script.Functions
                    .Where(f => FunctionFilter.Length == 0 || f.Name.Contains(FunctionFilter, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var clipper = new ImGuiListClipper();
                clipper.Begin(shown.Count);

                while (clipper.Step())
                {
                    for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                    {
                        if (ImGui.Selectable($"{shown[i].Name}##fn{i}"))
                            ShowLine(Script, shown[i].Line);
                    }
                }

                clipper.End();
                ImGui.EndCombo();
            }

            GUI.Tooltip(LOC.Get("HAVOK_Script_Functions_TT"));

            // Find: the matches follow the text; the arrows step through them
            ImGui.SameLine(0, groupGap);
            ImGui.SetNextItemWidth(220f * DPI.UIScale());
            ImGui.InputTextWithHint("##scriptFind", LOC.Get("HAVOK_Script_Find_Hint"), ref Find, 255);

            UpdateFind();

            ImGui.SameLine();
            ImGui.BeginDisabled(FindMatches.Count == 0);
            if (ImGui.ArrowButton("##scriptFindPrev", ImGuiDir.Up))
                StepFind(-1);
            ImGui.SameLine();
            if (ImGui.ArrowButton("##scriptFindNext", ImGuiDir.Down))
                StepFind(1);
            ImGui.EndDisabled();

            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();

            if (Find.Length > 0)
                ImGui.TextDisabled(LOC.Get("HAVOK_Script_Find_Count", FindIndex + 1, FindMatches.Count));
        }

        ImGui.EndChild();
        return true;
    }

    private void UpdateFind()
    {
        if (Find == FindFor && ReferenceEquals(FindIn, Script))
            return;

        FindFor = Find;
        FindIn = Script;
        FindMatches = new List<int>();
        FindIndex = -1;

        if (Find.Length == 0)
            return;

        for (var i = 0; i < Script.Lines.Length; i++)
        {
            if (Script.Lines[i].Contains(Find, StringComparison.OrdinalIgnoreCase))
                FindMatches.Add(i);
        }
    }

    private void StepFind(int step)
    {
        if (FindMatches.Count == 0)
            return;

        // In the editor this moves the caret (the matches are for the applied text; the editor's own Ctrl+F searches
        // what is typed)
        FindIndex = ((FindIndex + step) % FindMatches.Count + FindMatches.Count) % FindMatches.Count;
        HighlightLine = FindMatches[FindIndex];
        ScrollToHighlight = true;
    }

    //------------------------------
    // Shared references: env() / act() args the annotations describe
    //------------------------------

    /// <summary>
    /// What a number is, when it is a whole argument of env( … ) / act( … ) and the ID's annotation (Script
    /// Annotations, Comment "args: &lt;SpEffect ID&gt;" or "&lt;anim id&gt;") says what that argument holds: a SpEffect, or an
    /// animation of the behavior binder's character (c0000.behbnd → c0000). Nothing for other arguments.
    /// </summary>
    private IReadOnlyList<RefTarget> RefTargetsAt(CodeWordHit w)
    {
        if (w.Kind != CodeTokenKind.Number
            || !long.TryParse(w.Text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var value))
            return Array.Empty<RefTarget>();

        var annotations = Annotations();
        var line = CodeBox.State.Document.GetLine(w.Start.Line);
        if (annotations == null || EnvActArgs(line, w.Start.Column) is not var (isEnv, args, index) || index < 1)
            return Array.Empty<RefTarget>();

        var argText = line[args[index].Start..args[index].End].Trim();
        if (argText != w.Text)
            return Array.Empty<RefTarget>();

        // The ID: a number, an annotation's name (with the _Env / _Act a clash adds) or its official name as a string
        var entries = isEnv ? annotations.EnvEntries : annotations.ActEntries;
        var first = line[args[0].Start..args[0].End].Trim();
        HavokScriptAnnotations.Entry entry;
        if (int.TryParse(first, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var id))
            entry = entries.FirstOrDefault(e => e.Id == id);
        else if (first.Length >= 2 && first[0] is '"' or '\'' && first[^1] == first[0])
            entry = entries.FirstOrDefault(e => e.Official == first[1..^1]);
        else
        {
            var bare = first.EndsWith("_Env", StringComparison.Ordinal) || first.EndsWith("_Act", StringComparison.Ordinal) ? first[..^4] : null;
            entry = entries.FirstOrDefault(e => e.Name == first) ?? (bare == null ? null : entries.FirstOrDefault(e => e.Name == bare));
        }

        var comment = entry?.Comment;
        if (comment == null || !comment.StartsWith("args:", StringComparison.Ordinal))
            return Array.Empty<RefTarget>();

        var labels = comment["args:".Length..].Split(',');
        if (index - 1 >= labels.Length)
            return Array.Empty<RefTarget>();

        var label = labels[index - 1].Trim().TrimStart('*').Trim();
        if (label.Equals("<SpEffect ID>", StringComparison.OrdinalIgnoreCase))
            return new[] { RefTarget.SpEffect(value) };

        if (label.Equals("<anim id>", StringComparison.OrdinalIgnoreCase) && BinderCharacter() is { } character)
            return new[] { RefTarget.Animation(character, value) };

        return Array.Empty<RefTarget>();
    }

    /// <summary>The character of the shown behavior binder (c0000.behbnd → c0000), or null</summary>
    private string BinderCharacter()
    {
        var name = View.Selection.BinderFileEntry?.Filename;
        var m = name != null ? System.Text.RegularExpressions.Regex.Match(name, @"^(c\d{4})", System.Text.RegularExpressions.RegexOptions.IgnoreCase) : null;
        return m?.Success == true ? m.Groups[1].Value.ToLowerInvariant() : null;
    }

    /// <summary>
    /// The env( … ) / act( … ) call whose parentheses hold a column (innermost call around it, the global: not x.env),
    /// its args' ranges and which holds the column; null when the column isn't directly in such a call
    /// </summary>
    private static (bool IsEnv, List<(int Start, int End)> Args, int Index)? EnvActArgs(string line, int column)
    {
        var opens = new Stack<int>();
        char quote = '\0';
        for (var i = 0; i < column && i < line.Length; i++)
        {
            var c = line[i];
            if (quote != '\0')
            {
                if (c == quote)
                    quote = '\0';
                continue;
            }
            if (c is '"' or '\'')
                quote = c;
            else if (c == '-' && i + 1 < line.Length && line[i + 1] == '-')
                return null;
            else if (c == '(')
                opens.Push(i);
            else if (c == ')' && opens.Count > 0)
                opens.Pop();
        }
        if (quote != '\0' || opens.Count == 0)
            return null;

        var open = opens.Peek();
        var nameEnd = open;
        while (nameEnd > 0 && line[nameEnd - 1] == ' ')
            nameEnd--;
        var nameStart = nameEnd;
        while (nameStart > 0 && (char.IsLetterOrDigit(line[nameStart - 1]) || line[nameStart - 1] == '_'))
            nameStart--;
        var name = line[nameStart..nameEnd];
        if (name is not ("env" or "act") || nameStart > 0 && line[nameStart - 1] is '.' or ':')
            return null;

        var args = new List<(int Start, int End)>();
        var depth = 0;
        var start = open + 1;
        var index = -1;
        quote = '\0';
        for (var i = open + 1; i < line.Length; i++)
        {
            var c = line[i];
            if (quote != '\0')
            {
                if (c == quote)
                    quote = '\0';
                continue;
            }
            if (c is '"' or '\'')
                quote = c;
            else if (c is '(' or '{')
                depth++;
            else if (c is ')' or '}' && depth > 0)
                depth--;
            else if (c is ',' or ')' && depth == 0)
            {
                if (column >= start && column < i)
                    index = args.Count;
                args.Add((start, i));
                start = i + 1;
                if (c == ')')
                    break;
            }
        }

        return index < 0 ? null : (name == "env", args, index);
    }
}
