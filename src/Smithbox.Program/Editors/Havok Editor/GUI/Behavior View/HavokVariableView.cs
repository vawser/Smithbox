using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Reflection;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// The behavior graph's variables, from its string data and graph data:
/// name, info, bounds, initial value, and the bindings that use each one
/// </summary>
public class HavokVariableView
{
    private HavokEditorView View;
    private ProjectEntry Project;
    private HavokBehaviorView Owner;

    public bool IsCurrentTab = false;

    /// <summary>
    /// The selected variable's index, or -1
    /// </summary>
    public int SelectedIndex = -1;

    /// <summary>
    /// Set by <see cref="RequestSelect"/>, so the tab is brought to the front on the next draw
    /// </summary>
    private bool ScrollToSelection = false;

    public HavokVariableView(HavokEditorView view, HavokBehaviorView ownerView, ProjectEntry project)
    {
        View = view;
        Project = project;
        Owner = ownerView;
    }

    public void ResetSelection()
    {
        SelectedIndex = -1;
    }

    public void Setup(object sourceObject)
    {
        // Drop a selection that is no longer in the list (after a structural edit)
        var names = Owner.Symbols?.VariableNames;

        if (names == null || SelectedIndex >= names.Count)
        {
            SelectedIndex = -1;
        }
    }

    /// <summary>
    /// Select a variable and show this tab (used by the binding rows in the property view)
    /// </summary>
    public void RequestSelect(int index)
    {
        SelectedIndex = index;
        Owner.ContentsMode = HavokBehaviorContentsMode.Variables;
        Owner.SelectionSource = HavokBehaviorSelectionSource.Contents;
        ScrollToSelection = true;
    }

    public void SetTabState(bool state)
    {
        IsCurrentTab = state;
    }

    /// <summary>
    /// Draws this view in the Contents window (its category is selected)
    /// </summary>
    public void DisplayContents()
    {
        DisplayTabHeader();
        DisplayTabContents();
    }

    // Set by an arrow key step, so the list scrolls to the new selection if it's out of view
    private bool KeyScroll = false;

    public void DisplayTabContents()
    {
        var names = Owner.Symbols?.VariableNames;

        // Up / Down step the selection through the rows that pass the filter
        var step = HavokListKeys.GetStep();

        if (step != 0 && names != null)
        {
            var visible = new List<int>();

            for (int i = 0; i < names.Count; i++)
            {
                if (EditorFilters.IsMatch(Owner.PropFilter, names[i] as string ?? "", Owner.ExactPropFilter))
                    visible.Add(i);
            }

            var row = HavokListKeys.StepIndex(visible.IndexOf(SelectedIndex), visible.Count, step);

            if (row >= 0)
            {
                SelectedIndex = visible[row];
                KeyScroll = true;
            }
        }

        ImGui.BeginChild("havokBehaviorElementListSection");

        if (names != null)
        {
            for (int i = 0; i < names.Count; i++)
            {
                var name = names[i] as string ?? "";

                var isMatch = EditorFilters.IsMatch(Owner.PropFilter, name, Owner.ExactPropFilter);

                if (!isMatch)
                    continue;

                var selected = SelectedIndex == i;

                var status = Owner.Changes.VariableStatus(i);
                var coloured = VanillaMarkers.PushColour(status);
                var clicked = ImGui.Selectable($"{i}: {name}##variable_{i}", selected);
                VanillaMarkers.PopColour(coloured);
                VanillaMarkers.Tooltip(status);

                if (clicked)
                {
                    SelectedIndex = i;
                }

                if (ImGui.BeginPopupContextItem($"variableMenu_{i}"))
                {
                    SelectedIndex = i;
                    Owner.ActionsView.DisplayVariableItems(i);
                    ImGui.EndPopup();
                }

                if (selected && ScrollToSelection)
                {
                    ImGui.SetScrollHereY();
                    ScrollToSelection = false;
                }

                if (selected)
                    HavokListKeys.ScrollIfRequested(ref KeyScroll);
            }
        }

        ImGui.EndChild();
    }

