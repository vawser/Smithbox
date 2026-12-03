using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The project's ESD files, by script kind. A binder opens to its ESDs (read when first opened).
/// </summary>
public class EsdFileList
{
    private readonly EsdEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;

    public bool ScrollToSelection;

    public EsdFileList(EsdEditorView view)
    {
        View = view;
    }

    private EsdBank Bank => View.Project.Handler.EsdData?.PrimaryBank;

    private EsdAliases Aliases => View.Project.Handler.EsdData?.Aliases;

    private readonly EsdAliasMenu AliasMenu = new();

    /// <summary>The container's alias submenu, at the top of its right-click menu</summary>
    private void ContainerAliasMenu(EsdContainer container)
    {
        var aliases = Aliases;
        if (aliases == null)
            return;

        if (AliasMenu.Draw("esdContainerAlias", aliases.ContainerAlias(container), LOC.Get("ESD_Alias_Menu_File_TT"), null, out var name))
        {
            aliases.SetContainerAlias(container, name);
            ImGui.CloseCurrentPopup();
        }
        ImGui.Separator();
    }

    /// <summary>A binder entry's alias submenu, at the top of its right-click menu</summary>
    private void FileAliasMenu(EsdFileWrapper file)
    {
        var aliases = Aliases;
        if (aliases == null)
            return;

        if (AliasMenu.Draw("esdFileAlias", aliases.FileAlias(file), LOC.Get("ESD_Alias_Menu_File_TT"), null, out var name))
        {
            aliases.SetFileAlias(file, name);
            ImGui.CloseCurrentPopup();
        }
        ImGui.Separator();
    }

    /// <summary>
    /// An alias after a list item's name, in the alias colour, as the cog menu's alias toggles have it. reserve is the
    /// width of what follows it on the line, so a truncated alias leaves room for it.
    /// </summary>
    private static void AliasText(string alias, float reserve = 0)
    {
        GUI.DisplaySectionAlias(alias,
            CFG.Current.EsdEditor.EsdEditor_File_List_Display_Aliases,
            CFG.Current.EsdEditor.EsdEditor_File_List_Truncate_Aliases,
            reserve: reserve);
    }

    /// <summary>The width the markers after a container's alias take (see Markers)</summary>
    private static float MarkersWidth(EsdContainer container, EsdFileWrapper file)
    {
        string text = null;

        if (container.LoadError != null || file?.LoadError != null)
            text = Icons.ExclamationTriangle;
        else if (CFG.Current.EsdEditor.EsdEditor_File_List_Display_Counts)
        {
            if (container.IsLoaded && container.IsBinder)
                text = LOC.Get("ESD_FileList_Esd_Count", container.Files.Count);
            else if (file?.Esd != null)
                text = LOC.Get("ESD_FileList_Machine_Count", file.Esd.StateGroups.Count);
        }

        var width = GUI.TrailingTextWidth(text);

        if (container.PendingRevert)
            width += GUI.TrailingTextWidth(Icons.Undo);

        return width;
    }

    public void Draw()
    {
        GUI.TitleHeader(LOC.Get("ESD_FileList_Header"), LOC.Get("ESD_FileList_Header_TT"));

        DrawHeader();

        ImGui.BeginChild("esdFileList", Vector2.Zero, ImGuiChildFlags.Borders);

        Rows.Clear();

        var bank = Bank;
        if (bank != null)
        {
            if (bank.Containers.Count == 0)
                ImGui.TextDisabled(LOC.Get("ESD_FileList_No_Files"));

            foreach (var group in bank.Containers.GroupBy(c => c.Kind))
            {
                var visible = group.Where(Matches).ToList();
                if (visible.Count == 0)
                    continue;

                var open = ImGui.CollapsingHeader($"{KindName(group.Key)} ({visible.Count})##esdKind_{group.Key}",
                    ImGuiTreeNodeFlags.DefaultOpen);
                GUI.Tooltip(KindTooltip(group.Key));

                if (!open)
                    continue;

                foreach (var container in visible)
                    DrawContainer(container);
            }
        }

        HandleKeys();

        DrawNamePopup();

        ImGui.EndChild();
    }

