using Hexa.NET.ImGui;
using StudioCore.Interface.CodeEditor;
using StudioCore.Keybinds;

namespace StudioCore.Editors.Common;

/// <summary>
/// One way to offer a reference everywhere: hover shows what it is and what Ctrl+click does, Ctrl+click runs the
/// default action, right-click lists every action (<see cref="RefActions"/>). Editors call these right after the item
/// that shows the value, or from the menus they already have.
/// </summary>
public static class RefUi
{
    /// <summary>
    /// Hover, Ctrl+click and right-click for the last item drawn, which shows this reference. <paramref name="id"/>
    /// must be unique within the window (it names the popup). With <paramref name="tooltip"/> off, the item keeps its
    /// own tooltip and only the click and menu are added.
    /// </summary>
    public static void Item(ProjectEntry project, RefTarget t, string id, bool tooltip = true, bool ctrlClick = true)
    {
        if (t.IsEmptyValue)
            return;

        Item(project, new[] { t }, id, tooltip, ctrlClick);
    }

    /// <summary>As <see cref="Item(ProjectEntry, RefTarget, string, bool)"/>, for an item that refers to several things</summary>
    /// <remarks>With <paramref name="ctrlClick"/> off, Ctrl+click is left to the item (one that acts on a click of its own): only the
    /// hover and the right-click menu are added.</remarks>
    public static void Item(ProjectEntry project, IReadOnlyList<RefTarget> targets, string id, bool tooltip = true, bool ctrlClick = true)
    {
        var refs = targets?.Where(x => !x.IsEmptyValue).ToList();
        if (refs == null || refs.Count == 0)
            return;

        if (tooltip && ImGui.IsItemHovered(ImGuiHoveredFlags.DelayShort))
        {
            ImGui.BeginTooltip();
            ImGui.PushTextWrapPos(ImGui.GetFontSize() * 30f);
            TooltipBody(project, refs);
            ImGui.PopTextWrapPos();
            ImGui.EndTooltip();
        }

        if (ctrlClick && ImGui.IsItemHovered() && InputManager.HasCtrlDown())
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);

        if (ctrlClick && ImGui.IsItemClicked(ImGuiMouseButton.Left) && InputManager.HasCtrlDown())
            RefActions.RunDefault(project, refs[0]);

