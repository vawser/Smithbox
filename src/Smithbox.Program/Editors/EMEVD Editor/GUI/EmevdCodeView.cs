using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using System.Globalization;
using System.Numerics;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The Code window: the selected EMEVD file as a script (Framework/EmevdCode.cs) in a code editor. Typing is applied
/// when the editor is left (a click elsewhere, Escape, a save, an undo, another file): the script is read back and
/// every event it changes, adds or removes is changed, as one undo step. A script with an error isn't applied; the
/// error shows above the editor and the text stays for fixing. Selecting an event or instruction elsewhere scrolls
/// the script to it; moving the caret selects the event and instruction it is on; Ctrl+click an Initialize Event's
/// event ID goes to that event.
/// </summary>
public class EmevdCodeView
{
    private readonly EmevdEditorView View;
    private readonly CodeEditorWidget CodeBox = new(EmevdCodeLanguage.Instance);

    // The file the text belongs to, what it was written from, and the file revision it matched
    private EmevdFileWrapper EditFile;
    private int EditRevision = -1;
    private int CommentsVersion = -1;
    private int AliasesVersion = -1;
    private EmevdCatalog EditCatalog;
    private EmevdCodeText Written;
    private int SyncedBoxRevision = -1;

    /// <summary>Set when the file doesn't read back from its own script exactly: then the script is read-only</summary>
    private EmevdCodeError Inexact;

    /// <summary>The last apply's error (the text wasn't applied), and the first warning</summary>
    private EmevdCodeError Problem;
    private EmevdCodeError Warning;

    // The selection last followed
    private EmevdFileWrapper FollowedFile;
    private EMEVD.Event FollowedEvent;
    private int FollowedInstruction = -1;

    private int? PendingJump;

    /// <summary>An apply waiting for the windows to be drawn (EmevdEditorView.Display runs it)</summary>
    private EmevdCodeChange Pending;

    public EmevdCodeView(EmevdEditorView view)
    {
        View = view;
        CodeBox.ShowCurrentLine = true;
        CodeBox.AutoComplete = true;
        CodeBox.Folding = true;
        CodeBox.Completions = Suggest;
        CodeBox.IsLink = IsLink;
        CodeBox.LinkClicked = FollowLink;
        CodeBox.HoverDoc = Hover;
        CodeBox.HoverNumbers = true;

        // A value that refers to something (an entity, flag, row, text, map, cutscene; the event an Initialize Event
        // starts): Ctrl+click goes to it, right-click lists every action. The event call link above keeps its Ctrl+click.
        RefUi.CodeLinks(CodeBox, () => View.Project, RefTargetsAt);
    }

    private EmevdSelection Selection => View.Selection;
    private EmevdComments Comments => View.Project.Handler.EmevdData?.Comments;
    private EmevdAliases Aliases => View.Project.Handler.EmevdData?.Aliases;
    private EmevdCatalog Catalog => View.Project.Handler.EmevdData?.Catalog;

    private string CommentOf(object block) => Comments?.Get(block);

    private Func<object, string> CommentFunc => Comments != null ? CommentOf : null;

    // HasPendingEdit, worked out once per document revision (a whole file's text is long)
    private int PendingCheckedRevision = -1;
    private bool PendingCheckedResult;

    /// <summary>The editor holds text not yet applied to its file</summary>
    public bool HasPendingEdit
    {
        get
        {
            if (EditFile == null || Written == null || Inexact != null)
                return false;
            var revision = CodeBox.State.Document.Revision;
            if (revision == SyncedBoxRevision)
                return false;
            if (revision != PendingCheckedRevision)
            {
                PendingCheckedRevision = revision;
                PendingCheckedResult = CodeBox.GetText() != Written.Text;
            }
            return PendingCheckedResult;
        }
    }

    /// <summary>
    /// Applies the editor's text to its file. now: run the edit straight away (before a save or an undo); otherwise
    /// it runs once every window is drawn.
    /// </summary>
    public void CommitPending(bool now)
    {
        if (HasPendingEdit)
            Apply();
        SyncedBoxRevision = CodeBox.State.Document.Revision;
        if (now)
            Flush();
    }