    public void DisplayTabHeader()
    {
        // Duplicate / Delete act on the selected variable
        var hasSelection = HavokBehaviorSymbols.GetName(Owner.Symbols?.VariableNames, SelectedIndex) != null;

        EditorQuickBar.BeginHeader("TabListHeader");

        if (Owner.ContentsCogMenu())
        {
            if (EditorQuickBar.MenuItem("HAVOK_BehaviorActions_Add_Variable", "addVariableMenu", LOC.Get("HAVOK_BehaviorActions_Add_Variable_TT")))
                Owner.ActionsView.RequestAddVariable();

            if (EditorQuickBar.MenuItem("HAVOK_BehaviorActions_Duplicate_Variable", "duplicateVariableMenu", LOC.Get("HAVOK_BehaviorActions_Duplicate_Variable_TT"), hasSelection))
                Owner.ActionsView.RequestDuplicateVariable(SelectedIndex);

            if (EditorQuickBar.MenuItem("HAVOK_BehaviorActions_Delete_Variable", "deleteVariableMenu", LOC.Get("HAVOK_BehaviorActions_Delete_Variable_TT"), hasSelection))
                Owner.ActionsView.RequestDeleteVariable(SelectedIndex);

            ImGui.EndPopup();
        }

        Owner.DisplayContentsSearch();

        // Quick action bar
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Plus, "addVariable", LOC.Get("HAVOK_BehaviorActions_Add_Variable_TT")))
            Owner.ActionsView.RequestAddVariable();

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Clone, "duplicateVariable", LOC.Get("HAVOK_BehaviorActions_Duplicate_Variable_TT"), hasSelection))
            Owner.ActionsView.RequestDuplicateVariable(SelectedIndex);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Trash, "deleteVariable", LOC.Get("HAVOK_BehaviorActions_Delete_Variable_TT"), hasSelection))
            Owner.ActionsView.RequestDeleteVariable(SelectedIndex);

        EditorQuickBar.EndHeader();
    }

    public bool CanDisplayProperties()
    {
        if (!IsCurrentTab)
            return false;

        if (Owner.Symbols == null)
            return false;

        return HavokBehaviorSymbols.GetName(Owner.Symbols.VariableNames, SelectedIndex) != null;
    }

    public void DisplayProperties()
    {
        var symbols = Owner.Symbols;

        if (symbols == null)
            return;

        var index = SelectedIndex;
        var name = HavokBehaviorSymbols.GetName(symbols.VariableNames, index);

        if (name == null)
            return;

        ImGui.BeginChild("havokBehaviorPropEditSection", Owner.PropertySectionSize);

        var columnCount = 2;
        if (CFG.Current.HavokEditor.HavokEditor_Properties_Display_Type_Column)
        {
            columnCount = 3;
        }

        ImGui.Columns(columnCount);

        DisplayNameRow(symbols, index, name);

        DisplayObjectNode(LOC.Get("HAVOK_VariableView_Info"), symbols.GetVariableInfo(index));
        DisplayObjectNode(LOC.Get("HAVOK_VariableView_Bounds"), symbols.GetVariableBounds(index));
        DisplayObjectNode(LOC.Get("HAVOK_VariableView_Initial_Value"), symbols.GetVariableInitialValue(index),
            LOC.Get("HAVOK_VariableView_Initial_Value_TT"));

        ImGui.Columns(1);

        DisplayBindings(symbols, index);

        ImGui.EndChild();
    }

    /// <summary>
    /// The variable's name, editable (an edit to the string data's name list)
    /// </summary>
    private void DisplayNameRow(HavokBehaviorSymbols symbols, int index, string name)
    {
        ImGui.AlignTextToFramePadding();
        ImGui.Text(LOC.Get("HAVOK_VariableView_Name"));
        GUI.Tooltip(LOC.Get("HAVOK_VariableView_Name_TT", index));

        ImGui.NextColumn();

        ImGui.SetNextItemWidth(-1);
        var newName = name;

        ImGui.InputText("##variableName", ref newName, 255);

        if (ImGui.IsItemDeactivatedAfterEdit() && newName != name)
        {
            var field = HavokBehaviorSymbols.GetField(symbols.StringData.GetType(), "m_variableNames");

            if (field != null)
            {
                var action = new HavokChangeField(View.Selection.SelectedFileWrapper, field, symbols.StringData, newName, index);
                View.ActionManager.ExecuteAction(action);
            }
        }

        ImGui.NextColumn();

        if (CFG.Current.HavokEditor.HavokEditor_Properties_Display_Type_Column)
        {
            ImGui.NextColumn();
        }
    }

    /// <summary>
    /// An object (info, bounds, initial value) as an open tree node, edited like any other object
    /// </summary>
    private void DisplayObjectNode(string label, object obj, string tooltip = "")
    {
        if (obj == null)
            return;

        var open = ImGui.TreeNodeEx($"{label}##variableNode_{label}", ImGuiTreeNodeFlags.DefaultOpen);
        GUI.Tooltip(tooltip);

        ImGui.NextColumn();
        ImGui.NextColumn();

        if (CFG.Current.HavokEditor.HavokEditor_Properties_Display_Type_Column)
        {
            ImGui.TextDisabled(obj.GetType().FullName);
            ImGui.NextColumn();
        }

        if (open)
        {
            View.PropertyView.HavokPropEditGeneric(obj, HavokMetaHelper.GetMeta(Project, obj.GetType()));
            ImGui.TreePop();
        }
    }

    /// <summary>
    /// Every binding that reads this variable, and the object it drives
    /// </summary>
    private void DisplayBindings(HavokBehaviorSymbols symbols, int index)
    {
        ImGui.Separator();

        var bindings = symbols.FindBindingsTo(index, characterProperty: false);

        ImGui.Text(LOC.Get("HAVOK_VariableView_Bindings", bindings.Count));
        GUI.Tooltip(LOC.Get("HAVOK_VariableView_Bindings_TT"));

        if (bindings.Count == 0)
            return;

        if (ImGui.BeginTable("variableBindingsTable", 2, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable))
        {
            ImGui.TableSetupColumn(LOC.Get("HAVOK_VariableView_Bindings_Object"), ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn(LOC.Get("HAVOK_VariableView_Bindings_Member"), ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableHeadersRow();

            var row = 0;

            foreach (var (bindable, binding) in bindings)
            {
                ImGui.TableNextRow();

                // Click a row to show the bound object in the Outline
                ImGui.TableSetColumnIndex(0);
                if (ImGui.Selectable($"{HavokBehaviorSymbols.GetLabel(bindable)}##variableBinding{row}", false, ImGuiSelectableFlags.SpanAllColumns))
                    Owner.OutlineView.Navigate(bindable);

                GUI.Tooltip(LOC.Get("HAVOK_VariableView_Bindings_Row_TT"));

                row++;

                ImGui.TableSetColumnIndex(1);
                ImGui.Text(HavokBehaviorSymbols.GetMemberPath(binding));
            }

            ImGui.EndTable();
        }
    }
}