        if (ImGui.BeginPopupContextItem($"##ref_{id}"))
        {
            MenuItems(project, refs);
            ImGui.EndPopup();
        }
    }

    /// <summary>The lines a tooltip shows for references: each one's label and name, and what the mouse does</summary>
    public static void TooltipBody(ProjectEntry project, IReadOnlyList<RefTarget> targets)
    {
        foreach (var t in targets)
            ImGui.TextUnformatted(RefNames.LabelWithName(project, t));

        // The first target's details (row fields, whole text), so it can be read without going there
        RefPeek.Draw(RefPeek.For(project, targets[0]));

        if (Hint(project, targets[0]) is { } hint)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetColorU32(ImGuiCol.TextDisabled));
            ImGui.TextUnformatted(hint);
            ImGui.PopStyleColor();
        }
    }

    /// <summary>"Ctrl+click: Go to row · Right-click: more", or null when the reference has no action</summary>
    public static string Hint(ProjectEntry project, RefTarget t)
    {
        var first = RefActions.For(project, t).FirstOrDefault(a => a.Enabled);
        return first == null ? null : LOC.Get("REF_Hint", first.Label);
    }

    /// <summary>
    /// A reference's actions as items of the menu or popup that is open, under its label. Returns whether anything
    /// was drawn.
    /// </summary>
    public static bool MenuItems(ProjectEntry project, RefTarget t)
    {
        var actions = RefActions.For(project, t);
        if (actions.Count == 0)
            return false;

        ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetColorU32(ImGuiCol.TextDisabled));
        ImGui.TextUnformatted(RefNames.LabelWithName(project, t));
        ImGui.PopStyleColor();

        DrawActions(actions);
        return true;
    }

    /// <summary>
    /// Several references' actions in the open menu: listed flat for one, one submenu each for more. Returns whether
    /// anything was drawn.
    /// </summary>
    public static bool MenuItems(ProjectEntry project, IEnumerable<RefTarget> targets)
    {
        var refs = targets?.Where(x => !x.IsEmptyValue).Distinct().ToList();
        if (refs == null || refs.Count == 0)
            return false;

        if (refs.Count == 1)
            return MenuItems(project, refs[0]);

        var drawn = false;
        var index = 0;
        foreach (var t in refs)
        {
            var actions = RefActions.For(project, t);
            if (actions.Count == 0)
                continue;

            if (ImGui.BeginMenu($"{RefNames.LabelWithName(project, t)}##refmenu{index++}"))
            {
                DrawActions(actions);
                ImGui.EndMenu();
            }
            drawn = true;
        }

        return drawn;
    }

    /// <summary>
    /// A submenu "Go to" holding the references' actions, for menus that have other items. Returns whether it was
    /// drawn (there was something to go to).
    /// </summary>
    public static bool GoToMenu(ProjectEntry project, IEnumerable<RefTarget> targets, string id)
    {
        var refs = targets?.Where(x => !x.IsEmptyValue).Distinct().ToList();
        if (refs == null || refs.Count == 0 || refs.All(t => RefActions.For(project, t).Count == 0))
            return false;

        if (ImGui.BeginMenu($"{LOC.Get("REF_Menu_Go_To")}##{id}"))
        {
            MenuItems(project, refs);
            ImGui.EndMenu();
        }

        return true;
    }

    /// <summary>
    /// Only "Find Usages", for menus that already have their own go-to items: one item for one reference, one
    /// "Find Usages of X" item each for several. References no usage source handles are left out. Returns whether any
    /// item was drawn.
    /// </summary>
    public static bool FindUsagesItems(ProjectEntry project, IEnumerable<RefTarget> targets, bool separatorBefore = false)
    {
        var refs = targets?.Where(t => !t.IsEmptyValue && RefUsages.CanFind(project, t)).Distinct().ToList();
        if (refs == null || refs.Count == 0)
            return false;

        if (separatorBefore)
            ImGui.Separator();

        var index = 0;
        foreach (var t in refs)
        {
            var label = refs.Count == 1
                ? LOC.Get("REF_Action_Find_Usages")
                : LOC.Get("REF_Action_Find_Usages_Of", RefNames.LabelWithName(project, t));

            if (ImGui.MenuItem($"{label}##refFindUsages{index++}"))
                RefUsages.Find(project, t);

            if (ImGui.IsItemHovered())
            {
                ImGui.BeginTooltip();
                ImGui.PushTextWrapPos(450f);
                ImGui.TextUnformatted(LOC.Get("REF_Action_Find_Usages_TT", t.Label));
                ImGui.PopTextWrapPos();
                ImGui.EndTooltip();
            }
        }

        return true;
    }

    /// <summary>As <see cref="FindUsagesItems(ProjectEntry, IEnumerable{RefTarget}, bool)"/>, for one reference</summary>
    public static bool FindUsagesItem(ProjectEntry project, RefTarget target, bool separatorBefore = false)
        => FindUsagesItems(project, new[] { target }, separatorBefore);

    private static void DrawActions(List<RefAction> actions)
    {
        var index = 0;
        foreach (var action in actions)
        {
            if (ImGui.MenuItem($"{action.Label}##refaction{index++}", "", false, action.Enabled))
                action.Run();

            if (!string.IsNullOrEmpty(action.Tooltip) && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            {
                ImGui.BeginTooltip();
                ImGui.PushTextWrapPos(450f);
                ImGui.TextUnformatted(action.Tooltip);
                ImGui.PopTextWrapPos();
                ImGui.EndTooltip();
            }
        }
    }

    /// <summary>
    /// Links for a code view: a word the callback maps to references is Ctrl+clickable (the default action) and its
    /// right-click menu lists the actions, before the view's own items. The view's own links (e.g. an event call) are
    /// kept and take precedence. Call once, after the view has set its own IsLink / LinkClicked / ContextMenuItems.
    /// </summary>
    public static void CodeLinks(CodeEditorWidget box, Func<ProjectEntry> project, Func<CodeWordHit, IReadOnlyList<RefTarget>> targets)
    {
        var ownIsLink = box.IsLink;
        var ownClick = box.LinkClicked;
        var ownMenu = box.ContextMenuItems;

        IReadOnlyList<RefTarget> Safe(CodeWordHit w)
        {
            try
            {
                return targets(w)?.Where(t => !t.IsEmptyValue).ToList() ?? (IReadOnlyList<RefTarget>)Array.Empty<RefTarget>();
            }
            catch (Exception e)
            {
                Smithbox.LogError(typeof(RefUi), LOC.Get("REF_Code_Lookup_Failed", w.Text), e);
                return Array.Empty<RefTarget>();
            }
        }

        box.IsLink = w => ownIsLink?.Invoke(w) == true || Safe(w).Count > 0;

        box.LinkClicked = w =>
        {
            if (ownIsLink?.Invoke(w) == true)
            {
                ownClick?.Invoke(w);
                return;
            }

            var refs = Safe(w);
            if (refs.Count > 0)
                RefActions.RunDefault(project(), refs[0]);
        };

        box.ContextMenuItems = w =>
        {
            var drawn = w is { } word && MenuItems(project(), Safe(word));
            if (ownMenu != null)
            {
                if (drawn)
                    ImGui.Separator();
                ownMenu(w);
            }
            else if (!drawn)
            {
                ImGui.TextDisabled(LOC.Get("REF_Menu_No_Reference"));
            }
        };
    }

    /// <summary>Notes for a code view's hover doc: each reference's label and name, and the mouse hint</summary>
    public static List<string> HoverNotes(ProjectEntry project, IReadOnlyList<RefTarget> targets)
    {
        var notes = new List<string>();
        if (targets == null || targets.Count == 0)
            return notes;

        foreach (var t in targets)
            notes.Add(RefNames.LabelWithName(project, t));
        notes.AddRange(RefPeek.Lines(RefPeek.For(project, targets[0])));
        if (Hint(project, targets[0]) is { } hint)
            notes.Add(hint);
        return notes;
    }
}
