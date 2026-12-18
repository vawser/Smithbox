using Hexa.NET.ImGui;
using StudioCore.Application;
using System.Numerics;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Autocomplete: a list of suggestions under the caret while typing a name (after 2 letters, or right after ':' or '.'),
/// or on Ctrl+Space. Up / Down / Page Up / Page Down choose, Tab or Enter insert, Escape closes.
/// Suggestions come from <see cref="Completions"/> (the view's own, most specific first), the language's keywords and
/// standard names, and the words in the document (after "x:", the names seen after "x:").
/// </summary>
public sealed partial class CodeEditorWidget
{
    /// <summary>
    /// Whether the suggestion list is offered (also needs Preferences > Interface > Script Editor > Autocomplete).
    /// Never while read-only.
    /// </summary>
    public bool AutoComplete { get; set; }

    /// <summary>
    /// The view's own suggestions for a context, most specific first (null: words and keywords only). Called on every
    /// keystroke while the list is shown, so it should only enumerate what is already known.
    /// </summary>
    public Func<CodeCompletionContext, IEnumerable<CodeCompletionItem>> Completions { get; set; }

    private const int CompletionRows = 10;

    private CodeWordIndex WordIndex;
    private bool CompletionOpen;
    private bool CompletionPending;
    private bool CompletionHovered;
    private bool CompletionScroll;
    private int CompletionIndex;
    private int CompletionRevision = -1;
    private CodePosition CompletionCaret;
    private CodeCompletionContext CompletionContext;
    private List<CodeCompletionItem> CompletionItems = new();

    private bool CompletionEnabled => AutoComplete && !ReadOnly && CFG.Current.Interface.Interface_CodeEditor_AutoComplete;

    private void CloseCompletion()
    {
        CompletionOpen = false;
        CompletionPending = false;
        CompletionHovered = false;
        CompletionItems.Clear();
    }

    /// <summary>
    /// The list's keys, before the editor's own. True when a key was used by the list.
    /// </summary>
    private bool HandleCompletionKeys()
    {
        if (!CompletionOpen || CompletionItems.Count == 0)
            return false;

        if (Pressed(ImGuiKey.Escape, false))
        {
            CloseCompletion();
            return true;
        }
        if (Pressed(ImGuiKey.Enter, false) || Pressed(ImGuiKey.KeypadEnter, false) || Pressed(ImGuiKey.Tab, false))
        {
            AcceptCompletion(CompletionIndex);
            return true;
        }

        var count = CompletionItems.Count;
        var index = CompletionIndex;
        if (Pressed(ImGuiKey.UpArrow)) index = index == 0 ? count - 1 : index - 1;
        else if (Pressed(ImGuiKey.DownArrow)) index = index == count - 1 ? 0 : index + 1;
        else if (Pressed(ImGuiKey.PageUp)) index = Math.Max(0, index - (CompletionRows - 1));
        else if (Pressed(ImGuiKey.PageDown)) index = Math.Min(count - 1, index + CompletionRows - 1);
        else return false;

        CompletionIndex = index;
        CompletionScroll = true;
        return true;
    }

    /// <summary>
    /// After typing: a name character or a member separator may open the list (or refine it); anything else closes it.
    /// </summary>
    private void CompletionAfterTyping(string typed)
    {
        if (!CompletionEnabled || typed.Length == 0)
            return;
        var last = typed[^1];
        // A quote may start a string the view has names for (Havok event and variable names)
        if (CodeCompletion.IsWordChar(last) || last is ':' or '.' or '"' or '\'')
            CompletionPending = true;
        else
            CloseCompletion();
    }

    /// <summary>
    /// Once a frame, after the keys and mouse: opens the list when asked, and follows edits and caret moves.
    /// </summary>
    private void UpdateCompletion()
    {
        if (!Active || !CompletionEnabled)
        {
            if (CompletionOpen || CompletionPending)
                CloseCompletion();
            return;
        }

        var revision = State.Document.Revision;
        var caret = State.Primary.Caret;
        var changed = revision != CompletionRevision || caret != CompletionCaret;
        CompletionRevision = revision;
        CompletionCaret = caret;

        if (CompletionPending)
        {
            CompletionPending = false;
            RefreshCompletion(allowOpen: true, force: false);
        }
        else if (CompletionOpen && changed)
        {
            RefreshCompletion(allowOpen: false, force: false);
        }
    }