    /// <summary>Runs an apply made while drawing</summary>
    public void Flush()
    {
        var edit = Pending;
        Pending = null;
        if (edit != null)
            View.Edit(edit);
    }

    private void Apply()
    {
        var file = EditFile;
        if (file?.Emevd == null)
            return;

        var comments = Comments;
        comments?.EnsureLoaded(file);
        var result = EmevdCode.Read(CodeBox.GetText(), file.Emevd, EditCatalog, CommentFunc);
        if (result.Error != null)
        {
            Problem = result.Error;
            Warning = null;
            CodeBox.SetMarkers(new[] { Marker(result.Error, CodeMarkerKind.Error) });
            return;
        }

        Problem = null;
        Warning = result.Warnings.FirstOrDefault();

        void SetComments()
        {
            foreach (var (block, text) in result.Comments)
                comments?.Set(file, block, text ?? "");
        }

        // Nothing but layout or comments changed: the file stays as it is, the text is written again
        if (!result.Changed)
        {
            SetComments();
            Fill(file, true);
            return;
        }

        var edit = new EmevdCodeChange(file, result)
        {
            DisplayName = LOC.Get("EMEVD_Code_Edit", result.Rebuilt, result.Added, result.Removed),
        };
        edit.AfterExecute = () =>
        {
            SetComments();
            AfterChange(file);
        };
        edit.AfterUndo = () => AfterChange(file);

        Pending = edit;
    }

    /// <summary>An event the selection is on may be gone: drop it, and keep the script where it is</summary>
    private void AfterChange(EmevdFileWrapper file)
    {
        if (Selection.SelectedFile != file)
            return;

        if (Selection.SelectedEvent != null && !file.Emevd.Events.Contains(Selection.SelectedEvent))
            Selection.SelectEvent(null);

        FollowedFile = file;
        FollowedEvent = Selection.SelectedEvent;
        FollowedInstruction = Selection.InstructionIndex;
    }

    /// <summary>Writes a file into the editor (its typing undo starts again)</summary>
    private void Fill(EmevdFileWrapper file, bool keepCaret)
    {
        var caret = CodeBox.State.Primary.Caret;
        var sameFile = file == EditFile;

        EditFile = file;
        EditRevision = file.Revision;
        EditCatalog = Catalog;

        var comments = Comments;
        comments?.EnsureLoaded(file);
        CommentsVersion = comments?.Version ?? -1;
        AliasesVersion = Aliases?.Version ?? -1;

        var aliases = Aliases;
        Written = EmevdCode.Write(file.Emevd, EditCatalog, CommentFunc, ev => aliases?.EventDisplayName(file, ev) ?? ev.Name);

        // The script must read back to this very file, or editing it could change what the user didn't touch
        var check = EmevdCode.Read(Written.Text, file.Emevd, EditCatalog, CommentFunc);
        Inexact = check.Error ?? (check.Changed || check.Comments.Count > 0
            ? new EmevdCodeError(0, 0, "EMEVD_Code_Inexact_Detail", check.Rebuilt + check.Added + check.Removed, check.Comments.Count)
            : null);

        CodeBox.SetText(Written.Text, keepFolds: sameFile);
        CodeBox.SetMarkers(check.Warnings.Select(w => Marker(w, CodeMarkerKind.Warning))
            .Concat(check.Error != null ? new[] { Marker(check.Error, CodeMarkerKind.Error) } : Array.Empty<CodeMarker>()));
        SyncedBoxRevision = CodeBox.State.Document.Revision;
        PendingCheckedRevision = -1;

        if (keepCaret && sameFile)
        {
            var line = Math.Clamp(caret.Line, 0, CodeBox.State.Document.LineCount - 1);
            var column = Math.Clamp(caret.Column, 0, CodeBox.State.Document.GetLine(line).Length);
            CodeBox.State.SetCursor(new CodePosition(line, column));
        }

        Problem = null;
        Warning = check.Warnings.FirstOrDefault();
    }

