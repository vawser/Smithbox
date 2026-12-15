#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System;
using System.Collections.Generic;

namespace StudioCore.Editors.AnimationEditor;

/// <summary>
/// The Clips window: the open character's clips, each with its alias. A clip with work not saved is marked *, one
/// saved but not exported to its anibnd +, and a clip added under a new ID (not exported yet) (new). A clip's context
/// menu duplicates, renames or deletes it, each an undoable step applied to the anibnd on Export.
/// </summary>
public class AnimationClipListView
{
    private readonly AnimationEditorView View;
    private string Filter = "";
    private bool ExactFilter;

    // Aliases by clip, looked up once for the open character (the filter matches them too)
    private readonly Dictionary<AnimationClipSource, string> Aliases = new();
    private AnimationCharacter? AliasesFor;

    // The Duplicate / Rename prompt: the clip it is for, and the name typed
    private enum NamePromptKind { Duplicate, Rename }
    private NamePromptKind PromptKind;
    private AnimationClipSource? PromptClip;
    private string PromptName = "";
    private string? PromptError;
    private bool PromptOpening;
    private const string NamePromptId = "###animationClipNamePrompt";

    public AnimationClipListView(AnimationEditorView view)
    {
        View = view;
    }

    public void ClearFilter() => Filter = "";

    /// <summary>Filters the list to a text (a clip shown from another editor), so it is in view</summary>
    public void SetFilter(string text) => Filter = text;

    public void Display()
    {
        var bank = View.Bank;

        if (bank.Character is not { } character)
        {
            GUI.WrappedText(LOC.Get("ANIM_Clips_No_Character"));
            return;
        }

        if (AliasesFor != character)
        {
            Aliases.Clear();
            AliasesFor = character;
            CollapsedGroups.Clear();
            LastSelected = null;
        }

        GUI.TitleHeader(LOC.Get("ANIM_Window_Clips"), LOC.Get("ANIM_Clips_Header_TT"));

        // A clip deleted from the header is taken out once the list is drawn, as one from a context menu
        var deleting = DisplayHeader(character);

        if (!character.SetName.Equals(character.Name, StringComparison.OrdinalIgnoreCase))
            GUI.WrappedText(LOC.Get("ANIM_Clips_Shared_Set", character.SetName));

        ImGui.TextDisabled(View.BatchClips.Count > 1
            ? LOC.Get("ANIM_Clips_Count_Batch", character.Clips.Count, View.BatchClips.Count)
            : LOC.Get("ANIM_Clips_Count", character.Clips.Count));

        Shortcuts();

        if (!ImGui.BeginChild("animationClipList", default, ImGuiChildFlags.Borders))
        {
            ImGui.EndChild();

            if (deleting != null)
                Delete(deleting);
            return;
        }

        // Characters have thousands of clips (the ER player over 1,300 in one anibnd), so only the rows in view are drawn
        var usedOnly = CFG.Current.Interface.Interface_AnimationEditor_Clips_Used_Only;
        var shown = Filter.Length == 0 && !usedOnly
            ? character.Clips
            : character.Clips.FindAll(c =>
                (!usedOnly || character.IsUsed(c.AnimationId) || c.IsNew || bank.IsEdited(c)) &&
                (Filter.Length == 0 || EditorFilters.IsMatch(Filter, c.Name, ExactFilter, AliasOf(character, c))));

        if (usedOnly)
            ImGui.TextDisabled(LOC.Get("ANIM_Clips_Used_Shown", shown.Count));

        // With categories, the rows are a header per aXXX group and the clips of the groups open; the clips in view are
        // what a Shift+click range covers
        var grouped = CFG.Current.Interface.Interface_AnimationEditor_Clips_Group_By_Category;
        var visible = grouped ? new List<AnimationClipSource>(shown.Count) : shown;
        var rows = grouped ? BuildGroupRows(shown, visible) : null;

        var clipper = new ImGuiListClipper();
        clipper.Begin(rows?.Count ?? shown.Count);

        // A clip deleted from its context menu is taken from the list after the loop, which a delete would change
        while (clipper.Step())
        {
            for (var row = clipper.DisplayStart; row < clipper.DisplayEnd; row++)
            {
                var i = row;

                if (rows != null)
                {
                    var entry = rows[row];

                    if (entry.Clip == null)
                    {
                        GroupHeader(entry.Group, entry.Count);
                        continue;
                    }

                    i = entry.Index;
                    ImGui.Indent();
                }

                var clip = visible[i];

                // * not saved, + saved but not exported to the anibnd
                var label = clip.IsNew ? $"{clip.Name} {LOC.Get("ANIM_Clips_New_Marker")}" : clip.Name;
                if (bank.IsUnsaved(clip))
                    label += " *";
                else if (bank.IsUnexported(clip))
                    label += " +";

                if (ImGui.Selectable($"{label}##animationClip_{clip.BinderId}", View.SelectedClip == clip || View.BatchClips.Contains(clip)))
                    Click(visible, i, clip);

                if (ImGui.IsItemHovered())
                    GUI.Tooltip($"{clip.BinderPath}\n{AnimationClipView.StateText(bank, clip)}");

                if (ContextMenu(clip))
                    deleting = clip;

                GUI.DisplaySectionAlias(AliasOf(character, clip),
                    CFG.Current.Interface.Interface_AnimationEditor_Clips_Display_Aliases,
                    CFG.Current.Interface.Interface_AnimationEditor_Clips_Truncate_Aliases,
                    CFG.Current.Interface.Interface_Alias_Wordwrap_General);

                if (rows != null)
                    ImGui.Unindent();
            }
        }

        clipper.End();
        ImGui.EndChild();

        if (deleting != null)
            Delete(deleting);
    }

