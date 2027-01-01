using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using System.Numerics;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The Code window: the selected ESD file as a script (Framework/EsdScript.cs) in a code editor. Typing is applied
/// when the editor is left (a click elsewhere, Escape, a save, an undo): the script is read back and every machine it
/// changes is replaced, as one undo step. A script with an error isn't applied; the error shows above the editor and
/// the text stays for fixing. Inside the editor Ctrl+Z undoes typing; once applied, the edit is undone from the Edit
/// menu like any other. Selecting a machine or state elsewhere scrolls the script to it; Ctrl+click a machine name or
/// a goto's state selects it.
/// </summary>
public class EsdCodeView
{
    private readonly EsdEditorView View;
    private readonly CodeEditorWidget CodeBox = new(EsdScriptLanguage.Instance);

    // The file the text belongs to, what it was written from, and the editor's document revision when it last
    // matched the file
    private EsdFileWrapper EditFile;
    private int EditRevision = -1;
    private int CommentsVersion = -1;
    private int AliasesVersion = -1;
    private EsdKindCatalog EditCatalog;
    private EsdScriptText Written;

    // The machines last written and read, so a refill after an edit writes and checks only those it touched
    private readonly EsdScriptCache ScriptCache = new();
    private int SyncedBoxRevision = -1;

    /// <summary>Set when the file doesn't read back from its own script exactly: then the script is read-only</summary>
    private EsdScriptError Inexact;

    /// <summary>The last apply's error (the text wasn't applied), and its first warning</summary>
    private EsdScriptError Problem;
    private EsdScriptError Warning;

    // The selection last followed
    private EsdFileWrapper FollowedFile;
    private long? FollowedMachine;
    private long FollowedState = -1;

    private int? PendingJump;

    public EsdCodeView(EsdEditorView view)
    {
        View = view;
        CodeBox.ShowCurrentLine = true;
        CodeBox.AutoComplete = true;
        CodeBox.Folding = true;
        CodeBox.Completions = Suggest;
        CodeBox.IsLink = IsLink;
        CodeBox.LinkClicked = FollowLink;
        CodeBox.HoverDoc = w => EsdHoverDocs.For(w, CodeBox.State.Document, View.Project.Descriptor.ProjectType, EditCatalog);

        // A literal arg that refers to something (a flag, param row, item, text entry, entity): Ctrl+click goes to it,
        // right-click lists every action. The machine and state links above keep their Ctrl+click.
        RefUi.CodeLinks(CodeBox, () => View.Project, RefTargetsAt);
    }

    private EsdSelection Selection => View.Selection;
    private EsdComments Comments => View.Project.Handler.EsdData?.Comments;
    private EsdAliases Aliases => View.Project.Handler.EsdData?.Aliases;

    private EsdKindCatalog CatalogFor(EsdFileWrapper file) => View.Project.Handler.EsdData?.Catalog?.For(file.Kind);