    /// <summary>Text that couldn't be applied (it has an error) is about to be replaced: say so in the log</summary>
    private void ReportDiscarded()
    {
        if (Problem != null && EditFile != null)
            Smithbox.Log(this, LOC.Get("EMEVD_Code_Discarded", EditFile.Name, Problem.Line + 1, ErrorText(Problem)), Microsoft.Extensions.Logging.LogLevel.Warning);
    }

    public void Draw()
    {
        var file = Selection.SelectedFile;
        if (file == null || !file.IsLoaded)
        {
            ImGui.TextDisabled(file?.LoadError ?? LOC.Get("EMEVD_Code_No_File"));
            return;
        }

        if (EditFile != file)
        {
            // Another file was selected: what was typed for the old one is applied to it first
            CommitPending(false);
            ReportDiscarded();
            Fill(file, false);
        }
        else if (!CodeBox.IsActive)
        {
            // The file changed outside the editor (an edit in another window, undo, redo), the layouts were loaded,
            // or comments or names changed
            var commentsMoved = CommentsVersion != (Comments?.Version ?? -1) || AliasesVersion != (Aliases?.Version ?? -1);
            if (EditRevision != file.Revision || EditCatalog != Catalog || commentsMoved && !HasPendingEdit)
            {
                ReportDiscarded();
                Fill(file, true);
            }
        }

        FollowSelection(file);

        DrawHeader(file);

        if (PendingJump is { } jump && !CodeBox.IsActive)
            CodeBox.GoToLine(jump);
        PendingJump = null;

        CodeBox.ReadOnly = Inexact != null;
        CodeBox.Draw("##emevdCodeEdit", new Vector2(-1, -1));

        if (CodeBox.Committed)
            CommitPending(false);

        SelectFromCaret(file);
    }

    // The caret line the selection was last taken from
    private int CaretSelectLine = -1;

    /// <summary>
    /// The caret moved to another line while the user is in the editor: its event (and instruction, while the text is
    /// still as written) becomes the selection in the other windows.
    /// </summary>
    private void SelectFromCaret(EmevdFileWrapper file)
    {
        var line = CodeBox.State.Primary.Caret.Line;
        if (!CodeBox.IsActive)
        {
            CaretSelectLine = line;
            return;
        }
        if (line == CaretSelectLine)
            return;
        CaretSelectLine = line;

        EMEVD.Event ev = null;
        var index = -1;
        if (!HasPendingEdit && Written != null)
        {
            // The nearest written block at or above the line
            for (var l = line; l >= 0; l--)
            {
                if (Written.LineBlocks.TryGetValue(l, out var block))
                {
                    (ev, index) = block;
                    break;
                }
            }
        }
        else if (EventIdAt(line) is long id)
        {
            ev = file.FindEvent(id);
        }

        if (ev == null || !file.Emevd.Events.Contains(ev))
            return;

        if (Selection.SelectedEvent != ev)
            Selection.SelectEvent(ev);
        if (index != Selection.InstructionIndex)
            Selection.SelectInstruction(index);
        Selection.ScrollToEvent = true;
        Selection.ScrollToInstruction = index >= 0;

        // The script is where the selection points: don't jump to it when the selection is followed
        FollowedFile = file;
        FollowedEvent = ev;
        FollowedInstruction = index;
    }

