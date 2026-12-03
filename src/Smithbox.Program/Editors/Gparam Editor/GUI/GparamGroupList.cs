using Hexa.NET.ImGui;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Numerics;
using static SoulsFormats.GPARAM;

namespace StudioCore.Editors.GparamEditor;

public class GparamGroupList
{
    private GparamEditorView View;
    private ProjectEntry Project;

    private string GroupListFilter = "";
    private bool ExactGroupListFilter = false;

    public GparamGroupList(GparamEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    /// <summary>
    /// The main UI for the event parameter view
    /// </summary>
    public void Display()
    {
        DisplayHeader();

        // Groups
        ImGui.BeginChild("GparamGroupsSection", ImGuiChildFlags.Borders);

        DisplayGroupList();

        ImGui.EndChild();
    }

    public void DisplayHeader()
    {
        GUI.TitleHeader(
            LOC.Get("GPARAM_GroupList_Header"),
            LOC.Get("GPARAM_GroupList_Header_TT"));

        EditorQuickBar.BeginHeader("GparamGroupSearchSection");

        CogMenu();

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("gparamEditor_GroupList",
            ref GroupListFilter, ref ExactGroupListFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("gparamGroupListSearchClear", ref GroupListFilter);

        QuickActionBar();

        EditorQuickBar.EndHeader();
    }

    // Set by the quick bar's Add: the add menu is opened from the list, where its popup lives
    private bool OpenAddPopup = false;

    private void CogMenu()
    {
        if (!EditorQuickBar.CogMenu("gparamGroupListCogMenu"))
            return;

        var data = View.Selection.GetSelectedGparam();

        // Add: pick which groups to add
        if (ImGui.BeginMenu($"{LOC.Get("GPARAM_GroupList_Context_Add_Header")}##gparamGroupCogAdd", CanAddGroups()))
        {
            AddGroupMenu(data);

            ImGui.EndMenu();
        }
        GUI.Tooltip(LOC.Get("GPARAM_GroupList_Context_Add_Header_TT"));

        // Add All Missing
        if (EditorQuickBar.MenuItem("GPARAM_Groups_Add_All_Missing", "gparamGroupCogAddAll",
            LOC.Get("GPARAM_Groups_Add_All_Missing_TT"), CanAddGroups()))
        {
            AddGroupsShortcut();
        }

        // Delete
        if (EditorQuickBar.MenuItem("GPARAM_Groups_Delete", "gparamGroupCogDelete",
            LOC.Get("GPARAM_Groups_Delete_TT"), CanDeleteGroups(), InputManager.GetHint(KeybindID.Delete)))
        {
            DeleteGroupsShortcut();
        }

        ImGui.Separator();

        // Copy, Paste, Paste Special, Export to File, Import from File
        View.ToolView.DataTransferTool.Commands.ContextMenuItems(GparamTransferKind.Group);

        ImGui.Separator();

        // Empty Groups
        EditorQuickBar.Checkbox("GPARAM_GroupList_Empty_Groups_Toggle_Show", "gparamGroupCogEmpty",
            ref CFG.Current.GparamEditor.GparamEditor_Group_List_Display_Empty_Group,
            "PREF_GparamEditor_Group_List_Display_Empty_Group_TT");

        // Descriptions
        EditorQuickBar.Checkbox("PREF_GparamEditor_Group_List_Display_Descriptions", "gparamGroupCogDescriptions",
            ref CFG.Current.GparamEditor.GparamEditor_Group_List_Display_Descriptions,
            "PREF_GparamEditor_Group_List_Display_Descriptions_TT");

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        // Add
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Plus, "gparamGroupAddQuick",
            LOC.Get("GPARAM_GroupList_Context_Add_Header_TT"), CanAddGroups()))
        {
            OpenAddPopup = true;
        }

        // Delete
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Trash, "gparamGroupDeleteQuick",
            LOC.Get("GPARAM_Groups_Delete_TT"), CanDeleteGroups()))
        {
            DeleteGroupsShortcut();
        }

        // Copy, Paste
        View.ToolView.DataTransferTool.Commands.QuickBarButtons(GparamTransferKind.Group, "gparamGroup");
    }

    private void DisplayGroupList()
    {
        if (!View.Selection.IsFileSelected())
            return;

        var fileEntry = View.Selection.SelectedFileEntry;
        var data = View.Selection.GetSelectedGparam();
        var group = View.Selection.GetSelectedGroup();

        if (data == null)
            return;

        // Available groups
        var shownCount = 0;

        for (int i = 0; i < data.Params.Count; i++)
        {
            var curGroup = data.Params[i];

            if (DisplayGroupSelectable(fileEntry, data, curGroup, i))
                shownCount++;
        }

        // With no rows, there would be nowhere to right-click to add groups: e.g. when every group is empty and empty
        // groups are hidden, or the search matches nothing
        if (shownCount == 0)
        {
            DisplayDummySelectable(fileEntry, data);
        }

        // Opened here, not in the header, so the popup ID matches the one DisplayAddPopup begins
        if (OpenAddPopup)
        {
            OpenAddPopup = false;
            ImGui.OpenPopup(AddPopupId);
        }

        DisplayAddPopup(data);

        Shortcuts(data, group);
    }

    private const string AddPopupId = "##gparamGroupAddPopup";

    /// <summary>
    /// The add menu, opened at the mouse by the Add key
    /// </summary>
    private void DisplayAddPopup(GPARAM data)
    {
        if (ImGui.BeginPopup(AddPopupId))
        {
            AddGroupMenu(data);

            ImGui.EndPopup();
        }
    }

    /// <summary>
    /// Returns whether the row was shown (it may be hidden by the search or the empty group toggle)
    /// </summary>
    private bool DisplayGroupSelectable(FileDictionaryEntry fileEntry, GPARAM data, Param group, int index)
    {
        if (group == null)
            return false;

        var selected = index == View.Selection._selectedParamGroupIndex;
        var groupName = GetGroupName(group);
        var groupDesc = GetGroupDescription(group);

        if (!DisplayEmptyGroup(group))
            return false;

        var isMatch = EditorFilters.IsMatch(GroupListFilter, group.Name, ExactGroupListFilter, () => View.VanillaCompare.GroupStatus(fileEntry, group), groupName);

        if (!isMatch)
            return false;

        ImGui.BeginGroup();

        // Groups with fields the viewport's renderer reads say so in their tooltip; the text colour is always the
        // vanilla state (modified / added against the game's file)
        var isRendered = CFG.Current.GparamEditor.GparamEditor_Highlight_Viewport_Fields &&
                         View.ViewportWindow.LightingBank.IsRenderedGroup(group.Key);

        var vanillaStatus = View.VanillaCompare.GroupStatus(fileEntry, group);
        var coloured = VanillaMarkers.PushColour(vanillaStatus);

        // Group row
        if (ImGui.Selectable($@" {groupName}##{group.Key}", selected))
        {
            View.Selection.SetGparamGroup(index, group);
            View.FieldListView.InvalidateAddOptions();
        }

        // Scroll to a group jumped to from a tool
        if (selected && View.Selection.FocusGroup)
        {
            View.Selection.FocusGroup = false;
            ImGui.SetScrollHereY(0.5f);
        }

        // Right-click selects the row too, so its context menu opens on it
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right) && !selected)
        {
            View.Selection.SetGparamGroup(index, group);
            View.FieldListView.InvalidateAddOptions();
        }

        VanillaMarkers.PopColour(coloured);

        var tooltip = CFG.Current.GparamEditor.GparamEditor_Group_List_Display_Descriptions ? groupDesc : "";

        if (isRendered)
        {
            var note = LOC.Get("GPARAM_GroupList_Shown_In_Viewport");
            tooltip = tooltip != "" ? $"{tooltip}\n\n{note}" : note;
        }

        if (coloured && VanillaMarkers.TooltipText(vanillaStatus) is { } vanillaNote)
        {
            tooltip = tooltip != "" ? $"{tooltip}\n\n{vanillaNote}" : vanillaNote;
        }

        if (tooltip != "")
        {
            GUI.Tooltip(tooltip);
        }

        // Arrow Selection
        if (ImGui.IsItemHovered() && View.Selection.SelectGparamGroup)
        {
            View.Selection.SelectGparamGroup = false;
            View.Selection.SetGparamGroup(index, group);
            View.FieldListView.InvalidateAddOptions();
        }

        if (ImGui.IsItemFocused())
        {
            if (InputManager.HasArrowSelection())
            {
                View.Selection.SelectGparamGroup = true;
            }
        }

        ImGui.EndGroup();

        ContextMenu(fileEntry, data, group, index);

        return true;
    }

    private void DisplayDummySelectable(FileDictionaryEntry fileEntry, GPARAM data)
    {
        ImGui.BeginGroup();

        if (ImGui.Selectable($@"{LOC.Get("GPARAM_GroupList_Empty_Selectable")}##addGroupDummy"))
        {

        }
        GUI.Tooltip(LOC.Get("GPARAM_GroupList_Empty_Selectable_TT"));

        ImGui.EndGroup();

        DummyContextMenu(fileEntry, data);
    }

    private void ContextMenu(FileDictionaryEntry fileEntry, GPARAM data, GPARAM.Param group, int index)
    {
        var groupIndex = View.Selection._selectedParamGroupIndex;

        if (index != groupIndex)
            return;

        if (ImGui.BeginPopupContextItem($"##Gparam_Group_Context"))
        {
            // Add
            if (ImGui.BeginMenu($"{LOC.Get("GPARAM_GroupList_Context_Add_Header")}##addHeader"))
            {
                AddGroupMenu(data);

                ImGui.EndMenu();
            }
            GUI.Tooltip(LOC.Get("GPARAM_GroupList_Context_Add_Header_TT"));

            // Delete
            if (ImGui.Selectable($"{LOC.Get("GPARAM_GroupList_Context_Delete_Action")}##deleteAction"))
            {
                DeleteGroups(data, new List<GPARAM.Param>() { group });
            }
            GUI.Tooltip(LOC.Get("GPARAM_GroupList_Context_Delete_Action_TT"));

            ImGui.Separator();

            // Copy, Paste, Paste Special, Export to File, Import from File
            View.ToolView.DataTransferTool.Commands.ContextMenuItems(GparamTransferKind.Group);

            ImGui.Separator();

            // Copy Key
            if (ImGui.MenuItem($"{LOC.Get("GPARAM_GroupList_Context_Copy_Key_Action")}##copyKey"))
            {
                ImGui.SetClipboardText(group.Key);
            }
            GUI.Tooltip(LOC.Get("GPARAM_GroupList_Context_Copy_Key_Action_TT"));

            // Copy Name
            if (ImGui.MenuItem($"{LOC.Get("GPARAM_GroupList_Context_Copy_Name_Action")}##copyName"))
            {
                var groupName = GetGroupName(group);
                ImGui.SetClipboardText(groupName);
            }
            GUI.Tooltip(LOC.Get("GPARAM_GroupList_Context_Copy_Name_Action_TT"));

            ImGui.Separator();

            // Quick Target
            if (ImGui.BeginMenu($"{LOC.Get("GPARAM_GroupList_Context_Target_Header")}##targetHeader"))
            {
                // Target in Local Search
                if (ImGui.Selectable($"{LOC.Get("GPARAM_GroupList_Context_Target_In_Local_Search")}##localSearchTarget"))
                {
                    View.ToolView.LocalSearchTool.TargetGroup(group.Key);
                }
                GUI.Tooltip(LOC.Get("GPARAM_GroupList_Context_Target_In_Local_Search_TT"));

                // Target in Global Search
                if (ImGui.Selectable($"{LOC.Get("GPARAM_GroupList_Context_Target_In_Global_Search")}##globalSearchTarget"))
                {
                    View.ToolView.GlobalSearchTool.TargetGroup(group.Key);
                }
                GUI.Tooltip(LOC.Get("GPARAM_GroupList_Context_Target_In_Global_Search_TT"));

                ImGui.EndMenu();
            }

            ImGui.EndPopup();
        }
    }

    private void DummyContextMenu(FileDictionaryEntry fileEntry, GPARAM data)
    {
        if (ImGui.BeginPopupContextItem($"##Gparam_Group_Context"))
        {
            // Add
            AddGroupMenu(data);

            ImGui.Separator();

            // Paste, Paste Special: copied groups go into the file even when no group is shown
            View.ToolView.DataTransferTool.Commands.PasteMenuItems();

            ImGui.EndPopup();
        }
    }

    public void Shortcuts(GPARAM data, GPARAM.Param entry)
    {
        if (FocusManager.IsFocus(EditorFocusContext.GparamEditor_GroupList))
        {
            // Add: open the add menu, to pick which groups to add (Edit > Groups adds all of them)
            if (InputManager.IsPressed(KeybindID.Add) && CanAddGroups())
            {
                ImGui.OpenPopup(AddPopupId);
            }

            // Delete
            if (InputManager.IsPressed(KeybindID.Delete))
            {
                DeleteGroupsShortcut();
            }

            // Copy, Paste
            View.ToolView.DataTransferTool.Commands.Shortcuts(GparamTransferKind.Group);
        }
    }

    private string GetGroupName(GPARAM.Param entry)
    {
        var name = entry.Key;
        var groupId = entry.Key;
        var groupName = GparamMetaUtils.GetGroupName(Project, groupId);

        if (groupName != null)
        {
            name = groupName;
        }

        return name;
    }

    private string GetGroupDescription(GPARAM.Param entry)
    {
        var name = entry.Key;
        var groupId = entry.Key;
        var groupName = GparamMetaUtils.GetGroupDescription(Project, groupId);

        if (groupName != null)
        {
            name = groupName;
        }

        return name;
    }

    private bool DisplayEmptyGroup(GPARAM.Param entry)
    {
        if (!CFG.Current.GparamEditor.GparamEditor_Group_List_Display_Empty_Group)
        {
            foreach (var fieldEntry in entry.Fields)
            {
                if (fieldEntry.Values.Count > 0)
                {
                    return true;
                }
            }
        }
        else
        {
            return true;
        }

        return false;
    }

    private List<GroupAddEntry> AddOptions = new();

    // The annotation language the add options were built for, so they are rebuilt if it changes
    private string AddOptionsLanguage = null;
    private bool AddOptionsBuilt = false;

    public void AddGroupMenu(GPARAM data)
    {
        PopulateAddOptions();

        var listSize = new Vector2(350, 250) * DPI.UIScale();

        ImGui.BeginChild("##addGroupList", listSize);

        GUI.SimpleHeader(
            LOC.Get("GPARAM_GroupList_Groups_To_Add_Header"),
            LOC.Get("GPARAM_GroupList_Groups_To_Add_Header_TT"));

        // Toggle All: ticks every missing group, or unticks them all if they all are ticked already
        // (flipping each one would leave a mixed set mixed)
        var missingOptions = AddOptions
            .Where(e => !data.Params.Any(p => p != null && p.Key == e.Annotation.ID))
            .ToList();

        if (ImGui.Selectable($"{LOC.Get("GPARAM_GroupList_Groups_To_Add_Toggle_All")}##toggleAll", false, ImGuiSelectableFlags.NoAutoClosePopups))
        {
            var tickAll = missingOptions.Any(e => !e.ToAdd);

            foreach (var option in missingOptions)
            {
                option.ToAdd = tickAll;
            }
        }
        GUI.Tooltip(LOC.Get("GPARAM_GroupList_Groups_To_Add_Toggle_All_TT"));

        for (int i = 0; i < AddOptions.Count; i++)
        {
            var curOption = AddOptions[i];
            var curState = curOption.ToAdd;

            var curAnnotation = curOption.Annotation;

            // Ignore existing groups, we only want to allow adding missing groups
            if (data.Params.Any(e => e != null && e.Key == curAnnotation.ID))
                continue;

            // The ID keeps two annotations with the same display name apart
            ImGui.Checkbox($"{curAnnotation.Name}##{curAnnotation.ID}", ref curState);
            if(ImGui.IsItemDeactivatedAfterEdit())
            {
                curOption.ToAdd = curState;
            }

            if (CFG.Current.GparamEditor.GparamEditor_Group_List_Display_Descriptions)
            {
                var desc = "";

                if (curOption.Annotation.Description != "")
                    desc = curOption.Annotation.Description;

                if (desc != "")
                {
                    GUI.Tooltip(desc);
                }
            }
        }

        ImGui.EndChild();

        // Submit
        if(ImGui.Selectable($"{LOC.Get("GPARAM_GroupList_Field_Submit")}##submitAction"))
        {
            AddNewGroups(data, AddOptions);
        }
    }

    /// <summary>
    /// Build the add options from the annotations, once per annotation language.
    /// Always leaves a list behind: empty if the language has no annotations.
    /// </summary>
    private void PopulateAddOptions()
    {
        var language = CFG.Current.GparamEditor.GparamEditor_Annotation_Language;

        if (AddOptionsBuilt && AddOptionsLanguage == language)
            return;

        AddOptionsBuilt = true;
        AddOptionsLanguage = language;
        AddOptions = new();

        var potentialGroups = Project.Handler.GparamData.Annotations.Entries.FirstOrDefault(e => e.Key.Name == language);

        if (potentialGroups.Value == null)
            return;

        var options = potentialGroups.Value.Params.Where(e => e.IsObsolete == false).ToList();
        foreach (var optEntry in options)
        {
            var addEntry = new GroupAddEntry();
            addEntry.Annotation = optEntry;
            addEntry.ToAdd = false;

            AddOptions.Add(addEntry);
        }
    }

    public void AddNewGroups(GPARAM data, List<GroupAddEntry> groups)
    {
        if (data == null)
            return;

        var entries = new List<GparamAnnotationEntry>();

        foreach(var entry in groups)
        {
            if (!entry.ToAdd)
                continue;

            // A tick left over from another file can name a group this file already has
            if (data.Params.Any(e => e != null && e.Key == entry.Annotation.ID))
                continue;

            entries.Add(entry.Annotation);
        }

        AddGroups(data, entries);

        // Reset the to add state so we don't add the already present entries on secondary usages
        foreach(var entry in AddOptions)
        {
            entry.ToAdd = false;
        }
    }

    public void AddGroups(GPARAM data, List<GparamAnnotationEntry> entries)
    {
        // Nothing to add: don't put an empty action on the undo stack or mark the file as modified
        if (data == null || entries == null || entries.Count == 0)
            return;

        var action = new AddGroupAction(Project, data, entries);
        View.ActionManager.ExecuteAction(action);
    }

    public void DeleteGroups(GPARAM data, List<GPARAM.Param> entries)
    {
        if (data == null || entries == null)
            return;

        // Only groups actually in the file: a null or stale target would be re-inserted by the undo
        var targets = entries.Where(e => e != null && data.Params.Contains(e)).ToList();

        if (targets.Count == 0)
            return;

        var action = new DeleteGroupAction(Project, data, targets);
        View.ActionManager.ExecuteAction(action);
    }

    /// <summary>
    /// A file is selected, so there is somewhere to add missing groups to
    /// </summary>
    public bool CanAddGroups()
    {
        return View.Selection.GetSelectedGparam() != null;
    }

    /// <summary>
    /// A group is selected and still in its file
    /// </summary>
    public bool CanDeleteGroups()
    {
        return View.Selection.GetSelectedGparam() != null && View.Selection.GetSelectedGroup() != null;
    }

    public void AddGroupsShortcut()
    {
        if (!CanAddGroups())
            return;

        var data = View.Selection.GetSelectedGparam();

        PopulateAddOptions();

        for (int i = 0; i < AddOptions.Count; i++)
        {
            var curOption = AddOptions[i];
            var curAnnotation = curOption.Annotation;

            // Ignore existing groups, we only want to allow adding missing groups
            if (data.Params.Any(e => e != null && e.Key == curAnnotation.ID))
                continue;

            curOption.ToAdd = true;
        }

        AddNewGroups(data, AddOptions);
    }

    public void DeleteGroupsShortcut()
    {
        if (!CanDeleteGroups())
            return;

        var data = View.Selection.GetSelectedGparam();
        var group = View.Selection.GetSelectedGroup();

        DeleteGroups(data, new List<GPARAM.Param>() { group });
    }
}

public class GroupAddEntry
{
    public GparamAnnotationEntry Annotation { get; set; }

    public bool ToAdd { get; set; }
}