    /// <summary>The cog menu, the search, then the quick action bar: Jump to Selection</summary>
    private void DrawHeader()
    {
        var selection = View.Selection;
        var hasSelection = selection.SelectedContainer != null;

        EditorQuickBar.BeginHeader("esdFileListHeader");

        if (EditorQuickBar.CogMenu("esdFileListCogMenu"))
        {
            // The selected item's own right-click items: an ESD in a binder, else its binder or loose file
            if (selection.SelectedFile is { } file && file.Container.IsBinder)
                FileMenu(file);
            else if (selection.SelectedContainer is { } container)
                ContainerMenu(container);

            if (EditorQuickBar.MenuItem("ESD_Cog_Jump_To_Selection", "esdFileJump", LOC.Get("ESD_FileList_Jump_TT"), hasSelection))
                ScrollToSelection = true;

            ImGui.Separator();

            EditorQuickBar.Checkbox("ESD_FileList_Show_Counts", "esdFileShowCounts",
                ref CFG.Current.EsdEditor.EsdEditor_File_List_Display_Counts, "ESD_FileList_Show_Counts_TT");

            EditorQuickBar.Checkbox("ESD_FileList_Show_Aliases", "esdFileShowAliases",
                ref CFG.Current.EsdEditor.EsdEditor_File_List_Display_Aliases, "ESD_FileList_Show_Aliases_TT");

            EditorQuickBar.AliasTruncateToggle("esdFileList",
                ref CFG.Current.EsdEditor.EsdEditor_File_List_Truncate_Aliases,
                CFG.Current.EsdEditor.EsdEditor_File_List_Display_Aliases);

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("esdEditor_FileList", ref Filter, ref ExactFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("esdFileListSearchClear", ref Filter);

        // Quick action bar
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Crosshairs, "esdFileJumpQuick", LOC.Get("ESD_FileList_Jump_TT"), hasSelection))
            ScrollToSelection = true;

        EditorQuickBar.EndHeader();
    }

    /// <summary>The rows drawn this frame, top to bottom: a container (File null) or an ESD of an open binder</summary>
    private readonly List<(EsdContainer Container, EsdFileWrapper File)> Rows = new();

    /// <summary>Up / Down step through the drawn rows (collapsed groups and binders are skipped) while the list has focus</summary>
    private void HandleKeys()
    {
        if (!ImGui.IsWindowFocused() || ImGui.IsAnyItemActive() || Rows.Count == 0)
            return;

        var dir = GUI.ListStepKey();
        if (dir == 0)
            return;

        var selection = View.Selection;

        // A loose ESD's row is its container (which also selects its one ESD); a binder's row is selected with no ESD
        var at = Rows.FindIndex(r => r.File != null
            ? r.File == selection.SelectedFile
            : r.Container == selection.SelectedContainer && (!r.Container.IsBinder || selection.SelectedFile == null));

        var (container, file) = Rows[Math.Clamp(at + dir, 0, Rows.Count - 1)];

        if (file != null)
            selection.SelectFile(file);
        else
        {
            selection.SelectContainer(container);

            // Up from a binder's ESD to the binder itself: SelectContainer keeps the ESD (same container), so drop it
            if (container.IsBinder)
                selection.SelectFile(null);
        }

        ScrollToSelection = true;
    }

    /// <summary>What the name popup is for</summary>
    private enum NameMode { DuplicateEsd, RenameEsd, NewEsd, DuplicateContainer, NewBinder }

    // The name popup: what it's for, the file or container it acts on, and the names typed
    private NameMode Mode;
    private EsdFileWrapper NameFile;
    private EsdContainer NameContainer;
    private string NameText = "";
    private string NameText2 = "";
    private bool OpenNamePopup;

    private void AskName(NameMode mode, EsdFileWrapper file, EsdContainer container, string suggestion, string suggestion2 = "")
    {
        Mode = mode;
        NameFile = file;
        NameContainer = container;
        NameText = suggestion;
        NameText2 = suggestion2;
        OpenNamePopup = true;
    }