    /// <summary>The ID of the event header at or above a line, read from the text as it is</summary>
    private long? EventIdAt(int line)
    {
        var doc = CodeBox.State.Document;
        for (var l = Math.Min(line, doc.LineCount - 1); l >= 0; l--)
        {
            var text = doc.GetLine(l);
            if (!text.StartsWith("event "))
                continue;
            var parts = text.Split(new[] { ' ', '\t', ':' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 1 && long.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var id) ? id : null;
        }
        return null;
    }

    /// <summary>Scrolls to the event or instruction selected in another window</summary>
    private void FollowSelection(EmevdFileWrapper file)
    {
        var ev = Selection.SelectedEvent;
        var index = Selection.InstructionIndex;
        if (file == FollowedFile && ev == FollowedEvent && index == FollowedInstruction)
            return;

        FollowedFile = file;
        FollowedEvent = ev;
        FollowedInstruction = index;

        if (Written == null || ev == null)
            return;
        if (index >= 0 && Written.InstructionLines.TryGetValue((ev, index), out var line))
            PendingJump = line;
        else if (Written.EventLines.TryGetValue(ev, out var header))
            PendingJump = header;
    }

    private void DrawHeader(EmevdFileWrapper file)
    {
        ImGui.Text(file.Name);
        ImGui.SameLine();
        ImGui.TextDisabled(LOC.Get("EMEVD_Code_Events", file.Emevd.Events.Count));
        ImGui.SameLine();
        ImGui.TextDisabled(Icons.QuestionCircle);
        GUI.Tooltip(LOC.Get("EMEVD_Code_Help_TT"));

        if (HasPendingEdit)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_ModifiedFilter_Text, LOC.Get("EMEVD_Code_Not_Applied"));
            GUI.Tooltip(LOC.Get("EMEVD_Code_Not_Applied_TT"));
        }