    /// <summary>
    /// Rebuilds the list for the caret. <paramref name="force"/> (Ctrl+Space): opens it even inside a string, with no
    /// letters typed, or when the only match is the word already there.
    /// </summary>
    private void RefreshCompletion(bool allowOpen, bool force)
    {
        if (State.Cursors.Count != 1 || State.HasSelection)
        {
            CloseCompletion();
            return;
        }

        var doc = State.Document;
        var caret = State.Primary.Caret;
        var ctx = CodeCompletion.ContextAt(doc, caret, Highlighter.GetTokens(caret.Line));

        // In a string or comment only the view's own suggestions (names a call takes as a string); none: no list
        var inString = ctx.InStringOrComment;
        if (!force)
        {
            if (inString && Completions == null || ctx.Prefix.Length > 0 && char.IsDigit(ctx.Prefix[0]))
            {
                CloseCompletion();
                return;
            }
            if (!CompletionOpen && !(allowOpen && (inString || ctx.IsMember || ctx.Prefix.Length >= 2)))
                return;
            if (CompletionOpen && ctx.Prefix.Length == 0 && !ctx.IsMember && !inString)
            {
                CloseCompletion();
                return;
            }
        }

        var line = doc.GetLine(ctx.Line);
        var word = line.Substring(ctx.PrefixStart, ctx.WordEnd - ctx.PrefixStart);
        var items = CodeCompletion.Filter(GatherCompletions(ctx, word, viewOnly: inString), ctx.Prefix);
        if (items.Count == 0 && inString && force)
            items = CodeCompletion.Filter(GatherCompletions(ctx, word, viewOnly: false), ctx.Prefix);
        if (items.Count == 0 || !force && items.Count == 1 && items[0].Label == word)
        {
            CloseCompletion();
            return;
        }

        // Keep the chosen item while it still matches
        var selected = CompletionOpen && CompletionIndex < CompletionItems.Count ? CompletionItems[CompletionIndex].Label : null;
        var index = selected == null ? -1 : items.FindIndex(i => i.Label == selected);

        CompletionItems = items;
        CompletionIndex = Math.Max(0, index);
        CompletionContext = ctx;
        CompletionOpen = true;
        CompletionScroll = true;
        CompletionRevision = doc.Revision;
        CompletionCaret = caret;
    }

    private IEnumerable<CodeCompletionItem> GatherCompletions(CodeCompletionContext ctx, string word, bool viewOnly)
    {
        if (Completions != null)
        {
            foreach (var item in Completions(ctx))
                yield return item;
        }
        if (viewOnly)
            yield break;

        WordIndex ??= new CodeWordIndex(State.Document);

        // The word being typed is in the document too: left out unless it appears elsewhere
        if (ctx.IsMember)
        {
            var kind = ctx.Separator == ':' ? CodeCompletionKind.Method : CodeCompletionKind.Function;
            foreach (var (name, count) in WordIndex.MembersOf(ctx.Receiver))
            {
                if (name != word || count > 1)
                    yield return new CodeCompletionItem(name, kind);
            }
            yield break;
        }

        if (Language?.CompletionItems is { } fixedItems)
        {
            foreach (var item in fixedItems)
                yield return item;
        }

        foreach (var (name, count) in WordIndex.Words)
        {
            if (name != word || count > 1)
                yield return new CodeCompletionItem(name, CodeCompletionKind.Word);
        }
    }

    private void AcceptCompletion(int index)
    {
        if (index < 0 || index >= CompletionItems.Count)
            return;

        var item = CompletionItems[index];
        var ctx = CompletionContext;
        CloseCompletion();

        // The context may be from before this frame's keys: only accept where it still applies
        var caret = State.Primary.Caret;
        var doc = State.Document;
        if (caret.Line != ctx.Line || ctx.WordEnd > doc.GetLineLength(ctx.Line))
            return;

        // The whole word under the caret is replaced, so accepting in the middle of a name doesn't leave its tail
        var end = ctx.WordEnd;
        var line = doc.GetLine(ctx.Line);
        while (end < line.Length && CodeCompletion.IsWordChar(line[end]))
            end++;

        Run(() =>
        {
            State.SetSelection(new CodePosition(ctx.Line, ctx.PrefixStart), new CodePosition(ctx.Line, end));
            State.InsertText(item.InsertText ?? item.Label, CodeEditKind.Other);
        });
        CompletionRevision = doc.Revision;
        CompletionCaret = State.Primary.Caret;
    }

