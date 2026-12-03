using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.BehaviorEditor;

/// <summary>
/// The behbnds (one per character) and their .bhv files
/// </summary>
public class BhvFileList
{
    private readonly BhvEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;

    public bool ScrollToSelection;

    public BhvFileList(BhvEditorView view)
    {
        View = view;
    }

    private BhvBank Bank => View.Project.Handler.BehaviorData?.PrimaryBank;

    public void Draw()
    {
        GUI.TitleHeader(LOC.Get("BHV_FileList_Header"), LOC.Get("BHV_FileList_Header_TT"));

        DrawHeader();

        ImGui.BeginChild("bhvFileList", Vector2.Zero, ImGuiChildFlags.Borders);

        var bank = Bank;
        if (bank != null)
        {
            if (bank.Binders.Count == 0)
                ImGui.TextDisabled(LOC.Get("BHV_FileList_No_Binders"));

            foreach (var binder in bank.Binders)
                DrawBinder(binder);
        }

        ImGui.EndChild();

        OpenState = null;
    }

    // Set by Expand All / Collapse All for one frame: every behbnd is opened or closed
    private bool? OpenState;

    private void DrawHeader()
    {
        EditorQuickBar.BeginHeader("bhvFileListHeader");

        if (EditorQuickBar.CogMenu("bhvFileListCogMenu"))
        {
            if (EditorQuickBar.MenuItem("BHV_Cog_Jump_To_Selection", "bhvFileJump", LOC.Get("BHV_FileList_Jump_TT"), View.Selection.SelectedFile != null))
                ScrollToSelection = true;

            ImGui.Separator();

            if (EditorQuickBar.MenuItem("BHV_Cog_Expand_All", "bhvFileExpandAll", LOC.Get("BHV_FileList_Expand_All_TT")))
                OpenState = true;

            if (EditorQuickBar.MenuItem("BHV_Cog_Collapse_All", "bhvFileCollapseAll", LOC.Get("BHV_FileList_Collapse_All_TT")))
                OpenState = false;

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("behaviorEditor_FileList", ref Filter, ref ExactFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("bhvFileListSearchClear", ref Filter);

        // Quick action bar
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Crosshairs, "bhvFileJumpQuick", LOC.Get("BHV_FileList_Jump_TT"), View.Selection.SelectedFile != null))
            ScrollToSelection = true;

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Compress, "bhvFileCollapseQuick", LOC.Get("BHV_FileList_Collapse_All_TT")))
            OpenState = false;

        EditorQuickBar.EndHeader();
    }

    private void DrawBinder(BhvBinderWrapper binder)
    {
        // A filter matches the behbnd name or any of its file names
        var binderMatches = EditorFilters.IsMatch(Filter, binder.Name, ExactFilter, () => binder.VanillaStatus);
        var files = binderMatches ? binder.Files : binder.Files.Where(f => EditorFilters.IsMatch(Filter, f.Name, ExactFilter, () => binder.FileStatus(f))).ToList();

        if (!binderMatches && files.Count == 0)
            return;

        var isSelectedBinder = View.Selection.SelectedBinder == binder;
        var label = binder.IsDirty() ? $"{binder.Name}*" : binder.Name;

        if (ScrollToSelection && isSelectedBinder)
            ImGui.SetNextItemOpen(true);
        else if (OpenState is { } openState)
            ImGui.SetNextItemOpen(openState);
        else if (Filter.Length > 0 && !binderMatches)
            ImGui.SetNextItemOpen(true, ImGuiCond.Always);

        // The saved binder against the game's
        var binderStatus = binder.VanillaStatus;
        var binderColoured = VanillaMarkers.PushColour(binderStatus);

        var open = ImGui.TreeNodeEx($"{label}##bhvBinder_{binder.Name}",
            isSelectedBinder ? ImGuiTreeNodeFlags.Selected | ImGuiTreeNodeFlags.SpanAvailWidth : ImGuiTreeNodeFlags.SpanAvailWidth);

        VanillaMarkers.PopColour(binderColoured);

        var binderTip = LOC.Get("BHV_FileList_Binder_TT", binder.FilePath, binder.Files.Count, binder.OtherEntryCount);
        GUI.Tooltip(binderColoured && VanillaMarkers.TooltipText(binderStatus) is { } binderNote
            ? $"{binderTip}\n{binderNote}"
            : binderTip);

        if (!open)
            return;

        foreach (var file in files)
        {
            var b = file.BHV;
            var name = file.IsDirty ? $"{file.Name}*" : file.Name;
            var selected = View.Selection.SelectedFile == file;

            // The saved .bhv against the game's entry of the same name
            var fileStatus = binder.FileStatus(file);
            var fileColoured = VanillaMarkers.PushColour(fileStatus);

            var clicked = ImGui.Selectable($"{name}##bhvFile_{binder.Name}_{file.Key}", selected);

            VanillaMarkers.PopColour(fileColoured);
            if (fileColoured)
                VanillaMarkers.Tooltip(fileStatus);

            if (clicked)
            {
                View.Selection.SelectFile(file);
            }

            if (selected && ScrollToSelection)
            {
                ImGui.SetScrollHereY();
                ScrollToSelection = false;
            }

            // Version and kind, dimmed, after the name
            ImGui.SameLine();
            ImGui.TextDisabled(LOC.Get("BHV_FileList_File_Info", b.Version, BhvDisplay.KindLabel(b), b.States.Count));

            if (b.Version != 12)
                GUI.Tooltip(LOC.Get("BHV_FileList_Old_Version_TT", b.Version));
        }

        foreach (var key in binder.UnreadableFiles)
        {
            ImGui.TextDisabled($"{Path.GetFileName(key)} {Icons.ExclamationTriangle}");
            GUI.Tooltip(LOC.Get("BHV_FileList_Unreadable_TT"));
        }

        ImGui.TreePop();
    }
}