        if (Inexact != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, $"{Icons.ExclamationTriangle} {LOC.Get("EMEVD_Code_Inexact")}");
            GUI.Tooltip(LOC.Get("EMEVD_Code_Inexact_TT", ErrorText(Inexact)));
        }

        if (Problem != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get("EMEVD_Code_Problem", Problem.Line + 1, Problem.Column + 1, ErrorText(Problem)));
            if (ImGui.IsItemClicked())
                CodeBox.GoToLine(Problem.Line);
            GUI.Tooltip(LOC.Get("EMEVD_Code_Problem_TT"));
        }
        else if (Warning != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Code_Warning", Warning.Line + 1, ErrorText(Warning)));
            if (ImGui.IsItemClicked())
                CodeBox.GoToLine(Warning.Line);
        }

        ImGui.Separator();
    }

    private static string ErrorText(EmevdCodeError e) => LOC.Get(e.Key, e.Args ?? Array.Empty<object>());

    private static CodeMarker Marker(EmevdCodeError e, CodeMarkerKind kind) => new(e.Line, e.Column, e.Column, kind, ErrorText(e));

    // --- links: Ctrl+click the event ID of an Initialize Event ---

    /// <summary>The instruction a word is an arg of: its layout and the arg's index, from the line's text</summary>
    private (EmevdInstrDef Def, int ArgIndex)? ArgAt(CodeWordHit word)
    {
        var line = CodeBox.State.Document.GetLine(word.Start.Line);
        var open = line.IndexOf('(');
        if (open < 0 || word.Start.Column <= open)
            return null;

        var head = line[..open].Trim();
        if (head.StartsWith("else "))
            head = head[5..].Trim();
        if (EmevdCodeNames.For(EditCatalog).Key(head, out var def) == null || def == null)
            return null;

        var index = 0;
        var quoted = false;
        for (var i = open + 1; i < word.Start.Column; i++)
        {
            if (line[i] == '"')
                quoted = !quoted;
            else if (line[i] == ',' && !quoted)
                index++;
        }
        return (def, index);
    }

    private long? CallTargetAt(CodeWordHit word)
    {
        if (word.Kind != CodeTokenKind.Number || !long.TryParse(word.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
            return null;
        if (ArgAt(word) is not var (def, index))
            return null;

        var flow = EmevdControlFlow.Find(EditCatalog?.Game, def.Bank, def.ID);
        if (flow.Kind != EmevdFlowKind.Call)
            return null;
        var (offsets, _) = EmevdDecoded.Offsets(def.Args.Select(a => a.Type).ToList());
        return offsets.IndexOf(flow.ArgOffset) == index ? id : null;
    }

    private bool IsLink(CodeWordHit word) => CallTargetAt(word) != null;

    private void FollowLink(CodeWordHit word)
    {
        if (CallTargetAt(word) is not long id || EditFile == null)
            return;

        var bank = View.Project.Handler.EmevdData?.PrimaryBank;
        var (file, ev) = bank?.ResolveEvent(EditFile, id) ?? (null, null);
        if (file == null || ev == null)
            return;
        Selection.JumpTo(file, ev);
    }

    // --- shared references: what a value word refers to (Ctrl+click, right-click, hover hint) ---

    // The last word looked up (Ctrl+hover asks every frame): its document revision, line and column
    private (int Revision, int Line, int Column) RefCacheKey = (-1, -1, -1);
    private IReadOnlyList<RefTarget> RefCacheValue = Array.Empty<RefTarget>();

    /// <summary>
    /// The references a value in an instruction's args is, read from the line as typed: through its arg's role, or
    /// for an Initialize Event's passed arg, the roles the started event uses it with. An arg a parameter sets has
    /// none (its value comes from the caller). The event ID of an Initialize Event is the event it starts.
    /// </summary>
    private IReadOnlyList<RefTarget> RefTargetsAt(CodeWordHit w)
    {
        if (EditFile == null || EditCatalog == null || w.Kind is not (CodeTokenKind.Number or CodeTokenKind.Constant))
            return Array.Empty<RefTarget>();

        var key = (CodeBox.State.Document.Revision, w.Start.Line, w.Start.Column);
        if (key == RefCacheKey)
            return RefCacheValue;

        RefCacheKey = key;
        RefCacheValue = Array.Empty<RefTarget>();

        // The event an Initialize Event starts (its own Ctrl+click goes there; right-click lists the rest)
        if (CallTargetAt(w) is long called)
        {
            if (View.RoleLinks.Resolve(EditFile, called) is { File: EmevdFileWrapper calledFile, Event: not null })
                RefCacheValue = new[] { RefTarget.EmevdEvent(calledFile.Name, called) };
            return RefCacheValue;
        }

        var text = CodeBox.State.Document.GetLine(w.Start.Line);
        if (ValueArgAt(w, text) is not var (line, arg, _) || line.Params.ContainsKey(arg.Offset))
            return RefCacheValue;

        RefCacheValue = View.RoleLinks.ArgTargets(EditFile, line, arg);
        return RefCacheValue;
    }

    /// <summary>The instruction line (as typed) and the arg a value word is, or null</summary>
    private (EmevdLine Line, EmevdArg Arg, (int Start, int End, int Offset) Span)? ValueArgAt(CodeWordHit w, string text)
    {
        var line = EmevdCode.ReadLine(text, EditCatalog, out var spans);
        if (line == null || !line.Decoded.Fits)
            return null;

        var span = spans.FirstOrDefault(s => s.End > s.Start && w.Start.Column >= s.Start && w.Start.Column < s.End);
        if (span.End == 0)
            return null;
        var arg = line.Decoded.Args.FirstOrDefault(a => a.Offset == span.Offset);
        if (arg.Def == null)
            return null;

        return (line, arg, span);
    }

    // --- autocomplete: instructions, enum value names ---

    private IEnumerable<CodeCompletionItem> Suggest(CodeCompletionContext ctx)
    {
        if (ctx.InStringOrComment)
            yield break;

        var names = EmevdCodeNames.For(EditCatalog);
        foreach (var (name, def) in names.Named)
            yield return new CodeCompletionItem(name, CodeCompletionKind.Method, Signature(name, def));

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (name, key) in names.EnumValues)
        {
            if (seen.Add(name))
                yield return new CodeCompletionItem(name, CodeCompletionKind.Constant, EditCatalog?.FindEnum(key)?.DisplayName);
        }
    }

    private static string Signature(string name, EmevdInstrDef def)
    {
        var args = string.Join(", ", def.Args.Select(a => a.Optional ? $"[{a.DisplayName}]" : a.DisplayName));
        return $"{name}({args})";
    }

    // --- hover: an instruction's layout; what a value refers to; what a parameter slot is used as ---

    private CodeHoverDoc Hover(CodeWordHit w)
    {
        if (!w.IsWord || EditCatalog == null)
            return null;

        var line = CodeBox.State.Document.GetLine(w.Start.Line);
        if (!line[w.End.Column..].TrimStart().StartsWith('('))
            return ValueHover(w, line);
        if (EmevdCodeNames.For(EditCatalog).Key(w.Text, out var def) == null || def == null)
            return null;

        var ps = def.Args.Select(a =>
        {
            var e = EditCatalog.FindEnum(a.EnumKey);
            var format = EmevdDecoded.TypeName(a.Type) + (e != null ? $", {e.DisplayName}" : "") + (a.Role != EmevdArgRole.None ? $", {a.Role}" : "");
            return new CodeHoverParam(a.DisplayName, format, null, a.Optional);
        }).ToList();

        var notes = new List<string> { LOC.Get("EMEVD_Code_Hover_Id", def.Key, def.Class?.DisplayName ?? "") };
        if (!string.IsNullOrEmpty(def.JapaneseName))
            notes.Add(def.JapaneseName);
        if (!string.IsNullOrEmpty(def.Confidence))
            notes.Add(LOC.Get("EMEVD_Code_Hover_Confidence", def.Confidence));

        return new CodeHoverDoc
        {
            Signature = Signature(w.Text, def) + (def.RepeatLastArg ? " …" : ""),
            Params = ps,
            Notes = notes,
            Unverified = def.Confidence is "Borrowed" or "Inferred" or "Exe",
        };
    }

    /// <summary>Notes listed in a hover, at most</summary>
    private const int HoverNoteMax = 6;

    private (object File, EMEVD.Event Event) Resolve(object from, long id)
    {
        var bank = View.Project.Handler.EmevdData?.PrimaryBank;
        var (file, ev) = bank?.ResolveEvent(from as EmevdFileWrapper, id) ?? (null, null);
        return (file, ev);
    }

    private static string FileName(object file) => (file as EmevdFileWrapper)?.Name ?? "";

    /// <summary>
    /// A value or parameter slot in an instruction's args, read from the line as typed. A value: what it refers to,
    /// through its own arg's role or, for an Initialize Event's passed arg, the roles of the args the started event
    /// writes it into (EmevdValueRoles). A slot (X0_4): what the event uses it as, and what the file's callers pass.
    /// </summary>
    private CodeHoverDoc ValueHover(CodeWordHit w, string text)
    {
        if (EditFile == null || w.Kind is not (CodeTokenKind.Number or CodeTokenKind.Constant or CodeTokenKind.Builtin))
            return null;

        var line = EmevdCode.ReadLine(text, EditCatalog, out var spans);
        if (line == null || !line.Decoded.Fits)
            return null;

        var span = spans.FirstOrDefault(s => s.End > s.Start && w.Start.Column >= s.Start && w.Start.Column < s.End);
        if (span.End == 0)
            return null;
        var arg = line.Decoded.Args.FirstOrDefault(a => a.Offset == span.Offset);
        if (arg.Def == null)
            return null;

        if (line.Params.TryGetValue(arg.Offset, out var slot) && w.Kind == CodeTokenKind.Builtin)
            return SlotHover(w, slot.SourceStartByte, slot.ByteCount);

        if (line.Params.ContainsKey(arg.Offset))
            return null;

        var uses = EmevdValueRoles.Uses(EditCatalog, EditFile, line, arg, Resolve);
        var described = new List<string>();
        var notes = new List<string>();
        foreach (var use in uses)
        {
            var value = use.Path.Count == 0 ? EmevdRoleLinks.ValueOf(arg) : EmevdValueRoles.ValueAt(use, arg.Int);
            var desc = View.RoleLinks.DescribeValue(use.Line, use.Arg, value, EditFile) ?? EmevdRoleLinks.RoleName(use.Arg.Def.Role);
            if (!described.Contains(desc))
                described.Add(desc);

            if (use.Path.Count > 0 && notes.Count <= HoverNoteMax)
            {
                var chain = string.Join(" → ", use.Path.Select(s => LOC.Get("EMEVD_Code_Hover_Step", s.Event.ID, FileName(s.File), EmevdScript.SlotName(s.Source, s.Size))));
                notes.Add(LOC.Get("EMEVD_Code_Hover_Passed", chain, use.Line.Name, EmevdFormat.ArgName(use.Arg)));
            }
        }

        // A passed value the started event doesn't use with a known meaning: say where it goes
        if (uses.Count == 0 && EmevdValueRoles.IsPassed(line, arg))
        {
            var (file, target) = Resolve(EditFile, line.CallTarget);
            if (target == null)
                return null;
            var source = arg.Offset - EmevdValueRoles.PassedStart(line);
            described.Add(LOC.Get("EMEVD_Code_Hover_Passed_Plain", target.ID, FileName(file), EmevdScript.SlotName(source, arg.Size)));
        }

        if (described.Count == 0)
            return null;
        if (notes.Count > HoverNoteMax)
            notes[HoverNoteMax] = LOC.Get("EMEVD_Code_Hover_More", uses.Count(u => u.Path.Count > 0) - HoverNoteMax);

        return new CodeHoverDoc
        {
            Signature = LOC.Get("EMEVD_Code_Hover_Value", text[span.Start..span.End], EmevdFormat.ArgName(arg)),
            Description = string.Join("\n\n", described),
            // What Ctrl+click and right-click do with what the value refers to
            Notes = notes.Take(HoverNoteMax + 1).Concat(RefUi.HoverNotes(View.Project, RefTargetsAt(w))).ToList(),
        };
    }

    /// <summary>X&lt;source&gt;_&lt;size&gt;: what the event (as in the file) uses it as, and what this file's callers pass for it</summary>
    private CodeHoverDoc SlotHover(CodeWordHit w, long source, int size)
    {
        if (EventIdAt(w.Start.Line) is not long id || EditFile.FindEvent(id) is not { } ev)
            return null;

        var lines = new List<string> { LOC.Get("EMEVD_Code_Hover_Slot_Desc", source, size) };

        var uses = EmevdValueRoles.SlotUses(EditCatalog, EditFile, ev, source, size, Resolve);
        var used = uses.Select(u => LOC.Get("EMEVD_Code_Hover_Slot_Used", EmevdRoleLinks.RoleName(u.Arg.Def.Role), u.Line.Name, EmevdFormat.ArgName(u.Arg)))
            .Distinct().ToList();
        lines.Add(used.Count > 0 ? string.Join("\n", used) : LOC.Get("EMEVD_Code_Hover_Slot_Unused"));

        // What the file's own Initialize Events pass for it
        var notes = new List<string>();
        var callers = 0;
        var startedHere = Resolve(EditFile, id).Event == ev;
        foreach (var caller in startedHere ? EditFile.Emevd.Events : new List<EMEVD.Event>())
        {
            var script = EmevdScript.Build(EditCatalog, caller);
            foreach (var call in script.Lines.Where(l => l.Kind == EmevdBlockKind.Call && !l.CallTargetIsParam && l.CallTarget == id && l.Decoded.Fits))
            {
                var passed = call.Decoded.Args.FirstOrDefault(a => a.Offset == EmevdValueRoles.PassedStart(call) + source);
                if (passed.Def == null)
                    continue;

                callers++;
                if (notes.Count >= HoverNoteMax)
                    continue;

                string value;
                if (call.Params.TryGetValue(passed.Offset, out var p))
                {
                    value = EmevdScript.SlotName(p.SourceStartByte, p.ByteCount);
                }
                else
                {
                    var first = uses.FirstOrDefault();
                    var v = first != null ? EmevdValueRoles.ValueAt(first, passed.Int) : EmevdRoleLinks.ValueOf(passed);
                    var desc = first != null ? View.RoleLinks.DescribeValue(first.Line, first.Arg, v, EditFile) : null;
                    value = desc != null ? $"{v}: {desc}" : v.ToString(CultureInfo.InvariantCulture);
                }
                notes.Add(LOC.Get("EMEVD_Code_Hover_Caller", caller.ID, value));
            }
        }
        if (callers > notes.Count)
            notes.Add(LOC.Get("EMEVD_Code_Hover_More", callers - notes.Count));

        return new CodeHoverDoc
        {
            Signature = LOC.Get("EMEVD_Code_Hover_Slot", w.Text),
            Description = string.Join("\n\n", lines),
            Notes = notes,
        };
    }
}