    private string CommentOf(object block) => Comments?.Get(block);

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
            Apply(now);
        SyncedBoxRevision = CodeBox.State.Document.Revision;
    }

    private void Apply(bool now)
    {
        var file = EditFile;
        if (file?.Esd == null)
            return;

        var comments = Comments;
        comments?.EnsureLoaded(file);
        var result = EsdScript.Read(CodeBox.GetText(), file.Esd, EditCatalog, comments != null ? CommentOf : null, ScriptCache);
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

        var op = new EsdDictContentOp<Dictionary<long, ESD.State>>(file.Esd.StateGroups, result.Machines);
        var what = LOC.Get("ESD_Code_Edit", result.Rebuilt, result.Added, result.Removed);
        var edit = new EsdEditAction(file.Container, op, what)
        {
            File = file,
            AfterExecute = () =>
            {
                SetComments();
                if (Selection.SelectedFile == file)
                {
                    // The blocks were replaced: the old selected block is gone, and so may be the machine
                    Selection.ClearItem();
                    if (Selection.SelectedMachine is long m && !file.Esd.StateGroups.ContainsKey(m) && file.Esd.StateGroups.Count > 0)
                        Selection.SelectMachine(file.Esd.StateGroups.Keys.First());
                    // The script stays where it was: this isn't a selection to scroll to
                    FollowedFile = file;
                    FollowedMachine = Selection.SelectedMachine;
                    FollowedState = Selection.SelectedState;
                }
            }
        };

        if (now)
            View.Commands.RunNow(edit);
        else
            View.Commands.Queue(edit);
    }

    /// <summary>Writes a file into the editor (its typing undo starts again)</summary>
    private void Fill(EsdFileWrapper file, bool keepCaret)
    {
        var caret = CodeBox.State.Primary.Caret;
        var sameFile = file == EditFile;
        if (!sameFile)
            ScriptCache.Clear();

        EditFile = file;
        EditRevision = file.Container.Revision;
        EditCatalog = CatalogFor(file);

        var comments = Comments;
        comments?.EnsureLoaded(file);
        CommentsVersion = comments?.Version ?? -1;

        AliasesVersion = Aliases?.Version ?? -1;
        Written = EsdScript.Write(file.Esd, EditCatalog, comments != null ? CommentOf : null, id => EsdFormat.MachineName(file, id), ScriptCache);

        // The script must read back to this very file, or editing it could change what the user didn't touch
        var check = EsdScript.Read(Written.Text, file.Esd, EditCatalog, comments != null ? CommentOf : null, ScriptCache);
        Inexact = check.Error ?? (check.Changed || check.Comments.Count > 0 ? new EsdScriptError(0, 0, "ESD_Code_Inexact_Detail", check.Rebuilt, check.Comments.Count) : null);

        // The same file written again (after an edit): its folds stay
        CodeBox.SetText(Written.Text, keepFolds: sameFile);
        // What reads but looks wrong in the text as written (a goto to a missing state), and why it's read-only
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

        // The text is the file's own again: no unapplied problem, and warnings at their lines in this text
        Problem = null;
        Warning = check.Warnings.FirstOrDefault();
    }

    /// <summary>Text that couldn't be applied (it has an error) is about to be replaced: say so in the log</summary>
    private void ReportDiscarded()
    {
        if (Problem != null && EditFile != null)
            Smithbox.Log(this, LOC.Get("ESD_Code_Discarded", EditFile.Name, Problem.Line + 1, ErrorText(Problem)), Microsoft.Extensions.Logging.LogLevel.Warning);
    }

    public void Draw()
    {
        var file = Selection.SelectedFile;
        if (file?.Esd == null)
        {
            ImGui.TextDisabled(LOC.Get("ESD_Code_No_File"));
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
            // The file changed outside the editor (an edit in another window, undo, redo), the catalogue was
            // loaded, or comments changed
            var comments = Comments?.Version ?? -1;
            if (EditRevision != file.Container.Revision || EditCatalog != CatalogFor(file) || (CommentsVersion != comments || AliasesVersion != (Aliases?.Version ?? -1)) && !HasPendingEdit)
            {
                ReportDiscarded();
                Fill(file, true);
                Problem = null;
            }
        }

        FollowSelection(file);

        DrawHeader(file);

        if (PendingJump is { } jump && !CodeBox.IsActive)
            CodeBox.GoToLine(jump);
        PendingJump = null;

        CodeBox.ReadOnly = Inexact != null;
        CodeBox.Draw("##esdCodeEdit", new Vector2(-1, -1));

        if (CodeBox.Committed)
            CommitPending(false);

        SelectFromCaret(file);
    }

    // The caret line the selection was last taken from (-1: none yet)
    private int CaretSelectLine = -1;

    /// <summary>
    /// The caret moved to another line while the user is in the editor: its machine and state (the innermost state
    /// block holding it) become the selection in the other windows. Read from the text as it is, so it works while
    /// typing; a state written without a number, or one the file doesn't hold yet, selects only the machine.
    /// </summary>
    private void SelectFromCaret(EsdFileWrapper file)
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

        var (machine, state) = CaretPlace(line);
        if (machine is not long m || !file.Esd.StateGroups.TryGetValue(m, out var states))
            return;

        if (Selection.SelectedMachine != m)
            Selection.SelectMachine(m);
        if (state is long s && states.TryGetValue(s, out var st))
        {
            if (Selection.SelectedState != s)
                Selection.SelectItem(st, s);
        }
        else if (Selection.SelectedState >= 0)
        {
            Selection.ClearItem();
        }

        // The script is where the selection points: don't jump to it when the selection is followed
        FollowedFile = file;
        FollowedMachine = Selection.SelectedMachine;
        FollowedState = Selection.SelectedState;
    }

    /// <summary>The machine (by its def) and innermost state block a line is in, read upward from the line</summary>
    private (long? Machine, long? State) CaretPlace(int line)
    {
        var doc = CodeBox.State.Document;
        long? state = null;
        var stateFound = false;
        var lowest = int.MaxValue; // the lowest indent from the line up to here: a block above must start left of it
        for (var l = Math.Min(line, doc.LineCount - 1); l >= 0; l--)
        {
            var text = doc.GetLine(l);
            var indent = 0;
            var i = 0;
            for (; i < text.Length && text[i] is ' ' or '\t'; i++)
                indent = text[i] == '\t' ? (indent / 4 + 1) * 4 : indent + 1;
            if (i == text.Length || text[i] == '#')
                continue;

            var rest = text[i..].TrimEnd();
            if (indent == 0)
            {
                if (rest.StartsWith("def ") && rest.IndexOf('(') is var open && open > 4)
                    return (EsdScript.MachineId(rest[4..open].Trim()), state);
                return (null, null);
            }

            if (!stateFound && (l == line || indent < lowest) && (rest.StartsWith("state ") || rest.StartsWith("state:") || rest.StartsWith("state\t")))
            {
                stateFound = true;
                var number = rest[5..].TrimEnd(':').Trim();
                state = long.TryParse(number, System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out var id) ? id : null;
            }
            lowest = Math.Min(lowest, indent);
        }
        return (null, null);
    }

    /// <summary>Scrolls to the machine or state selected in another window</summary>
    private void FollowSelection(EsdFileWrapper file)
    {
        var machine = Selection.SelectedMachine;
        var state = Selection.SelectedState;
        if (file == FollowedFile && machine == FollowedMachine && state == FollowedState)
            return;

        FollowedFile = file;
        FollowedMachine = machine;
        FollowedState = state;

        if (Written == null || machine is not long m)
            return;
        if (state >= 0 && Written.StateLines.TryGetValue((m, state), out var stateLine))
            PendingJump = stateLine;
        else if (Written.MachineLines.TryGetValue(m, out var machineLine))
            PendingJump = machineLine;
    }

    private void DrawHeader(EsdFileWrapper file)
    {
        ImGui.Text(file.Name);
        ImGui.SameLine();
        ImGui.TextDisabled(LOC.Get("ESD_Code_Machines", file.Esd.StateGroups.Count));
        ImGui.SameLine();
        ImGui.TextDisabled(Icons.QuestionCircle);
        GUI.Tooltip(LOC.Get("ESD_Code_Help_TT"));

        if (HasPendingEdit)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_ModifiedFilter_Text, LOC.Get("ESD_Code_Not_Applied"));
            GUI.Tooltip(LOC.Get("ESD_Code_Not_Applied_TT"));
        }

        if (Inexact != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, $"{Icons.ExclamationTriangle} {LOC.Get("ESD_Code_Inexact")}");
            GUI.Tooltip(LOC.Get("ESD_Code_Inexact_TT", ErrorText(Inexact)));
        }

        if (Problem != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get("ESD_Code_Problem", Problem.Line + 1, Problem.Column + 1, ErrorText(Problem)));
            if (ImGui.IsItemClicked())
                CodeBox.GoToLine(Problem.Line);
            GUI.Tooltip(LOC.Get("ESD_Code_Problem_TT"));
        }
        else if (Warning != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_Code_Warning", Warning.Line + 1, ErrorText(Warning)));
            if (ImGui.IsItemClicked())
                CodeBox.GoToLine(Warning.Line);
        }

        ImGui.Separator();
    }

    private static string ErrorText(EsdScriptError e) => LOC.Get(e.Key, e.Args ?? Array.Empty<object>());

    private static CodeMarker Marker(EsdScriptError e, CodeMarkerKind kind) => new(e.Line, e.Column, e.Column, kind, ErrorText(e));

    // --- links: Ctrl+click a machine name, or the state of a goto / state line ---

    private bool IsLink(CodeWordHit word)
    {
        if (word.Kind == CodeTokenKind.Function && EsdScript.MachineId(word.Text) != null)
            return true;
        return word.Kind == CodeTokenKind.Number && StateNumberAt(word) != null;
    }

    private long? StateNumberAt(CodeWordHit word)
    {
        if (!long.TryParse(word.Text, out var id))
            return null;
        var before = CodeBox.State.Document.GetLine(word.Start.Line)[..word.Start.Column].TrimEnd();
        return before.EndsWith("goto") ? id : null;
    }

    private void FollowLink(CodeWordHit word)
    {
        var file = EditFile;
        if (file?.Esd == null || Written == null)
            return;

        if (word.Kind == CodeTokenKind.Function && EsdScript.MachineId(word.Text) is long machine)
        {
            if (Written.MachineLines.TryGetValue(machine, out var line))
                CodeBox.GoToLine(line);
            Selection.GoToMachine(machine);
            return;
        }

        if (StateNumberAt(word) is long state && MachineAt(word.Start.Line) is long m)
        {
            if (Written.StateLines.TryGetValue((m, state), out var line))
                CodeBox.GoToLine(line);
            Selection.SelectMachine(m);
            Selection.GoToState(state);
            // Already where it should be: don't jump again when the selection is followed
            FollowedFile = file;
            FollowedMachine = m;
            FollowedState = state;
        }
    }

    /// <summary>The machine whose def holds a line (as written; edits since can shift it)</summary>
    private long? MachineAt(int line)
    {
        long? best = null;
        var bestLine = -1;
        foreach (var (id, at) in Written.MachineLines)
        {
            if (at <= line && at > bestLine)
            {
                best = id;
                bestLine = at;
            }
        }
        return best;
    }

    // --- shared references: a literal arg of a command or function that refers to something ---

    // The last word looked up (Ctrl+hover asks every frame): its document revision, line and column
    private (int Revision, int Line, int Column) RefCacheKey = (-1, -1, -1);
    private IReadOnlyList<RefTarget> RefCacheValue = Array.Empty<RefTarget>();

    /// <summary>
    /// The references a number is, read from the line as typed: when it is a whole arg of a command (a statement) or a
    /// function call, the role of that arg (EsdRoles; an item's param from the call's item type arg). Machines and
    /// states keep the view's own links.
    /// </summary>
    private IReadOnlyList<RefTarget> RefTargetsAt(CodeWordHit w)
    {
        if (EditFile?.Esd == null || EditCatalog == null || w.Kind != CodeTokenKind.Number)
            return Array.Empty<RefTarget>();

        var key = (CodeBox.State.Document.Revision, w.Start.Line, w.Start.Column);
        if (key == RefCacheKey)
            return RefCacheValue;
        RefCacheKey = key;
        RefCacheValue = Array.Empty<RefTarget>();

        var line = CodeBox.State.Document.GetLine(w.Start.Line);
        if (CallAround(line, w.Start.Column) is not var (name, nameStart, args, index))
            return RefCacheValue;

        // The arg must be just this literal (a sign allowed)
        var argText = line[args[index].Start..args[index].End].Trim();
        if (!long.TryParse(argText, System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out var value))
            return RefCacheValue;

        // A statement is a command; anything else (a condition, an argument) a function (as the hover docs)
        var statement = string.IsNullOrWhiteSpace(line[..nameStart]);
        EsdCallDef command = EsdScript.CommandKey(EditCatalog, name) is { } ck ? EditCatalog.Command(ck.Bank, ck.Id) : null;
        EsdCallDef function = EsdExprText.FunctionId(EditCatalog, name) is { } fid ? EditCatalog.Function(fid) : null;
        var def = statement ? command ?? function : function ?? command;
        if (def == null)
            return RefCacheValue;

        var role = View.Links.RoleOf(def, index);
        if (role.Kind is EsdRoleKind.None or EsdRoleKind.Machine)
            return RefCacheValue;

        // An item: the item type arg of the same call, as a number or the enum value's name
        long? selector = null;
        if (role.Kind == EsdRoleKind.Item && role.Selector >= 0 && role.Selector < args.Count && role.Selector < def.Args.Count)
        {
            var selText = line[args[role.Selector].Start..args[role.Selector].End].Trim();
            if (long.TryParse(selText, System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out var s))
                selector = s;
            else if (EditCatalog.FindEnum(def.Args[role.Selector].Enum) is { } e)
            {
                var matches = e.Values.Where(v => v.Value == selText).ToList();
                if (matches.Count == 1)
                    selector = matches[0].Key;
            }
        }

        RefCacheValue = View.Links.Targets(role, value, def, selector, EditCatalog);
        return RefCacheValue;
    }

    /// <summary>
    /// The innermost call whose parentheses hold a column of a line: its name, where the name starts, its args'
    /// ranges (top-level commas; strings skipped) and which arg holds the column. Null when the column isn't in a call.
    /// </summary>
    private static (string Name, int NameStart, List<(int Start, int End)> Args, int Index)? CallAround(string line, int column)
    {
        // The open parentheses before the column, innermost last
        var opens = new Stack<int>();
        var quoted = false;
        for (var i = 0; i < column && i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
                quoted = !quoted;
            else if (quoted)
                continue;
            else if (c == '#')
                return null;
            else if (c == '(')
                opens.Push(i);
            else if (c == ')' && opens.Count > 0)
                opens.Pop();
        }
        if (quoted || opens.Count == 0)
            return null;

        var open = opens.Peek();
        var nameEnd = open;
        while (nameEnd > 0 && line[nameEnd - 1] == ' ')
            nameEnd--;
        var nameStart = nameEnd;
        while (nameStart > 0 && (char.IsLetterOrDigit(line[nameStart - 1]) || line[nameStart - 1] == '_'))
            nameStart--;
        if (nameStart == nameEnd)
            return null;

        // The call's args, to its closing parenthesis
        var args = new List<(int Start, int End)>();
        var depth = 0;
        var start = open + 1;
        var index = -1;
        quoted = false;
        for (var i = open + 1; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
                quoted = !quoted;
            else if (quoted)
                continue;
            else if (c == '(')
                depth++;
            else if (c == ')' && depth > 0)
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

        return index < 0 ? null : (line[nameStart..nameEnd], nameStart, args, index);
    }

    // --- autocomplete: commands, functions and the file's machines ---

    private IEnumerable<CodeCompletionItem> Suggest(CodeCompletionContext ctx)
    {
        if (ctx.InStringOrComment)
            yield break;

        var cat = EditCatalog;
        if (cat != null)
        {
            foreach (var (name, def) in EsdScript.NamedCommands(cat))
                yield return new CodeCompletionItem(name, CodeCompletionKind.Method, Signature(name, def));
            foreach (var (id, def) in cat.Functions)
            {
                var name = EsdExprText.FunctionName(cat, id);
                if (!name.StartsWith('f') || name.Length < 2 || !char.IsAsciiDigit(name[1]))
                    yield return new CodeCompletionItem(name, CodeCompletionKind.Function, Signature(name, def));
            }
        }

        if (EditFile?.Esd != null)
        {
            foreach (var id in EditFile.Esd.StateGroups.Keys)
            {
                var alias = EsdFormat.MachineName(EditFile, id);
                yield return new CodeCompletionItem(EsdScript.MachineName(id), CodeCompletionKind.Function, alias.Length > 0 ? alias : null);
            }
        }
    }

    private static string Signature(string name, EsdCallDef def)
    {
        if (def == null)
            return null;
        var args = string.Join(", ", def.Args.Select(a => a.Optional ? $"[{a.Name}]" : a.Name));
        var sig = $"{name}({args})";
        return string.IsNullOrEmpty(def.Comment) ? sig : $"{sig}  {def.Comment}";
    }
}
