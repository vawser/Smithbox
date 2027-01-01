#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Editors.AnimationEditor;
using StudioCore.Editors.Common;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Keybinds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// The project's cutscenes, with their aliases where the project has them (by the EMEVD cutscene ID: s10_00_0020 is
/// 10000020), and the cuts of the selected one.
/// </summary>
public class CutsceneListView
{
    private readonly CutsceneEditorView Editor;

    private string Filter = "";
    private bool ExactFilter;
    public bool ScrollToSelection;

    private static readonly Regex NamePattern = new(@"^s(\d{2})_(\d{2})_(\d{4})$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private Dictionary<string, string>? Aliases;

    public CutsceneListView(CutsceneEditorView editor)
    {
        Editor = editor;
    }

    /// <summary>The EMEVD cutscene ID of a cutscene name, or null for a name of another shape.</summary>
    public static int? CutsceneId(string name)
    {
        var m = NamePattern.Match(name);
        if (!m.Success)
            return null;

        return int.Parse(m.Groups[1].Value) * 1000000 + int.Parse(m.Groups[2].Value) * 10000 + int.Parse(m.Groups[3].Value);
    }

    private string? AliasOf(string name)
    {
        if (Aliases == null)
        {
            Aliases = new(StringComparer.OrdinalIgnoreCase);
            if (Editor.Project.Handler.ProjectData?.Aliases.TryGetValue(ProjectAliasType.Cutscenes, out var entries) == true)
            {
                foreach (var entry in entries)
                    Aliases.TryAdd(entry.ID, entry.Name);
            }
        }

        return CutsceneId(name) is { } id && Aliases.TryGetValue(id.ToString(), out var alias) ? alias : null;
    }

    private string MapFilter = "";

    /// <summary>
    /// The map behind the selected cutscene: the one its name implies (sAA_BB → mAA_BB_00_00), or one picked here,
    /// which open world cutscenes need, as nothing in their files says which tile they are on.
    /// </summary>
    private void DisplayMapPicker(CutsceneFile file)
    {
        ImGui.SeparatorText(LOC.Get("CUTSCENE_List_Map"));

        var backdrop = Editor.Backdrop;
        if (!backdrop.CanLoadMaps())
        {
            ImGui.TextDisabled(LOC.Get("CUTSCENE_List_Map_Unavailable"));
            return;
        }

        var current = Editor.CurrentMapFor(file);
        var implied = CutsceneMapBackdrop.ImpliedMap(file.Name);

        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##cutsceneMap", current ?? LOC.Get("CUTSCENE_List_Map_None")))
        {
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##cutsceneMapFilter", LOC.Get("CUTSCENE_List_Filter_Hint"), ref MapFilter, 64);

            if (ImGui.Selectable(LOC.Get("CUTSCENE_List_Map_None"), current == null))
                Editor.SetMapFor(file, null);

            foreach (var map in backdrop.ListMaps())
            {
                if (MapFilter.Length > 0 && !map.Contains(MapFilter, StringComparison.OrdinalIgnoreCase))
                    continue;

                var label = map.Equals(implied, StringComparison.OrdinalIgnoreCase) ? $"{map}  ({LOC.Get("CUTSCENE_List_Map_Implied")})" : map;
                if (ImGui.Selectable($"{label}##map_{map}", map.Equals(current, StringComparison.OrdinalIgnoreCase)))
                    Editor.SetMapFor(file, map);
            }

            ImGui.EndCombo();
        }

        if (implied == null)
            ImGui.TextDisabled(LOC.Get("CUTSCENE_List_Map_Open_World"));

        if (backdrop.LoadingMapId != null)
            ImGui.TextDisabled(LOC.Get("CUTSCENE_List_Map_Loading", backdrop.LoadingMapId));
        else if (backdrop.LoadedMapId != null)
            ImGui.TextDisabled(LOC.Get("CUTSCENE_List_Map_Loaded", backdrop.LoadedMapId, backdrop.PieceCount, backdrop.PartCount));
        else if (!CFG.Current.CutsceneEditor.CutsceneEditor_Load_Map)
            ImGui.TextDisabled(LOC.Get("CUTSCENE_List_Map_Off"));
    }

    /// <summary>The cog menu, the search and the quick action bar, as the Map Editor's lists have them</summary>
    private void DisplayHeader()
    {
        AnimationQuickBar.BeginHeader("cutsceneList");

        CogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("cutsceneList", ref Filter, ref ExactFilter);

        ImGui.SameLine();
        AnimationQuickBar.ClearSearch("cutsceneListSearchClear", ref Filter);

        ImGui.SameLine();
        QuickActionBar();

        AnimationQuickBar.EndHeader();
    }

    private void CogMenu()
    {
        if (!AnimationQuickBar.CogMenu("cutsceneListCogMenu"))
            return;

        // The selected cutscene's actions (as its right-click menu), else only the new ones
        if (Editor.SelectedFile is { } file)
        {
            FileMenu(file);
        }
        else
        {
            var canCreate = Data.Files.Count > 0;

            if (ImGui.MenuItem($"{LOC.Get("CUTSCENE_File_New")}##cutsceneListCogNew", "", false, canCreate))
                NewFile();
            GUI.Tooltip(LOC.Get("CUTSCENE_Menu_New_TT"));

            if (ImGui.MenuItem($"{LOC.Get("CUTSCENE_File_New_Starter")}##cutsceneListCogNewStarter", "", false, canCreate))
                NewStarterFile();
            GUI.Tooltip(LOC.Get("CUTSCENE_File_New_Starter_TT"));
        }

        ImGui.Separator();

        EditorQuickBar.AliasToggles("cutsceneList",
            ref CFG.Current.CutsceneEditor.CutsceneEditor_List_Display_Aliases,
            ref CFG.Current.CutsceneEditor.CutsceneEditor_List_Truncate_Aliases);

        ImGui.Separator();

        if (ImGui.BeginMenu($"{LOC.Get("CUTSCENE_List_Map")}##cutsceneListCogMap"))
        {
            Editor.ViewportControls.MapItems();
            ImGui.EndMenu();
        }

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        var canCreate = Data.Files.Count > 0;

        if (AnimationQuickBar.Button(Icons.Plus, "cutsceneListNew", LOC.Get("CUTSCENE_Menu_New_TT"), canCreate))
            NewFile();

        ImGui.SameLine();
        if (AnimationQuickBar.Button(Icons.Clone, "cutsceneListNewStarter", LOC.Get("CUTSCENE_File_New_Starter_TT"), canCreate))
            NewStarterFile();
    }

    public void Display()
    {
        var files = Editor.Data?.Files;
        if (files == null)
            return;

        DisplayHeader();

        var selected = Editor.SelectedFile;

        // The cuts of the selected cutscene, above the list so they stay in view
        if (selected?.Mqb is { } mqb)
        {
            ImGui.SeparatorText(LOC.Get("CUTSCENE_List_Cuts", selected.Name));
            for (var i = 0; i < mqb.Cuts.Count; i++)
            {
                var cut = mqb.Cuts[i];
                var seconds = cut.Duration / (mqb.Framerate > 0 ? mqb.Framerate : 30);
                if (ImGui.Selectable($"{cut.Name}  ({cut.Duration + 1} f, {seconds:0.0} s)##cut{i}", i == Editor.SelectedCut))
                {
                    Editor.SelectCut(i);
                    Section = ListSection.Cuts;
                }

                if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    Section = ListSection.Cuts;

                if (ImGui.BeginPopupContextItem($"##cutMenu{i}"))
                {
                    CutMenu(selected, i);
                    ImGui.EndPopup();
                }
            }

            DisplayMapPicker(selected);
        }
        else if (selected?.LoadError is { } error)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, error);
        }