    /// <summary>An ESD's right-click menu (in a binder): duplicate, rename, delete; all undoable, written into the binder on save</summary>
    private void FileMenu(EsdFileWrapper file)
    {
        var commands = View.Commands;
        var names = EsdEditCommands.FileNames(file.Container);

        if (ImGui.MenuItem(LOC.Get("ESD_File_Duplicate"), "", false, file.Esd != null))
            AskName(NameMode.DuplicateEsd, file, file.Container, EsdBinderEntries.SuggestName(file.Name, names));
        GUI.Tooltip(LOC.Get("ESD_File_Duplicate_TT"));

        if (ImGui.MenuItem(LOC.Get("ESD_File_Rename"), "", false, file.Esd != null))
            AskName(NameMode.RenameEsd, file, file.Container, file.Name);
        GUI.Tooltip(LOC.Get("ESD_File_Rename_TT"));

        var refusal = EsdEditCommands.DeleteFileRefusal(file);
        if (ImGui.MenuItem(LOC.Get("ESD_File_Delete"), "", false, refusal == null))
            commands.DeleteFile(file);
        GUI.Tooltip(LOC.Get(refusal ?? "ESD_File_Delete_TT"));

        ImGui.Separator();
        ContainerMenu(file.Container);
    }

    /// <summary>A binder's or loose ESD's right-click menu: new ESD (binders), duplicate, new binder like this, delete</summary>
    private void ContainerMenu(EsdContainer container)
    {
        var commands = View.Commands;

        if (container.IsBinder)
        {
            if (ImGui.MenuItem(LOC.Get("ESD_File_New_Esd"), "", false, container.EnsureLoaded()))
            {
                var first = container.Files.FirstOrDefault()?.Name ?? "t000000000";
                AskName(NameMode.NewEsd, null, container, EsdBinderEntries.SuggestName(first, EsdEditCommands.FileNames(container)));
            }
            GUI.Tooltip(LOC.Get("ESD_File_New_Esd_TT"));
        }

        if (ImGui.MenuItem(LOC.Get(container.IsBinder ? "ESD_File_Duplicate_Binder" : "ESD_File_Duplicate_Loose")))
            AskName(NameMode.DuplicateContainer, null, container, commands.SuggestContainerStem(container));
        GUI.Tooltip(LOC.Get(container.IsBinder ? "ESD_File_Duplicate_Binder_TT" : "ESD_File_Duplicate_Loose_TT"));

        if (container.IsBinder)
        {
            if (ImGui.MenuItem(LOC.Get("ESD_File_New_Binder")))
            {
                var stem = commands.SuggestContainerStem(container);
                var esd = container.Kind == EsdScriptKind.Talk && System.Text.RegularExpressions.Regex.Match(stem, @"^m(\d\d)_(\d\d)_(\d\d)_(\d\d)$") is { Success: true } m
                    ? $"t{m.Groups[1].Value}{m.Groups[2].Value}{m.Groups[4].Value}000"
                    : "t000000000";
                AskName(NameMode.NewBinder, null, container, stem, esd);
            }
            GUI.Tooltip(LOC.Get("ESD_File_New_Binder_TT"));
        }

        var refusal = EsdEditCommands.DeleteContainerRefusal(container);
        var reverts = !container.IsNew && container.InGame;
        if (ImGui.MenuItem(LOC.Get(container.IsBinder ? "ESD_File_Delete_Binder" : "ESD_File_Delete_Loose"), "", false, refusal == null))
            commands.DeleteContainer(container);
        GUI.Tooltip(LOC.Get(refusal ?? (container.IsNew ? "ESD_File_Delete_New_TT" : reverts ? "ESD_File_Delete_Revert_TT" : "ESD_File_Delete_Project_TT")));
    }