    // ---- header

    /// <summary>
    /// The cog menu, the search and the quick action bar: Duplicate, Rename, Delete and Open in Time Act Editor on the
    /// selected clip, then the Used Only filter (the clips the time acts or behaviors use, plus every clip with work, so
    /// it never hides an edit). Returns a clip to delete once the list is drawn.
    /// </summary>
    private AnimationClipSource? DisplayHeader(AnimationCharacter character)
    {
        const string filterId = "animationClipList_Filter";
        AnimationClipSource? deleting = null;
        var selected = View.SelectedClip;
        var hasEntry = selected != null && HasTimeActEntry(View, selected);
        var usedOnlyTip = LOC.Get(character.TimeActs == null && character.BehaviorClips == null
            ? "ANIM_Clips_Used_Only_Unknown" : "ANIM_Clips_Used_Only_TT");

        AnimationQuickBar.BeginHeader(filterId);

        if (AnimationQuickBar.CogMenu("animationClipListCogMenu"))
        {
            if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Duplicate")}##animationClipCogDuplicate", InputManager.GetHint(KeybindID.Duplicate), false, selected != null))
                OpenPrompt(NamePromptKind.Duplicate, selected!);
            GUI.Tooltip(LOC.Get("ANIM_Clips_Duplicate_TT"));