        ImGui.SeparatorText(LOC.Get("CUTSCENE_List_Cutscenes", files.Count));

        if (ImGui.BeginChild("##cutsceneListChild"))
        {
            foreach (var file in files)
            {
                var alias = AliasOf(file.Name);

                // The shared filter: name or alias, + and |, Exact, and "modified" / "added" (the status is only read
                // when a term asks for it)
                if (!EditorFilters.IsMatch(Filter, file.Name, ExactFilter,
                        () => file.IsNew ? VanillaStatus.Added : Editor.Project.VFS.FileStatus(file.Entry.Path), alias ?? ""))
                    continue;

                var isSelected = file == selected;

                // Against the game's file: a new (unsaved) cutscene is Added, else the saved file's status
                var vanillaStatus = file.IsNew ? VanillaStatus.Added : Editor.Project.VFS.FileStatus(file.Entry.Path);
                var coloured = VanillaMarkers.PushColour(vanillaStatus);

                // The ## suffix keeps the ID the same as the changed marker comes and goes
                var clicked = ImGui.Selectable($"{file.Name}{(file.IsDirty || file.PendingRevert ? "*" : "")}##cutscene_{file.Name}", isSelected);

                VanillaMarkers.PopColour(coloured);
                if (coloured)
                    GUI.Tooltip(file.IsNew ? LOC.Get("CUTSCENE_File_New_TT") : VanillaMarkers.TooltipText(vanillaStatus) ?? "");

                if (clicked)
                {
                    Editor.Select(file, 0);
                    Section = ListSection.Files;
                }

                if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    Section = ListSection.Files;

                if (ImGui.BeginPopupContextItem($"##cutsceneMenu_{file.Name}"))
                {
                    FileMenu(file);
                    ImGui.EndPopup();
                }

                if (isSelected && ScrollToSelection)
                {
                    ImGui.SetScrollHereY();
                    ScrollToSelection = false;
                }

                Markers(file);

                GUI.DisplaySectionAlias(alias,
                    CFG.Current.CutsceneEditor.CutsceneEditor_List_Display_Aliases,
                    CFG.Current.CutsceneEditor.CutsceneEditor_List_Truncate_Aliases);
            }
        }