    private void DrawNamePopup()
    {
        if (OpenNamePopup)
        {
            ImGui.OpenPopup("##esdNamePopup");
            OpenNamePopup = false;
        }

        if (!ImGui.BeginPopup("##esdNamePopup"))
            return;

        var commands = View.Commands;
        var file = NameFile;
        var container = NameContainer;
        if (container == null || (Mode is NameMode.DuplicateEsd or NameMode.RenameEsd && file?.Esd == null))
        {
            ImGui.CloseCurrentPopup();
            ImGui.EndPopup();
            return;
        }

        ImGui.TextDisabled(Mode switch
        {
            NameMode.DuplicateEsd => LOC.Get("ESD_File_Duplicate_Header", file.Name, container.Name),
            NameMode.RenameEsd => LOC.Get("ESD_File_Rename_Header", file.Name, container.Name),
            NameMode.NewEsd => LOC.Get("ESD_File_New_Esd_Header", container.Name),
            NameMode.DuplicateContainer => LOC.Get("ESD_File_Duplicate_Container_Header", container.Name),
            _ => LOC.Get("ESD_File_New_Binder_Header", container.Name)
        });

        ImGui.SetNextItemWidth(260f * DPI.UIScale());
        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();
        ImGui.InputText("##esdNameText", ref NameText, 64);

        // Leaving the field after an edit applies it, unless the click that left it was on Cancel (checked below).
        // A new binder has two names, so it applies with its button only: moving to the second field mustn't apply.
        var committed = Mode != NameMode.NewBinder && GUI.InputCommitted();

        // A new binder also names its first ESD
        if (Mode == NameMode.NewBinder)
        {
            ImGui.TextDisabled(LOC.Get("ESD_File_New_Binder_First"));
            ImGui.SetNextItemWidth(260f * DPI.UIScale());
            ImGui.InputText("##esdNameText2", ref NameText2, 64);
        }

        var name = NameText.Trim();
        var name2 = NameText2.Trim();
        var refusal = Mode switch
        {
            NameMode.DuplicateEsd => EsdEditCommands.DuplicateRefusal(file, name),
            NameMode.RenameEsd => EsdEditCommands.RenameRefusal(file, name),
            NameMode.NewEsd => EsdBinderEntries.NameRefusal(name, EsdEditCommands.FileNames(container), container.Kind == EsdScriptKind.Talk),
            NameMode.DuplicateContainer => commands.NewContainerRefusal(container, name),
            _ => commands.NewContainerRefusal(container, name) ?? EsdBinderEntries.NameRefusal(name2, Array.Empty<string>(), container.Kind == EsdScriptKind.Talk)
        };

        if (refusal != null)
        {
            if (refusal != "ESD_Edit_No_Change")
                GUI.WrappedTextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get(refusal, Mode == NameMode.NewBinder && commands.NewContainerRefusal(container, name) == null ? name2 : name));
        }
        else
        {
            // ESD names (talk IDs) are global: another binder with the same one may win
            var esdName = Mode switch { NameMode.NewBinder => name2, NameMode.DuplicateContainer => null, _ => name };
            if (esdName != null)
            {
                var elsewhere = commands.NameUsedElsewhere(container, esdName);
                if (elsewhere.Count > 0)
                    GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_File_Name_Elsewhere", esdName, string.Join(", ", elsewhere)));
            }
            if (container.Kind == EsdScriptKind.Talk && Mode != NameMode.DuplicateContainer)
                GUI.WrappedText(LOC.Get("ESD_File_Duplicate_Talk_Hint"));
            if (Mode == NameMode.DuplicateContainer && container.IsBinder && container.Kind == EsdScriptKind.Talk)
                GUI.WrappedText(LOC.Get("ESD_File_Duplicate_Binder_Hint"));
        }

        var label = Mode switch
        {
            NameMode.RenameEsd => LOC.Get("ESD_File_Rename"),
            NameMode.NewEsd or NameMode.NewBinder => LOC.Get("ESD_File_Create"),
            _ => LOC.Get("ESD_File_Duplicate_Button")
        };

        ImGui.BeginDisabled(refusal != null);
        var go = ImGui.Button($"{label}##esdNameGo");
        ImGui.EndDisabled();

        ImGui.SameLine();
        var cancel = ImGui.Button($"{LOC.Get("ESD_File_Cancel")}##esdNameCancel");
        var cancelClicked = ImGui.IsItemActive();