            if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Rename")}##animationClipCogRename", "", false, selected != null))
                OpenPrompt(NamePromptKind.Rename, selected!);
            GUI.Tooltip(LOC.Get("ANIM_Clips_Rename_TT"));

            if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Delete")}##animationClipCogDelete", InputManager.GetHint(KeybindID.Delete), false, selected != null))
                deleting = selected;
            GUI.Tooltip(LOC.Get("ANIM_Clips_Delete_TT"));

            if (selected != null)
            {
                OpenInTimeActEditor(View, selected, menu: true);
            }
            else
            {
                ImGui.MenuItem($"{LOC.Get("ANIM_Open_Time_Act")}##animationClipCogOpenTimeAct", "", false, false);
            }

            ImGui.Separator();

            if (ImGui.BeginMenu($"{LOC.Get("ANIM_Clips_List_Menu")}##animationClipListMenu"))
            {
                ImGui.Checkbox($"{LOC.Get("ANIM_Clips_Used_Only")}##animationClipsUsedOnlyMenu", ref CFG.Current.Interface.Interface_AnimationEditor_Clips_Used_Only);
                GUI.Tooltip(usedOnlyTip);

                ImGui.Checkbox($"{LOC.Get("ANIM_Clips_Group_By_Category")}##animationClipsGroupMenu", ref CFG.Current.Interface.Interface_AnimationEditor_Clips_Group_By_Category);
                GUI.Tooltip(LOC.Get("ANIM_Clips_Group_By_Category_TT"));

                var grouped = CFG.Current.Interface.Interface_AnimationEditor_Clips_Group_By_Category;

                if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Expand_All")}##animationClipsExpandAll", "", false, grouped))
                    SetAllGroups(character, open: true);

                if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Collapse_All")}##animationClipsCollapseAll", "", false, grouped))
                    SetAllGroups(character, open: false);

                ImGui.Separator();

                EditorQuickBar.AliasToggles("animationClipList",
                    ref CFG.Current.Interface.Interface_AnimationEditor_Clips_Display_Aliases,
                    ref CFG.Current.Interface.Interface_AnimationEditor_Clips_Truncate_Aliases);

                ImGui.EndMenu();
            }

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar(filterId, ref Filter, ref ExactFilter);

        ImGui.SameLine();
        AnimationQuickBar.ClearSearch("animationClipListSearchClear", ref Filter);

        // Actions on the selected clip
        ImGui.SameLine();
        if (AnimationQuickBar.Button(Icons.Clone, "animationClipQuickDuplicate", LOC.Get("ANIM_Clips_Duplicate_TT"), selected != null))
            OpenPrompt(NamePromptKind.Duplicate, selected!);

        ImGui.SameLine();
        if (AnimationQuickBar.Button(Icons.Pencil, "animationClipQuickRename", LOC.Get("ANIM_Clips_Rename_TT"), selected != null))
            OpenPrompt(NamePromptKind.Rename, selected!);

        ImGui.SameLine();
        if (AnimationQuickBar.Button(Icons.Trash, "animationClipQuickDelete", LOC.Get("ANIM_Clips_Delete_TT"), selected != null))
            deleting = selected;

        ImGui.SameLine();
        if (AnimationQuickBar.Button(Icons.ExternalLink, "animationClipQuickOpenTimeAct",
                LOC.Get(hasEntry ? "ANIM_Open_Time_Act_TT" : "ANIM_Open_Time_Act_No_Entry"), hasEntry))
            SendOpenTimeAct(View, selected!);

        // The list's filter
        ImGui.SameLine();
        AnimationQuickBar.Toggle(Icons.Filter, "animationClipQuickUsedOnly",
            ref CFG.Current.Interface.Interface_AnimationEditor_Clips_Used_Only, usedOnlyTip);

        ImGui.SameLine();
        AnimationQuickBar.Toggle(Icons.Folder, "animationClipQuickGroup",
            ref CFG.Current.Interface.Interface_AnimationEditor_Clips_Group_By_Category, LOC.Get("ANIM_Clips_Group_By_Category_TT"));

        AnimationQuickBar.EndHeader();

        return deleting;
    }

    // The clip last clicked, where a Shift+click range starts
    private AnimationClipSource? Anchor;

    /// <summary>
    /// A click selects the clip (it plays). Ctrl+click also adds it to the batch the Batch tool acts on, or takes it
    /// out; Shift+click adds every clip from the last one clicked, in the list as filtered. A plain click ends the batch.
    /// </summary>
    private void Click(List<AnimationClipSource> shown, int index, AnimationClipSource clip)
    {
        var io = ImGui.GetIO();
        var batch = View.BatchClips;

        if (io.KeyShift && Anchor != null && shown.IndexOf(Anchor) is >= 0 and var from)
        {
            for (var i = Math.Min(from, index); i <= Math.Max(from, index); i++)
            {
                if (!batch.Contains(shown[i]))
                    batch.Add(shown[i]);
            }

            View.SelectClip(clip);
            return;
        }

        if (io.KeyCtrl)
        {
            // The clip selected before is the batch's first
            if (batch.Count == 0 && View.SelectedClip is { } current && current != clip)
                batch.Add(current);

            if (!batch.Remove(clip))
            {
                batch.Add(clip);
                View.SelectClip(clip);
            }

            Anchor = clip;
            return;
        }

        batch.Clear();
        Anchor = clip;
        View.SelectClip(clip);
    }

    // ---- categories

    // A row of the grouped list: a category's header (Clip null) or a clip, by its index in the clips in view
    private readonly record struct GroupRow(string Group, int Count, AnimationClipSource? Clip, int Index);

    // The categories closed, by name (aXXX); all start open
    private readonly HashSet<string> CollapsedGroups = new(StringComparer.OrdinalIgnoreCase);

    // The clip selected when the list was last drawn: a clip selected since (from another window) opens its category
    private AnimationClipSource? LastSelected;

    /// <summary>The category a clip is in: its name up to the first _ (a000 of a000_003000), else from its ID</summary>
    private static string GroupOf(AnimationClipSource clip)
    {
        var split = clip.Name.IndexOf('_');
        return split > 0 ? clip.Name[..split] : $"a{clip.AnimationId / 1_000_000:D3}";
    }

    /// <summary>
    /// The rows of the grouped list: each category in order, its header then its clips if open. Fills
    /// <paramref name="visible" /> with the clips of the open categories, in the order drawn.
    /// </summary>
    private List<GroupRow> BuildGroupRows(List<AnimationClipSource> shown, List<AnimationClipSource> visible)
    {
        var groups = new SortedDictionary<string, List<AnimationClipSource>>(StringComparer.OrdinalIgnoreCase);
        foreach (var clip in shown)
        {
            var group = GroupOf(clip);
            if (!groups.TryGetValue(group, out var clips))
                groups[group] = clips = new List<AnimationClipSource>();
            clips.Add(clip);
        }

        if (View.SelectedClip != LastSelected)
        {
            LastSelected = View.SelectedClip;
            if (LastSelected != null)
                CollapsedGroups.Remove(GroupOf(LastSelected));
        }

        var rows = new List<GroupRow>(shown.Count + groups.Count);
        foreach (var (group, clips) in groups)
        {
            rows.Add(new GroupRow(group, clips.Count, null, -1));

            if (CollapsedGroups.Contains(group))
                continue;

            foreach (var clip in clips)
            {
                rows.Add(new GroupRow(group, 0, clip, visible.Count));
                visible.Add(clip);
            }
        }

        return rows;
    }

    /// <summary>A category's header, with its clip count; a click opens or closes it</summary>
    private void GroupHeader(string group, int count)
    {
        var open = !CollapsedGroups.Contains(group);
        ImGui.SetNextItemOpen(open);

        var nowOpen = ImGui.TreeNodeEx($"{group} ({count})##animationClipGroup_{group}",
            ImGuiTreeNodeFlags.SpanAvailWidth | ImGuiTreeNodeFlags.NoTreePushOnOpen);

        if (nowOpen != open)
        {
            if (nowOpen)
                CollapsedGroups.Remove(group);
            else
                CollapsedGroups.Add(group);
        }
    }

    /// <summary>Opens or closes every category of the open character's clips</summary>
    private void SetAllGroups(AnimationCharacter character, bool open)
    {
        CollapsedGroups.Clear();
        if (open)
            return;

        foreach (var clip in character.Clips)
            CollapsedGroups.Add(GroupOf(clip));
    }

    private string AliasOf(AnimationCharacter character, AnimationClipSource clip)
    {
        if (!Aliases.TryGetValue(clip, out var alias))
            Aliases[clip] = alias = AliasHelper.GetAnimationAlias(View.Project, character.Name, clip.Name);
        return alias;
    }

    // ---- clip actions

    /// <summary>Ctrl+D duplicates and Delete deletes the selected clip, with the Clips window focused</summary>
    private void Shortcuts()
    {
        if (!FocusManager.IsFocus(EditorFocusContext.AnimationEditor_Clips) || ImGui.GetIO().WantTextInput ||
            View.SelectedClip is not { } selected)
            return;

        if (InputManager.IsPressed(KeybindID.Duplicate))
            OpenPrompt(NamePromptKind.Duplicate, selected);
        else if (InputManager.IsPressed(KeybindID.Delete))
            Delete(selected);
    }

    /// <summary>A clip's context menu; true when Delete was chosen</summary>
    private bool ContextMenu(AnimationClipSource clip)
    {
        if (!ImGui.BeginPopupContextItem($"##animationClipContext_{clip.BinderId}"))
            return false;

        var delete = false;

        if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Duplicate")}##animationClipDuplicate", InputManager.GetHint(KeybindID.Duplicate)))
            OpenPrompt(NamePromptKind.Duplicate, clip);
        GUI.Tooltip(LOC.Get("ANIM_Clips_Duplicate_TT"));

        if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Rename")}##animationClipRename"))
            OpenPrompt(NamePromptKind.Rename, clip);
        GUI.Tooltip(LOC.Get("ANIM_Clips_Rename_TT"));

        if (ImGui.MenuItem($"{LOC.Get("ANIM_Clips_Delete")}##animationClipDelete", InputManager.GetHint(KeybindID.Delete)))
            delete = true;
        GUI.Tooltip(LOC.Get("ANIM_Clips_Delete_TT"));

        ImGui.Separator();
        OpenInTimeActEditor(View, clip, menu: true);

        ImGui.EndPopup();
        return delete;
    }

    /// <summary>
    /// Open in Time Act Editor (W14): selects the clip's time act entry there (<c>tae/select</c>). Disabled, saying
    /// why, when the clip's ID has no entry (a new ID before Make Time Act Entry) or the time acts aren't read yet.
    /// As a menu item in the Clips list's context menu, as a button in the Clip tool.
    /// </summary>
    public static void OpenInTimeActEditor(AnimationEditorView view, AnimationClipSource clip, bool menu)
    {
        if (view.Bank.Character == null)
            return;

        var hasEntry = HasTimeActEntry(view, clip);
        var label = $"{LOC.Get("ANIM_Open_Time_Act")}##animationOpenTimeAct";
        var clicked = menu ? ImGui.MenuItem(label, "", false, hasEntry) : Button(label, hasEntry);

        if (clicked)
            SendOpenTimeAct(view, clip);

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(LOC.Get(hasEntry ? "ANIM_Open_Time_Act_TT" : "ANIM_Open_Time_Act_No_Entry"));

        static bool Button(string label, bool enabled)
        {
            ImGui.BeginDisabled(!enabled);
            var pressed = ImGui.Button(label, new System.Numerics.Vector2(-1, 0));
            ImGui.EndDisabled();
            return pressed;
        }
    }

    /// <summary>Whether the clip's ID has a time act entry (read already)</summary>
    private static bool HasTimeActEntry(AnimationEditorView view, AnimationClipSource clip) =>
        view.Bank.Character?.TimeActs?.For(clip.AnimationId) != null;

    /// <summary>Selects the clip's time act entry in the Time Act Editor</summary>
    private static void SendOpenTimeAct(AnimationEditorView view, AnimationClipSource clip)
    {
        if (view.Bank.Character is { } character)
            EditorCommandQueue.AddCommand($"tae/select/{character.SetName}/{clip.AnimationId}");
    }

    private void OpenPrompt(NamePromptKind kind, AnimationClipSource clip)
    {
        PromptKind = kind;
        PromptClip = clip;
        PromptError = null;
        PromptName = kind == NamePromptKind.Duplicate ? View.Bank.NextFreeName(clip) ?? clip.Name : clip.Name;
        PromptOpening = true;
    }

    private void Delete(AnimationClipSource clip)
    {
        View.Execute(new AnimationDeleteClipAction(View.Bank, clip, LOC.Get("ANIM_Action_Delete", clip.Name)));

        if (View.SelectedClip == clip)
            View.SelectClip(null);
    }

    /// <summary>
    /// The Duplicate / Rename prompt (outside the list's child window). The name applies when the field is left after
    /// an edit (Enter, Tab or a click, not on Cancel) or with Apply.
    /// </summary>
    public void DisplayNamePrompt()
    {
        if (PromptOpening)
        {
            ImGui.OpenPopup(NamePromptId);
            PromptOpening = false;
        }

        var titleKey = PromptKind == NamePromptKind.Duplicate ? "ANIM_Clips_Duplicate_Title" : "ANIM_Clips_Rename_Title";
        if (!ImGui.BeginPopupModal($"{LOC.Get(titleKey)}{NamePromptId}", ImGuiWindowFlags.AlwaysAutoResize))
            return;

        if (PromptClip is not { } clip || View.Bank.Character?.Clips.Contains(clip) != true)
        {
            ClosePrompt();
            ImGui.EndPopup();
            return;
        }

        GUI.WrappedText(LOC.Get(PromptKind == NamePromptKind.Duplicate ? "ANIM_Clips_Duplicate_Text" : "ANIM_Clips_Rename_Text", clip.Name));

        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();

        ImGui.SetNextItemWidth(220 * DPI.UIScale());
        ImGui.InputText("##animationClipPromptName", ref PromptName, 32);
        var committed = GUI.InputCommitted();

        if (PromptError != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, PromptError);

        var apply = ImGui.Button($"{LOC.Get("ANIM_Clips_Prompt_Apply")}##animationClipPromptApply");

        ImGui.SameLine();
        var cancel = ImGui.Button($"{LOC.Get("ANIM_Discard_Cancel")}##animationClipPromptCancel");

        // The click that left the field was on Cancel
        if (ImGui.IsItemActive())
            committed = false;

        if (cancel)
            ClosePrompt();
        else if (apply || committed)
            ApplyPrompt(clip);

        ImGui.EndPopup();
    }

    private void ApplyPrompt(AnimationClipSource clip)
    {
        var bank = View.Bank;

        if (bank.Get(clip)?.Clone() is not { } content)
        {
            PromptError = LOC.Get("ANIM_Clip_Unreadable", clip.Name);
            return;
        }

        var created = bank.CreateClip(clip, PromptName, out PromptError);
        if (created == null)
            return;

        if (PromptKind == NamePromptKind.Duplicate)
        {
            View.Execute(new AnimationAddClipAction(bank, created, content,
                LOC.Get("ANIM_Action_Duplicate", created.Name, clip.Name)));
        }
        else
        {
            // A new clip under the new name with this one's content, and this one deleted, as one step
            var rename = new CompoundAction(new List<EditorAction>
            {
                new AnimationAddClipAction(bank, created, content, ""),
                new AnimationDeleteClipAction(bank, clip, "")
            })
            {
                DisplayName = LOC.Get("ANIM_Action_Rename", clip.Name, created.Name)
            };
            View.Execute(rename);
        }

        View.SelectClip(created);
        ClosePrompt();
    }

    private void ClosePrompt()
    {
        PromptClip = null;
        PromptError = null;
        ImGui.CloseCurrentPopup();
    }
}