    /// <summary>
    /// The list, under the word being typed (above it when there is no room below), in a window of its own on top.
    /// </summary>
    private void DrawCompletion(Metrics m)
    {
        CompletionHovered = false;
        if (!CompletionOpen || CompletionItems.Count == 0)
            return;

        var ctx = CompletionContext;
        var point = PointOf(new CodePosition(ctx.Line, ctx.PrefixStart), m.LineHeight);
        var below = new Vector2(m.Origin.X + m.TextLeft + point.X, m.Origin.Y + point.Y + m.LineHeight);

        var style = ImGui.GetStyle();
        var fontSize = ImGui.GetFontSize();
        var rowHeight = ImGui.GetTextLineHeightWithSpacing();
        var rows = Math.Min(CompletionRows, CompletionItems.Count);

        var labelWidth = 0f;
        foreach (var item in CompletionItems.Take(200))
            labelWidth = MathF.Max(labelWidth, ImGui.CalcTextSize(item.Label).X);
        var width = Math.Clamp(labelWidth + style.ScrollbarSize + style.WindowPadding.X * 2 + fontSize,
            fontSize * 14f, fontSize * 36f);

        var detail = CompletionItems[CompletionIndex].Detail;
        var listHeight = rows * rowHeight + style.WindowPadding.Y * 2;
        var height = listHeight + style.WindowPadding.Y * 2 + (string.IsNullOrEmpty(detail) ? 0f : rowHeight * 3);

        // Above the word when it would run off the bottom of the screen
        var viewport = ImGui.GetWindowViewport();
        var pos = below;
        if (below.Y + height > viewport.WorkPos.Y + viewport.WorkSize.Y)
            pos.Y = MathF.Max(viewport.WorkPos.Y, m.Origin.Y + point.Y - height);
        pos.X = MathF.Min(pos.X, viewport.WorkPos.X + viewport.WorkSize.X - width);

        ImGui.SetNextWindowPos(pos);
        ImGui.SetNextWindowSize(new Vector2(width, 0f));
        const ImGuiWindowFlags flags = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoMove |
            ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoNav |
            ImGuiWindowFlags.NoDocking | ImGuiWindowFlags.AlwaysAutoResize;

        if (ImGui.Begin("##codeEditorCompletion", flags))
        {
            // Kept above the editor's window, which comes to the front when it is clicked
            ImGuiP.BringWindowToDisplayFront(ImGuiP.GetCurrentWindow());

            ImGui.BeginChild("##list", new Vector2(0f, listHeight), ImGuiChildFlags.None);
            var ui = UI.Current;
            for (var i = 0; i < CompletionItems.Count; i++)
            {
                var item = CompletionItems[i];
                ImGui.PushID(i);
                ImGui.PushStyleColor(ImGuiCol.Text, KindColor(ui, item.Kind));
                if (ImGui.Selectable(item.Label, i == CompletionIndex))
                {
                    ImGui.PopStyleColor();
                    ImGui.PopID();
                    CompletionIndex = i;
                    AcceptCompletion(i);
                    break;
                }
                ImGui.PopStyleColor();
                if (i == CompletionIndex && CompletionScroll)
                {
                    ImGui.SetScrollHereY();
                    CompletionScroll = false;
                }
                ImGui.PopID();
            }
            ImGui.EndChild();

            if (CompletionOpen && !string.IsNullOrEmpty(detail))
            {
                ImGui.Separator();
                ImGui.PushTextWrapPos(0f);
                ImGui.TextDisabled(detail);
                ImGui.PopTextWrapPos();
            }

            CompletionHovered = ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows);
        }
        ImGui.End();
    }

    private static uint KindColor(UI ui, CodeCompletionKind kind) => kind switch
    {
        CodeCompletionKind.Method or CodeCompletionKind.Function => ImGui.GetColorU32(ui.ImGui_Code_Function),
        CodeCompletionKind.Constant => ImGui.GetColorU32(ui.ImGui_Code_Constant),
        CodeCompletionKind.Keyword => ImGui.GetColorU32(ui.ImGui_Code_Keyword),
        CodeCompletionKind.Builtin => ImGui.GetColorU32(ui.ImGui_Code_Builtin),
        _ => ImGui.GetColorU32(ImGuiCol.Text),
    };
}