        if (cancel)
        {
            ImGui.CloseCurrentPopup();
        }
        else if (go || committed && refusal == null && !cancelClicked)
        {
            switch (Mode)
            {
                case NameMode.DuplicateEsd: commands.DuplicateFile(file, name); break;
                case NameMode.RenameEsd: commands.RenameFile(file, name); break;
                case NameMode.NewEsd: commands.AddBlankFile(container, name); break;
                case NameMode.DuplicateContainer: commands.DuplicateContainer(container, name); break;
                case NameMode.NewBinder: commands.NewBinder(container, name, name2); break;
            }
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private bool Matches(EsdContainer c)
    {
        if (string.IsNullOrEmpty(Filter) || EditorFilters.IsMatch(Filter, c.Name, ExactFilter, () => c.VanillaStatus, Aliases?.ContainerAlias(c) ?? ""))
            return true;

        // An opened binder also matches by its ESDs' names and aliases
        return c.IsLoaded && c.Files.Any(FileMatches);
    }

    private bool FileMatches(EsdFileWrapper f)
    {
        return EditorFilters.IsMatch(Filter, f.Name, ExactFilter, Aliases?.FileAlias(f) ?? "");
    }

    private void DrawContainer(EsdContainer container)
    {
        var selection = View.Selection;

        if (!container.IsBinder)
        {
            var file = container.IsLoaded && container.Files.Count == 1 ? container.Files[0] : null;
            var selected = selection.SelectedContainer == container;

            var coloured = VanillaMarkers.PushColour(container.VanillaStatus);
            var clicked = ImGui.Selectable($"{container.Name}{(container.IsDirty || container.PendingRevert ? "*" : "")}##esdContainer_{container.Path}", selected);
            VanillaMarkers.PopColour(coloured);
            StatusTooltip(container, coloured);

            if (clicked)
                selection.SelectContainer(container);
            Rows.Add((container, null));

            if (ImGui.BeginPopupContextItem($"##esdContainerMenu_{container.Path}"))
            {
                ContainerAliasMenu(container);
                ContainerMenu(container);
                ImGui.EndPopup();
            }

            Scroll(selected);
            AliasText(Aliases?.ContainerAlias(container), MarkersWidth(container, file));
            Markers(container, file);
            return;
        }

        var flags = ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.OpenOnDoubleClick | ImGuiTreeNodeFlags.SpanAvailWidth;
        if (selection.SelectedContainer == container && selection.SelectedFile == null)
            flags |= ImGuiTreeNodeFlags.Selected;

        // Opening the binder that holds a selection made elsewhere (a command, Back)
        if (selection.SelectedContainer == container && ScrollToSelection)
            ImGui.SetNextItemOpen(true);

        var colouredNode = VanillaMarkers.PushColour(container.VanillaStatus);
        var open = ImGui.TreeNodeEx($"{container.Name}{(container.IsDirty || container.PendingRevert ? "*" : "")}##esdContainer_{container.Path}", flags);
        VanillaMarkers.PopColour(colouredNode);
        StatusTooltip(container, colouredNode);

        if (ImGui.IsItemClicked() && !ImGui.IsItemToggledOpen())
            selection.SelectContainer(container);
        Rows.Add((container, null));

        if (ImGui.BeginPopupContextItem($"##esdContainerMenu_{container.Path}"))
        {
            ContainerAliasMenu(container);
            ContainerMenu(container);
            ImGui.EndPopup();
        }

        Scroll(selection.SelectedContainer == container && selection.SelectedFile == null);
        AliasText(Aliases?.ContainerAlias(container), MarkersWidth(container, null));
        Markers(container, null);

        if (!open)
            return;

        if (container.EnsureLoaded())
        {
            if (container.Files.Count == 0)
                ImGui.TextDisabled(LOC.Get("ESD_FileList_Binder_Empty"));

            foreach (var file in container.Files)
            {
                if (!string.IsNullOrEmpty(Filter)
                    && !EditorFilters.IsMatch(Filter, container.Name, ExactFilter, () => container.VanillaStatus, Aliases?.ContainerAlias(container) ?? "")
                    && !FileMatches(file))
                    continue;

                var selected = selection.SelectedFile == file;
                if (ImGui.Selectable($"{file.Name}##esdFile_{container.Path}_{file.EntryName}", selected))
                    selection.SelectFile(file);
                Rows.Add((container, file));

                if (ImGui.BeginPopupContextItem($"##esdFileMenu_{container.Path}_{file.EntryName}"))
                {
                    FileAliasMenu(file);
                    FileMenu(file);
                    ImGui.EndPopup();
                }

                Scroll(selected);
                AliasText(Aliases?.FileAlias(file), GUI.TrailingTextWidth(file.LoadError != null
                    ? Icons.ExclamationTriangle
                    : CFG.Current.EsdEditor.EsdEditor_File_List_Display_Counts
                        ? LOC.Get("ESD_FileList_Machine_Count", file.Esd.StateGroups.Count)
                        : null));

                if (file.LoadError != null)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, Icons.ExclamationTriangle);
                    GUI.Tooltip(file.LoadError);
                }
                else if (CFG.Current.EsdEditor.EsdEditor_File_List_Display_Counts)
                {
                    ImGui.SameLine();
                    ImGui.TextDisabled(LOC.Get("ESD_FileList_Machine_Count", file.Esd.StateGroups.Count));
                }
            }
        }

