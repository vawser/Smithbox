using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using System.Globalization;
using System.Numerics;

namespace StudioCore.Editors.BehaviorEditor;

/// <summary>
/// The selected file's animation records (was struct B): TAE animation IDs the states play
/// </summary>
public class BhvAnimationList
{
    private readonly BhvEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;

    public BhvAnimationList(BhvEditorView view)
    {
        View = view;
    }

    public void Draw()
    {
        GUI.TitleHeader(LOC.Get("BHV_AnimationList_Header"), LOC.Get("BHV_AnimationList_Header_TT"));

        var file = View.Selection.SelectedFile;
        if (file == null)
        {
            ImGui.TextDisabled(LOC.Get("BHV_Label_Select_File"));
            return;
        }

        var b = file.BHV;
        var hasExtras = b.Version >= 10;

        DrawHeader(file);

        // Filter by index or TAE animation ID
        var rows = new List<int>();
        for (int i = 0; i < b.Animations.Count; i++)
        {
            var animId = BhvDisplay.AnimationId(b, i);
            if (Filter.Length == 0
                || EditorFilters.IsMatch(Filter, i.ToString(), ExactFilter)
                || (animId >= 0 && EditorFilters.IsMatch(Filter, animId.ToString(), ExactFilter)))
            {
                rows.Add(i);
            }
        }
        var columns = hasExtras ? 5 : 3;

        var flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Resizable;

        if (!ImGui.BeginTable("bhvAnimationTable", columns, flags, Vector2.Zero))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_Index"));
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_Tae_Id"));
        if (hasExtras)
        {
            ImGui.TableSetupColumn(LOC.Get("BHV_Column_Extra_Ids"), ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn(LOC.Get("BHV_Column_Blend"));
        }
        ImGui.TableSetupColumn(LOC.Get("BHV_Column_Used_By"));
        ImGui.TableHeadersRow();

        // The scroll target row, found before the clipper skips it
        var scrollRow = View.Selection.ScrollToAnimation ? rows.IndexOf(View.Selection.AnimationIndex) : -1;
        if (scrollRow >= 0)
        {
            ImGui.SetScrollY(scrollRow * ImGui.GetTextLineHeightWithSpacing());
            View.Selection.ScrollToAnimation = false;
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(rows.Count);

        while (clipper.Step())
        {
            for (int r = clipper.DisplayStart; r < clipper.DisplayEnd; r++)
            {
                var i = rows[r];
                var record = b.Animations[i];

                ImGui.TableNextRow();

                ImGui.TableNextColumn();
                if (ImGui.Selectable($"{i}##bhvAnimation_{i}", View.Selection.Target is BhvTarget.Animation && View.Selection.AnimationIndex == i, ImGuiSelectableFlags.SpanAllColumns))
                    View.Selection.SelectAnimation(i);

                if (ImGui.BeginPopupContextItem($"bhvAnimationContext_{i}"))
                {
                    View.Selection.SelectAnimation(i);
                    View.Structure.AnimationItems(file, i);
                    ImGui.EndPopup();
                }

                ImGui.TableNextColumn();
                var id = BhvDisplay.AnimationId(b, i);
                if (id >= 0) ImGui.Text(id.ToString()); else ImGui.TextDisabled("-1");

                if (hasExtras)
                {
                    ImGui.TableNextColumn();
                    var extras = Enumerable.Range(0, 3)
                        .Select(k => BitConverter.ToInt32(record, BHV.V12.AnimationExtraIds + 4 * k))
                        .Where(v => v >= 0).ToList();
                    if (extras.Count > 0) ImGui.Text(string.Join(", ", extras)); else ImGui.TextDisabled("-");

                    ImGui.TableNextColumn();
                    ImGui.Text(BitConverter.ToSingle(record, BHV.V12.AnimationBlendTime).ToString("0.###", CultureInfo.InvariantCulture));
                }

                ImGui.TableNextColumn();
                var users = View.Format.AnimationUserCount(file, i);
                if (users > 0) ImGui.Text(users.ToString()); else ImGui.TextDisabled("0");
            }
        }

        clipper.End();

        if (ImGui.BeginPopupContextWindow("bhvAnimationListContext", ImGuiPopupFlags.MouseButtonRight | ImGuiPopupFlags.NoOpenOverItems))
        {
            View.Structure.AnimationItems(file, -1);
            ImGui.EndPopup();
        }

        ImGui.EndTable();
    }

    private void DrawHeader(BhvFileWrapper file)
    {
        var selected = View.Selection.Target is BhvTarget.Animation ? View.Selection.AnimationIndex : -1;

        EditorQuickBar.BeginHeader("bhvAnimationListHeader");

        if (EditorQuickBar.CogMenu("bhvAnimationListCogMenu"))
        {
            View.Structure.AnimationItems(file, selected);

            ImGui.Separator();

            if (EditorQuickBar.MenuItem("BHV_Cog_Jump_To_Selection", "bhvAnimationJump", LOC.Get("BHV_AnimationList_Jump_TT"), selected >= 0))
                View.Selection.ScrollToAnimation = true;

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("behaviorEditor_AnimationList", ref Filter, ref ExactFilter);
        GUI.Tooltip(LOC.Get("BHV_AnimationList_Filter_TT"));

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("bhvAnimationListSearchClear", ref Filter);

        // Quick action bar
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Plus, "bhvAnimationAddQuick", LOC.Get("BHV_Edit_Add_Animation_TT")))
            View.Structure.AddAnimation(file);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Crosshairs, "bhvAnimationJumpQuick", LOC.Get("BHV_AnimationList_Jump_TT"), selected >= 0))
            View.Selection.ScrollToAnimation = true;

        EditorQuickBar.EndHeader();
    }
}
