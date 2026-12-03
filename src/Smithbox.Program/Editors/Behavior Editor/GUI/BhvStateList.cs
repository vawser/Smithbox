using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.BehaviorEditor;

/// <summary>
/// The selected file's states: index, ID, kind, the animation it plays, and transitions out and in
/// </summary>
public class BhvStateList
{
    private readonly BhvEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;

    public BhvStateList(BhvEditorView view)
    {
        View = view;
    }

    public void Draw()
    {
        GUI.TitleHeader(LOC.Get("BHV_StateList_Header"), LOC.Get("BHV_StateList_Header_TT"));

        var file = View.Selection.SelectedFile;
        if (file == null)
        {
            ImGui.TextDisabled(LOC.Get("BHV_Label_Select_File"));
            return;
        }

        DrawHeader(file);

        var b = file.BHV;

        // Filter by index, ID, kind or TAE animation ID
        var rows = new List<int>();
        for (int i = 0; i < b.States.Count; i++)
        {
            var s = b.States[i];
            var animId = BhvDisplay.AnimationId(b, BhvDisplay.StateAnimationIndex(s));
            if (Filter.Length == 0
                || EditorFilters.IsMatch(Filter, i.ToString(), ExactFilter)
                || EditorFilters.IsMatch(Filter, s.ID.ToString(), ExactFilter)
                || EditorFilters.IsMatch(Filter, $"kind {s.Kind}", ExactFilter)
                || (animId >= 0 && EditorFilters.IsMatch(Filter, animId.ToString(), ExactFilter)))
            {
                rows.Add(i);
            }
        }

        var flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Resizable;

        if (!ImGui.BeginTable("bhvStateTable", 6, flags, Vector2.Zero))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_Index"));
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_ID"));
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_Kind"));
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_Animation"), ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_Out"));
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_In"));
        ImGui.TableHeadersRow();

        // The scroll target row, found before the clipper skips it
        var scrollRow = View.Selection.ScrollToState ? rows.IndexOf(View.Selection.StateIndex) : -1;
        if (scrollRow >= 0)
        {
            ImGui.SetScrollY(scrollRow * ImGui.GetTextLineHeightWithSpacing());
            View.Selection.ScrollToState = false;
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(rows.Count);

        while (clipper.Step())
        {
            for (int r = clipper.DisplayStart; r < clipper.DisplayEnd; r++)
            {
                var i = rows[r];
                var s = b.States[i];
                var incoming = View.Format.IncomingTransitions(file, i).Count;

                ImGui.TableNextRow();

                ImGui.TableNextColumn();
                if (ImGui.Selectable($"{i}##bhvState_{i}", View.Selection.StateIndex == i, ImGuiSelectableFlags.SpanAllColumns))
                    View.Selection.SelectState(i);

                if (ImGui.BeginPopupContextItem($"bhvStateContext_{i}"))
                {
                    View.Selection.SelectState(i);
                    View.Structure.StateItems(file, i);
                    ImGui.EndPopup();
                }

                ImGui.TableNextColumn();
                ImGui.Text(s.ID.ToString());

                ImGui.TableNextColumn();
                ImGui.Text(s.Kind.ToString());

                ImGui.TableNextColumn();
                var animIndex = BhvDisplay.StateAnimationIndex(s);
                if (animIndex >= 0)
                    ImGui.Text(BhvDisplay.AnimationLabel(b, animIndex));
                else
                    ImGui.TextDisabled(LOC.Get("BHV_Label_None"));

                ImGui.TableNextColumn();
                ImGui.Text(s.Transitions.Count.ToString());

                ImGui.TableNextColumn();
                if (incoming > 0)
                {
                    ImGui.Text(incoming.ToString());
                }
                else
                {
                    // Not an error: game code enters these (firing, animation end)
                    ImGui.TextDisabled("0");
                    GUI.Tooltip(LOC.Get("BHV_StateList_No_Incoming_TT"));
                }
            }
        }

        clipper.End();

        // Right-click below the rows: add a state
        if (ImGui.BeginPopupContextWindow("bhvStateListContext", ImGuiPopupFlags.MouseButtonRight | ImGuiPopupFlags.NoOpenOverItems))
        {
            View.Structure.StateItems(file, -1);
            ImGui.EndPopup();
        }

        ImGui.EndTable();
    }

    private void DrawHeader(BhvFileWrapper file)
    {
        // The highlighted row (a transition or condition selection keeps its state highlighted)
        var selected = View.Selection.StateIndex;

        EditorQuickBar.BeginHeader("bhvStateListHeader");

        if (EditorQuickBar.CogMenu("bhvStateListCogMenu"))
        {
            View.Structure.StateItems(file, selected);

            ImGui.Separator();

            if (EditorQuickBar.MenuItem("BHV_Cog_Jump_To_Selection", "bhvStateJump", LOC.Get("BHV_StateList_Jump_TT"), selected >= 0))
                View.Selection.ScrollToState = true;

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("behaviorEditor_StateList", ref Filter, ref ExactFilter);
        GUI.Tooltip(LOC.Get("BHV_StateList_Filter_TT"));

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("bhvStateListSearchClear", ref Filter);

        // Quick action bar
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Plus, "bhvStateAddQuick", LOC.Get("BHV_Edit_Add_State_TT")))
            View.Structure.AddState(file);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Clone, "bhvStateDuplicateQuick", LOC.Get("BHV_Edit_Duplicate_State_TT"), selected >= 0))
            View.Structure.DuplicateState(file, selected);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Crosshairs, "bhvStateJumpQuick", LOC.Get("BHV_StateList_Jump_TT"), selected >= 0))
            View.Selection.ScrollToState = true;

        EditorQuickBar.EndHeader();
    }
}