        ImGui.TreePop();
    }

    /// <summary>
    /// Scrolls to the selected row when asked, centring it only when it's out of view, so stepping with the arrow keys
    /// doesn't move the list until the selection reaches its edge
    /// </summary>
    private void Scroll(bool selected)
    {
        if (selected && ScrollToSelection)
        {
            if (!GUI.IsLastItemFullyInView())
                ImGui.SetScrollHereY();
            ScrollToSelection = false;
        }
    }

    private void Markers(EsdContainer container, EsdFileWrapper file)
    {
        if (container.LoadError != null || file?.LoadError != null)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, Icons.ExclamationTriangle);
            GUI.Tooltip(container.LoadError ?? file.LoadError);
        }
        else if (CFG.Current.EsdEditor.EsdEditor_File_List_Display_Counts)
        {
            if (container.IsLoaded && container.IsBinder)
            {
                ImGui.SameLine();
                ImGui.TextDisabled(LOC.Get("ESD_FileList_Esd_Count", container.Files.Count));
            }
            else if (file?.Esd != null)
            {
                ImGui.SameLine();
                ImGui.TextDisabled(LOC.Get("ESD_FileList_Machine_Count", file.Esd.StateGroups.Count));
            }
        }

        // New and modified / added containers are shown by the label's colour (see StatusTooltip); only a pending
        // revert gets an icon
        if (container.PendingRevert)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, Icons.Undo);
            GUI.Tooltip(LOC.Get("ESD_FileList_Reverting_TT"));
        }
    }

    /// <summary>The tooltip for a coloured container label: new and unsaved, or the shared vanilla status</summary>
    private static void StatusTooltip(EsdContainer container, bool coloured)
    {
        if (!coloured)
            return;

        if (container.IsNew)
            GUI.Tooltip(LOC.Get("ESD_FileList_New_TT"));
        else
            VanillaMarkers.Tooltip(container.VanillaStatus);
    }

    public static string KindName(EsdScriptKind kind) => kind switch
    {
        EsdScriptKind.Talk => LOC.Get("ESD_Kind_Talk"),
        EsdScriptKind.Chr => LOC.Get("ESD_Kind_Chr"),
        EsdScriptKind.Menu => LOC.Get("ESD_Kind_Menu"),
        EsdScriptKind.Event => LOC.Get("ESD_Kind_Event"),
        EsdScriptKind.AI => LOC.Get("ESD_Kind_AI"),
        _ => LOC.Get("ESD_Kind_Other")
    };

    private static string KindTooltip(EsdScriptKind kind) => kind switch
    {
        EsdScriptKind.Talk => LOC.Get("ESD_Kind_Talk_TT"),
        EsdScriptKind.Chr => LOC.Get("ESD_Kind_Chr_TT"),
        EsdScriptKind.Menu => LOC.Get("ESD_Kind_Menu_TT"),
        EsdScriptKind.Event => LOC.Get("ESD_Kind_Event_TT"),
        EsdScriptKind.AI => LOC.Get("ESD_Kind_AI_TT"),
        _ => LOC.Get("ESD_Kind_Other_TT")
    };
}
