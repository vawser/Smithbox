using Andre.Formats;
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System;
using System.Linq;

namespace StudioCore.Editors.ParamEditor;

public class ParamShortcuts
{
    private ParamEditorScreen Editor;
    public ProjectEntry Project;

    public ParamShortcuts(ParamEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;
    }

    public void Shortcuts()
    {
        var activeView = Editor.ViewHandler.ActiveView;

        if (!FocusManager.IsInParamEditor())
            return;

        if (InputManager.IsPressed(KeybindID.Toggle_Tools_Menu))
        {
            CFG.Current.Interface.Interface_ParamEditor_ToolWindow = !CFG.Current.Interface.Interface_ParamEditor_ToolWindow;
        }

        // Row shortcuts only apply while the row list is shown. With a stay param open, the normal param's
        // selection is kept but hidden, so acting on it would change rows the user can't see.
        var rowsShown = activeView.Selection.ActiveStayParam == null;
        // Nor from the Tools window: keys pressed there shouldn't act on the row list.
        var rowShortcuts = rowsShown && FocusManager.Focus is not EditorFocusContext.ParamEditor_Tools;

        if (AllowContextualShortcuts(activeView))
        {
            // Save
            if (InputManager.IsPressed(KeybindID.Save))
            {
                Editor.Save();
            }

            // Undo (the repeat variant keeps undoing while held, as in the other editors)
            if (InputManager.IsPressed(KeybindID.Undo) || InputManager.IsPressedOrRepeated(KeybindID.Undo_Repeat))
            {
                Editor.Undo();
            }

            // Redo
            if (InputManager.IsPressed(KeybindID.Redo) || InputManager.IsPressedOrRepeated(KeybindID.Redo_Repeat))
            {
                Editor.Redo();
            }

            // Select All
            if (rowShortcuts && InputManager.IsPressed(KeybindID.SelectAll))
            {
                if (activeView.Selection.ActiveParamExists())
                {
                    activeView.ParamRowWindow.SelectAll();
                }
            }

            // Copy
            if (rowShortcuts && InputManager.IsPressed(KeybindID.Copy))
            {
                if (activeView.Selection.RowSelectionExists())
                {
                    Editor.Clipboard.CopySelectionToClipboard(activeView);
                }
            }

            // Paste
            if (rowShortcuts && InputManager.IsPressed(KeybindID.Paste))
            {
                // Opens even when the rows came from another param: the popup explains where they'll go
                // (matching the Edit menu and right-click Paste)
                if (Project.Handler.ParamData.PrimaryBank.ClipboardRows.Count > 0)
                {
                    Editor.PasteMenu.Open();
                }
            }

            // Duplicate
            if (rowShortcuts && InputManager.IsPressed(KeybindID.Duplicate))
            {
                if (activeView.Selection.RowSelectionExists())
                {
                    if (FocusManager.Focus is not EditorFocusContext.ParamEditor_TableList)
                    {
                        ParamRowDuplicate.ApplyDuplicate(activeView);
                    }
                }
            }

            // Delete
            if (rowShortcuts && InputManager.IsPressed(KeybindID.Delete))
            {
                if (activeView.Selection.RowSelectionExists())
                {
                    if (FocusManager.Focus is not EditorFocusContext.ParamEditor_TableList)
                    {
                        ParamRowDelete.ApplyDelete(activeView);
                    }
                }
            }

            // Jump
            if (rowShortcuts && InputManager.IsPressed(KeybindID.Jump))
            {
                if (activeView.Selection.RowSelectionExists())
                {
                    activeView.JumpToSelectedRow = true;
                }
            }

            // Find
            if (InputManager.IsPressed(KeybindID.Find))
            {
                Editor.FindMenu.Open();
            }
        }

        // Sort Rows
        if (InputManager.IsPressed(KeybindID.ParamEditor_RowList_Sort_Rows))
        {
            Editor.ViewHandler.ActiveView.ToolMenu.SortTool.SortRows();
        }

        // Apply Mass Edit
        if (InputManager.IsPressed(KeybindID.ParamEditor_Apply_Mass_Edit))
        {
            activeView.MassEdit.ApplyMassEdit(activeView.MassEdit.State.CurrentMassEditInput);
        }

        // Open Mass Edit Menu
        if (InputManager.IsPressed(KeybindID.ParamEditor_View_Mass_Edit))
        {
            EditorCommandQueue.AddCommand(@"param/menu/massEditRegex");
        }

        // Import CSV
        if (!ImGui.IsAnyItemActive() && activeView.Selection.ActiveParamExists())
        {
            if (InputManager.IsPressed(KeybindID.ParamEditor_Import_CSV))
            {
                EditorCommandQueue.AddCommand(@"param/menu/massEditCSVImport");
            }

            if (InputManager.IsPressed(KeybindID.ParamEditor_Export_CSV))
            {
                EditorCommandQueue.AddCommand($@"param/menu/massEditCSVExport/{ParamUpgradeRowGetType.AllRows}");
            }

            if (activeView.Selection.RowSelectionExists())
            {
                if (InputManager.IsPressed(KeybindID.ParamEditor_Export_CSV_Names))
                {
                    EditorCommandQueue.AddCommand($@"param/menu/massEditSingleCSVExport/Name/2");
                }

                if (InputManager.IsPressed(KeybindID.ParamEditor_Export_CSV_Param))
                {
                    EditorCommandQueue.AddCommand(@"param/menu/massEditCSVExport/0");
                }

                if (InputManager.IsPressed(KeybindID.ParamEditor_Export_CSV_All_Rows))
                {
                    EditorCommandQueue.AddCommand($@"param/menu/massEditCSVExport/AllRows");
                }

                if (InputManager.IsPressed(KeybindID.ParamEditor_Export_CSV_Modified_Rows))
                {
                    EditorCommandQueue.AddCommand($@"param/menu/massEditCSVExport/ModifiedRows");
                }

                if (InputManager.IsPressed(KeybindID.ParamEditor_Export_CSV_Selected_Rows))
                {
                    EditorCommandQueue.AddCommand($@"param/menu/massEditCSVExport/SelectedRows");
                }
            }
        }

        // Reload All Params
        if (InputManager.IsPressed(KeybindID.ParamEditor_Reload_All_Params))
        {
            Editor.ViewHandler.ActiveView.ToolMenu.ParamReloader.ReloadAllParams();
        }

        // Reload Current Param
        if (InputManager.IsPressed(KeybindID.ParamEditor_Reload_Selected_Param))
        {
            if (activeView.Selection.GetActiveParam() != null)
            {
                Editor.ViewHandler.ActiveView.ToolMenu.ParamReloader.ReloadMemoryParam(
                    activeView.GetPrimaryBank(),
                    activeView.Selection.GetActiveParam());
            }
        }
    }
    public bool AllowContextualShortcuts(ParamEditorView curView)
    {
        if (ImGui.IsAnyItemActive())
        {
            return false;
        }

        if (curView.MassEdit.State.DisplayMassEditPopup)
        {
            return false;
        }

        if (curView._isSearchBarActive)
        {
            return false;
        }

        if (Editor.StatisticsMenu._isStatisticPopupOpen)
        {
            return false;
        }

        if (Editor.PasteMenu.DisplayPasteMenu)
        {
            return false;
        }

        return true;
    }
}