        ImGui.EndChild();

        DrawNamePopup();
    }

    /// <summary>A pending revert gets an icon; new / modified / added files are shown by the label's colour</summary>
    private void Markers(CutsceneFile file)
    {
        if (file.PendingRevert)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, Icons.Undo);
            GUI.Tooltip(LOC.Get("CUTSCENE_File_Reverting_TT"));
        }
    }

    // ---- structure: cutscenes and cuts added, renamed, deleted, copied and pasted (undoable, written on save)

    /// <summary>Which list the last click was in, for the Copy, Paste and Delete shortcuts</summary>
    private enum ListSection { Files, Cuts }

    private ListSection Section = ListSection.Files;

    private CutsceneData Data => Editor.Data;

    private void FileMenu(CutsceneFile file)
    {
        if (ImGui.MenuItem(LOC.Get("CUTSCENE_File_New")))
            AskName(NameMode.NewFile, file, -1, Data.SuggestName(file));
        GUI.Tooltip(LOC.Get("CUTSCENE_File_New_TT2"));

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_File_New_Starter")))
            AskName(NameMode.StarterFile, file, -1, Data.SuggestName(file));
        GUI.Tooltip(LOC.Get("CUTSCENE_File_New_Starter_TT"));

        var renameRefusal = CutsceneFileOps.RenameRefusal(file);
        if (ImGui.MenuItem(LOC.Get("CUTSCENE_File_Rename"), "", false, renameRefusal == null))
            AskName(NameMode.RenameFile, file, -1, file.Name);
        GUI.Tooltip(LOC.Get(renameRefusal ?? "CUTSCENE_File_Rename_TT"));

        var deleteRefusal = CutsceneFileOps.DeleteRefusal(Data, file);
        if (ImGui.MenuItem(LOC.Get("CUTSCENE_File_Delete"), InputManager.GetHint(KeybindID.Delete), false, deleteRefusal == null))
            DeleteFile(file);
        GUI.Tooltip(LOC.Get(CutsceneFileOps.DeleteTooltip(Data, file)));

        ImGui.Separator();

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_File_Copy"), InputManager.GetHint(KeybindID.Copy)))
            CopyFile(file);
        GUI.Tooltip(LOC.Get("CUTSCENE_File_Copy_TT"));

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_File_Paste"), InputManager.GetHint(KeybindID.Paste), false, Editor.CopiedFile != null))
            PasteFile();
        GUI.Tooltip(Editor.CopiedFile != null ? LOC.Get("CUTSCENE_File_Paste_TT", Editor.CopiedFile.Name) : LOC.Get("CUTSCENE_File_Paste_None_TT"));

        ImGui.Separator();

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_File_Copy_Name")))
            ImGui.SetClipboardText(file.Name);

        // Where the cutscene is used: params, event scripts and the other systems that name cutscene IDs
        if (CutsceneId(file) is { } cutsceneId)
            RefFindUsagesMenu.Item(Editor.Project, RefTarget.Cutscene(cutsceneId, file.Name), $"cutsceneFile_{file.Name}", separatorBefore: true);
    }

    /// <summary>
    /// The cutscene ID a file stands for: the digits of its name (10000040 for s10_00_0040), as the reference layer
    /// pairs cutscene IDs with files. Null when the name has none.
    /// </summary>
    private static long? CutsceneId(CutsceneFile file)
    {
        var digits = new string((file?.Name ?? "").Where(char.IsDigit).ToArray());
        return digits.Length > 0 && digits.Length <= 18 && long.TryParse(digits, out var id) && id > 0 ? id : null;
    }

    private void CutMenu(CutsceneFile file, int index)
    {
        var mqb = file.Mqb!;
        var cut = mqb.Cuts[index];

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Cut_Add")))
            AskName(NameMode.NewCut, file, index, CutsceneCutOps.SuggestName(file, index));
        GUI.Tooltip(LOC.Get("CUTSCENE_Cut_Add_TT"));

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Cut_Add_Starter")))
            AskName(NameMode.StarterCut, file, index, CutsceneCutOps.SuggestName(file, index));
        GUI.Tooltip(LOC.Get("CUTSCENE_Cut_Add_Starter_TT"));

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Cut_Rename")))
            AskName(NameMode.RenameCut, file, index, cut.Name);
        GUI.Tooltip(LOC.Get("CUTSCENE_Cut_Rename_TT"));

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Length_Change")))
            Editor.LengthDialog.Open(file, index);
        GUI.Tooltip(LOC.Get("CUTSCENE_Length_Change_TT"));

        var deleteRefusal = CutsceneCutOps.DeleteRefusal(file);
        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Cut_Delete"), InputManager.GetHint(KeybindID.Delete), false, deleteRefusal == null))
            DeleteCut(file, index);
        GUI.Tooltip(LOC.Get(deleteRefusal ?? "CUTSCENE_Cut_Delete_TT"));

        ImGui.Separator();

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Cut_Copy"), InputManager.GetHint(KeybindID.Copy)))
            CopyCut(file, index);
        GUI.Tooltip(LOC.Get("CUTSCENE_Cut_Copy_TT"));

        var clip = Editor.CopiedCut;
        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Cut_Paste"), InputManager.GetHint(KeybindID.Paste), false, clip != null))
            PasteCut(file, index);
        GUI.Tooltip(clip != null ? LOC.Get("CUTSCENE_Cut_Paste_TT", clip.Cut.Name, clip.SourceName) : LOC.Get("CUTSCENE_Cut_Paste_None_TT"));
    }

    /// <summary>Ctrl+C, Ctrl+V and Delete in the list: on the cut or the cutscene, whichever list was clicked last</summary>
    public void Shortcuts()
    {
        if (ImGui.GetIO().WantTextInput || Editor.SelectedFile is not { } file)
            return;

        if (Section == ListSection.Cuts && file.Mqb is { } mqb && Editor.SelectedCut >= 0 && Editor.SelectedCut < mqb.Cuts.Count)
        {
            if (InputManager.IsPressed(KeybindID.Copy))
                CopyCut(file, Editor.SelectedCut);
            else if (InputManager.IsPressed(KeybindID.Paste) && Editor.CopiedCut != null)
                PasteCut(file, Editor.SelectedCut);
            else if (InputManager.IsPressed(KeybindID.Delete) && CutsceneCutOps.DeleteRefusal(file) == null)
                DeleteCut(file, Editor.SelectedCut);
        }
        else if (Section == ListSection.Files)
        {
            if (InputManager.IsPressed(KeybindID.Copy))
                CopyFile(file);
            else if (InputManager.IsPressed(KeybindID.Paste) && Editor.CopiedFile != null)
                PasteFile();
            else if (InputManager.IsPressed(KeybindID.Delete) && CutsceneFileOps.DeleteRefusal(Data, file) == null)
                DeleteFile(file);
        }
    }

    /// <summary>A new cutscene beside the selected one (else the first), its name asked first</summary>
    public void NewFile()
    {
        var beside = Editor.SelectedFile ?? Data.Files.FirstOrDefault();
        if (beside != null)
            AskName(NameMode.NewFile, beside, -1, Data.SuggestName(beside));
    }

    /// <summary>A new cutscene with a starter cut, beside the selected one (else the first), its name and source asked first</summary>
    public void NewStarterFile()
    {
        var beside = Editor.SelectedFile ?? Data.Files.FirstOrDefault();
        if (beside != null)
            AskName(NameMode.StarterFile, beside, -1, Data.SuggestName(beside));
    }

    private void CopyFile(CutsceneFile file)
    {
        Editor.CopiedFile = file;
        Smithbox.Log(this, LOC.Get("CUTSCENE_File_Copied", file.Name));
    }

    private void PasteFile()
    {
        if (Editor.CopiedFile is { } source)
            AskName(NameMode.PasteFile, source, -1, Data.SuggestName(source));
    }

    private void DeleteFile(CutsceneFile file) => Editor.Execute(CutsceneFileOps.Delete(Data, file));

    private void CopyCut(CutsceneFile file, int index)
    {
        Editor.CopiedCut = CutsceneCutOps.Copy(Editor.Project, file, file.Mqb!.Cuts[index]);
        Smithbox.Log(this, LOC.Get("CUTSCENE_Cut_Copied", file.Mqb.Cuts[index].Name, file.Name));
    }

    private void PasteCut(CutsceneFile file, int index)
    {
        if (Editor.CopiedCut != null)
            AskName(NameMode.PasteCut, file, index, CutsceneCutOps.SuggestName(file, index));
    }

    private void DeleteCut(CutsceneFile file, int index) =>
        Editor.Execute(CutsceneCutOps.Delete(Editor.Project, file, file.Mqb!.Cuts[index]));

    // ---- the name popup

    private enum NameMode { NewFile, RenameFile, PasteFile, NewCut, RenameCut, PasteCut, StarterFile, StarterCut }

    private static bool IsStarter(NameMode mode) => mode is NameMode.StarterFile or NameMode.StarterCut;

    // The cut a starter is made from (kept between popups), and the starter list's filter
    private CutsceneStarterSource? StarterSource;
    private string StarterFilter = "";

    // What the popup is for, the cutscene (or, pasting one, the copied cutscene) and the cut it acts on, and the name
    private NameMode Mode;
    private CutsceneFile? NameFile;
    private int NameCut = -1;
    private string NameText = "";
    private bool OpenNamePopup;

    private void AskName(NameMode mode, CutsceneFile file, int cut, string suggestion)
    {
        Mode = mode;
        NameFile = file;
        NameCut = cut;
        NameText = suggestion;
        OpenNamePopup = true;

        if (IsStarter(mode))
            Editor.Starters.Start();
    }

    private string StarterLabel(CutsceneStarterSource s)
    {
        var alias = AliasOf(s.FileName);
        var text = LOC.Get("CUTSCENE_Starter_Source", s.FileName, s.CutName, s.Duration, (s.Duration / s.Framerate).ToString("0.0"), s.OtherActors);
        return alias != null ? $"{text}  {alias}" : text;
    }

    /// <summary>The cut a starter is made from: the project's cuts with the player and one camera, fewest other actors first</summary>
    private void DisplayStarterSource()
    {
        var index = Editor.Starters;
        ImGui.TextDisabled(LOC.Get("CUTSCENE_Starter_From"));

        if (!index.IsReady)
        {
            ImGui.TextDisabled(LOC.Get(index.IsBuilding ? "CUTSCENE_Starter_Reading" : "CUTSCENE_Starter_None"));
            return;
        }

        var sources = index.Sources;
        if (sources.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("CUTSCENE_Starter_None"));
            return;
        }

        if (StarterSource == null || !sources.Contains(StarterSource))
            StarterSource = sources[0];

        ImGui.SetNextItemWidth(420f * DPI.UIScale());
        if (ImGui.BeginCombo("##cutsceneStarterSource", StarterLabel(StarterSource)))
        {
            ImGui.SetNextItemWidth(-1);
            if (ImGui.IsWindowAppearing())
                ImGui.SetKeyboardFocusHere();
            ImGui.InputTextWithHint("##cutsceneStarterFilter", LOC.Get("CUTSCENE_List_Filter_Hint"), ref StarterFilter, 64);

            foreach (var s in sources)
            {
                var label = StarterLabel(s);
                if (StarterFilter.Length > 0 && !label.Contains(StarterFilter, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (ImGui.Selectable($"{label}##starter_{s.FileName}_{s.CutName}", s == StarterSource))
                    StarterSource = s;
            }

            ImGui.EndCombo();
        }

        GUI.Tooltip(LOC.Get("CUTSCENE_Starter_From_TT"));
    }

    private void DrawNamePopup()
    {
        if (OpenNamePopup)
        {
            ImGui.OpenPopup("##cutsceneNamePopup");
            OpenNamePopup = false;
        }

        if (!ImGui.BeginPopup("##cutsceneNamePopup"))
            return;

        var file = NameFile;
        var isCut = Mode is NameMode.NewCut or NameMode.RenameCut or NameMode.PasteCut or NameMode.StarterCut;
        var cut = isCut && file?.Mqb is { } m && NameCut >= 0 && NameCut < m.Cuts.Count ? m.Cuts[NameCut] : null;
        if (file == null || isCut && cut == null || Mode == NameMode.PasteCut && Editor.CopiedCut == null)
        {
            ImGui.CloseCurrentPopup();
            ImGui.EndPopup();
            return;
        }

        ImGui.TextDisabled(Mode switch
        {
            NameMode.NewFile => LOC.Get("CUTSCENE_Name_New_File", file.Name),
            NameMode.RenameFile => LOC.Get("CUTSCENE_Name_Rename_File", file.Name),
            NameMode.PasteFile => LOC.Get("CUTSCENE_Name_Paste_File", file.Name),
            NameMode.NewCut => LOC.Get("CUTSCENE_Name_New_Cut", cut!.Name),
            NameMode.RenameCut => LOC.Get("CUTSCENE_Name_Rename_Cut", cut!.Name),
            NameMode.StarterFile => LOC.Get("CUTSCENE_Name_Starter_File", file.Name),
            NameMode.StarterCut => LOC.Get("CUTSCENE_Name_Starter_Cut", cut!.Name),
            _ => LOC.Get("CUTSCENE_Name_Paste_Cut", Editor.CopiedCut!.Cut.Name, Editor.CopiedCut.SourceName, cut!.Name)
        });

        ImGui.SetNextItemWidth(260f * DPI.UIScale());
        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();
        ImGui.InputText("##cutsceneNameText", ref NameText, 64);

        // Leaving the field after an edit applies it, unless the click that left it was on Cancel (checked below). A
        // starter also asks for its source, so only its Create button applies it.
        var committed = GUI.InputCommitted() && !IsStarter(Mode);

        if (IsStarter(Mode))
            DisplayStarterSource();

        var name = NameText.Trim();
        var refusal = Mode switch
        {
            NameMode.NewFile or NameMode.PasteFile or NameMode.StarterFile => Data.NameRefusal(file, name),
            NameMode.RenameFile => CutsceneFileOps.RenameRefusal(file) ?? Data.NameRefusal(file, name, file),
            NameMode.RenameCut => CutsceneCutOps.NameRefusal(file, name, cut),
            _ => CutsceneCutOps.NameRefusal(file, name)
        };

        if (refusal != null && refusal != "CUTSCENE_File_No_Change")
            GUI.WrappedTextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get(refusal, name));
        else if (!isCut && CutsceneId(name) is { } id)
            ImGui.TextDisabled(LOC.Get("CUTSCENE_Name_Id", id));

        var label = Mode switch
        {
            NameMode.RenameFile or NameMode.RenameCut => LOC.Get("CUTSCENE_Name_Rename"),
            NameMode.PasteFile or NameMode.PasteCut => LOC.Get("CUTSCENE_Name_Paste"),
            _ => LOC.Get("CUTSCENE_Name_Create")
        };

        ImGui.BeginDisabled(refusal != null || IsStarter(Mode) && StarterSource == null);
        var go = ImGui.Button($"{label}##cutsceneNameGo");
        ImGui.EndDisabled();

        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("CUTSCENE_Name_Cancel")}##cutsceneNameCancel"))
            ImGui.CloseCurrentPopup();
        else if (go || committed && refusal == null && !ImGui.IsItemActive())
        {
            Apply(file, NameCut, name);
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private void Apply(CutsceneFile file, int cutIndex, string name)
    {
        var project = Editor.Project;
        switch (Mode)
        {
            case NameMode.NewFile:
            case NameMode.PasteFile:
            {
                var action = Mode == NameMode.NewFile ? CutsceneFileOps.AddBlank(Data, file, name) : CutsceneFileOps.Paste(Data, file, name);
                Editor.Execute(action);
                if (action != null && Data.Files.FirstOrDefault(f => f.Name == name) is { } made)
                {
                    Editor.Select(made, 0);
                    ScrollToSelection = true;
                }
                break;
            }
            case NameMode.RenameFile:
                Editor.Execute(CutsceneFileOps.Rename(Data, file, name));
                ScrollToSelection = true;
                break;
            case NameMode.NewCut:
            case NameMode.PasteCut:
            {
                var action = Mode == NameMode.NewCut
                    ? CutsceneCutOps.Add(file, cutIndex + 1, name)
                    : CutsceneCutOps.Paste(project, file, cutIndex + 1, name, Editor.CopiedCut!);
                Editor.Execute(action);
                if (action != null && file == Editor.SelectedFile)
                    Editor.SelectCut(cutIndex + 1);
                break;
            }
            case NameMode.RenameCut:
                Editor.Execute(CutsceneCutOps.Rename(project, file, file.Mqb!.Cuts[cutIndex], name));
                break;
            case NameMode.StarterFile:
            {
                if (StarterSource == null || CutsceneStarter.From(Data, StarterSource) is not { } starter)
                    break;

                var action = CutsceneFileOps.AddStarter(Data, file, name, starter);
                Editor.Execute(action);
                if (action != null && Data.Files.FirstOrDefault(f => f.Name == name) is { } made)
                {
                    Editor.Select(made, 0);
                    ScrollToSelection = true;
                }
                break;
            }
            case NameMode.StarterCut:
            {
                if (StarterSource == null || CutsceneStarter.From(Data, StarterSource) is not { } starter)
                    break;

                var action = CutsceneCutOps.Paste(project, file, cutIndex + 1, name, starter);
                Editor.Execute(action);
                if (action != null && file == Editor.SelectedFile)
                    Editor.SelectCut(cutIndex + 1);
                break;
            }
        }
    }
}
