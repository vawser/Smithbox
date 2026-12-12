using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System.Diagnostics;
using System.Numerics;
using System.Text;

namespace StudioCore.Editors.ParamEditor;

public class MassEditToolMenu
{
    public MassEdit Parent;

    public bool InitialScriptLoad = false;

    public List<MassEditTemplate> ScriptList = new List<MassEditTemplate>();
    public MassEditTemplate CurrentTemplate;

    public string NewScriptName = "";
    public string NewScriptContents = "";
    public bool IsScriptCommon = true;

    public bool DisplayQuickCommandSection = true;
    public bool DisplayTemplateSection = true;

    public int CurrentQuickCommandPage = 0;
    public int QuickCommandPageCount = 1;

    public MassEditToolMenu(MassEdit parent)
    {
        Parent = parent;

        Parent.State.QuickCommands = CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands;
        UpdateQuickCommandPagination();
    }

    public void Display()
    {
        MassEditScriptSetup();

        // Tabs
        if (ImGui.BeginTabBar("massEditTabs"))
        {
            // Command Palette
            if (ImGui.BeginTabItem($"{LOC.Get("PARAM_MassEdit_Tab_Command_Palette")}##commandPaletteTab"))
            {
                DisplayCommandPalette();

                ImGui.EndTabItem();
            }

            // Templates
            if (ImGui.BeginTabItem($"{LOC.Get("PARAM_MassEdit_Tab_Templates")}##templatesTab"))
            {
                DisplayTemplateMenu();

                ImGui.EndTabItem();
            }

            // Structured
            if (ImGui.BeginTabItem($"{LOC.Get("PARAM_MassEdit_Tab_Structured")}##structuredTab"))
            {
                Parent.Structured.Display();

                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("PARAM_MassEdit_Tab_Structured_TT"));

            ImGui.EndTabBar();
        }
    }

    private void DisplayCommandPalette()
    {
        // Header
        GUI.WrappedText(LOC.Get("PARAM_MassEdit_Command_Palette_TT"));

        // Input
        GUI.Spacer();
        MassEditUtils.MassEditHeader(Parent,
            LOC.Get("PARAM_MassEdit_Header_Input"),
            LOC.Get("PARAM_MassEdit_Header_Input_TT"));

        GUI.MultilineTextInput("massEditInput", ref Parent.State.CurrentMenuInput);

        GUI.MultiButtonInput("massEditActions",
            "massEditApply",
            LOC.Get("PARAM_MassEdit_Action_Apply_Script"),
            LOC.Get("PARAM_MassEdit_Action_Apply_Script_TT"),
            ApplyMassEditAction,

            "massEditPreview",
            LOC.Get("PARAM_MassEdit_Action_Preview_Script"),
            LOC.Get("PARAM_MassEdit_Action_Preview_Script_TT"),
            () => Parent.PreviewMassEdit(Parent.State.CurrentMenuInput),

            "massEditClear",
            LOC.Get("PARAM_MassEdit_Action_Clear_Script"),
            LOC.Get("PARAM_MassEdit_Action_Clear_Script_TT"),
            ClearMassEditInputAction,

            "addQuickCommand",
            LOC.Get("PARAM_MassEdit_Action_Add_Quick_Command"),
            LOC.Get("PARAM_MassEdit_Action_Add_Quick_Command_TT"),
            AddQuickCommand);

        // Quick Commands
        GUI.Spacer();
        GUI.ConditionalHeader(
            LOC.Get("PARAM_MassEdit_Header_Quick_Commands"),
            LOC.Get("PARAM_MassEdit_Header_Quick_Commands_TT"),
            ref DisplayQuickCommandSection);

        if (DisplayQuickCommandSection)
        {
            DisplayQuickCommands();
        }

        // Templates
        GUI.Spacer();
        GUI.ConditionalHeader(
            LOC.Get("PARAM_MassEdit_Header_Templates"),
            LOC.Get("PARAM_MassEdit_Header_Templates_TT"),
            ref DisplayTemplateSection);

        if (DisplayTemplateSection)
        {
            MassEditUtils.TemplateComboBox("massEditScripts", ref CurrentTemplate, ScriptList);

            GUI.MultiButtonInput("massEditScriptActions",
                "massEditScriptLoad",
                LOC.Get("PARAM_MassEdit_Action_Load_Script"),
                LOC.Get("PARAM_MassEdit_Action_Load_Script_TT"),
                LoadMassEditTemplate);
        }

        // Output
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_MassEdit_Header_Output"),
            LOC.Get("PARAM_MassEdit_Header_Output_Command_Palette"));

        GUI.WrappedText($"{Parent.State.MassEditResult}");
    }

    public void ApplyMassEditAction()
    {
        Parent.ExecuteMassEdit(
            Parent.State.CurrentMenuInput,
            Parent.CurrentView.GetPrimaryBank(),
            Parent.CurrentView.Selection);
    }

    public void ClearMassEditInputAction()
    {
        Parent.State.CurrentMenuInput = "";
    }

    public void AddQuickCommand()
    {
        Parent.State.QuickCommands.Add(Parent.State.CurrentMenuInput);

        CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands = Parent.State.QuickCommands;
        CFG.TrySave();

        UpdateQuickCommandPagination();
    }

    public void UpdateQuickCommandPagination()
    {
        var commandCount = Parent.State.QuickCommands.Count;

        var pageCount = (commandCount + CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands_PageCount - 1) / CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands_PageCount;
        if (pageCount < 1)
            pageCount = 1;

        QuickCommandPageCount = pageCount;
    }

    private string QuickCommandFilter = "";

    private void DisplayQuickCommands()
    {
        if (Parent.State.QuickCommands.Count == 0)
            return;

        // Command Filter
        ImGui.PushItemWidth(150 * DPI.UIScale());
        ImGui.InputText("##commandFilter", ref QuickCommandFilter, 255);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            UpdateQuickCommandPagination();
        }

        ImGui.SameLine();

        // Page Count Input
        ImGui.PushItemWidth(100 * DPI.UIScale());
        ImGui.InputInt("##pageCount", ref CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands_PageCount);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            UpdateQuickCommandPagination();
        }
        GUI.Tooltip(LOC.Get("PARAM_MassEdit_Page_Count_TT"));

        ImGui.SameLine();

        // Page Back
        if (CurrentQuickCommandPage > 0)
        {
            if (ImGui.Button($"{Icons.ChevronLeft}##pageBack", DPI.IconButtonSize))
            {
                CurrentQuickCommandPage--;
            }
        }
        else
        {
            ImGui.BeginDisabled();
            if (ImGui.Button($"{Icons.ChevronLeft}##pageBack", DPI.IconButtonSize))
            {
            }
            ImGui.EndDisabled();
        }

        ImGui.SameLine();

        // Page Forward
        if (QuickCommandPageCount > 0 && CurrentQuickCommandPage < QuickCommandPageCount - 1)
        {
            if (ImGui.Button($"{Icons.ChevronRight}##pageForward", DPI.IconButtonSize))
            {
                CurrentQuickCommandPage++;
            }
        }
        else
        {
            ImGui.BeginDisabled();
            if (ImGui.Button($"{Icons.ChevronRight}##pageForward", DPI.IconButtonSize))
            {
            }
            ImGui.EndDisabled();
        }

        ImGui.SameLine();

        // Current Page Hint
        GUI.WrappedText(LOC.Get("PARAM_MassEdit_Current_Page", CurrentQuickCommandPage));

        var pageIndex = CurrentQuickCommandPage;

        for (int k = 0; k < CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands_PageCount; k++)
        {
            var index = (CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands_PageCount * pageIndex) + k;

            if (Parent.State.QuickCommands.Count > index)
            {
                var commandName = Parent.State.QuickCommands.ElementAt(index);
                if (commandName.Contains(";"))
                {
                    commandName = commandName.Split(";")[0];
                }

                if (!EditorFilters.IsMatch(QuickCommandFilter, commandName, false))
                    continue;

                if (ImGui.Button($"{Icons.Minus}##removeCommand{pageIndex}{index}", DPI.IconButtonSize))
                {
                    Parent.State.CommandToRemove = Parent.State.QuickCommands.ElementAt(index);
                }

                ImGui.SameLine();

                if (ImGui.Button($"{commandName}##command{pageIndex}{index}", new Vector2(0, 20) * DPI.UIScale()))
                {
                    Parent.ExecuteMassEdit(
                        Parent.State.QuickCommands.ElementAt(index),
                        Parent.CurrentView.GetPrimaryBank(),
                        Parent.CurrentView.Selection);
                }
            }
        }

        if (Parent.State.CommandToRemove != null)
        {
            Parent.State.QuickCommands.Remove(Parent.State.CommandToRemove);
            Parent.State.CommandToRemove = null;

            CFG.Current.ParamEditor.ParamEditor_MassEdit_QuickCommands = Parent.State.QuickCommands;
            CFG.TrySave();

            UpdateQuickCommandPagination();
        }
    }

    private void DisplayTemplateMenu()
    {
        // Header
        GUI.WrappedText(LOC.Get("PARAM_MassEdit_Template_Hint"));

        // Templates
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_MassEdit_Template_Header_Existing"),
            LOC.Get("PARAM_MassEdit_Template_Header_Existing_TT"));

        MassEditUtils.TemplateComboBox("massEditScripts", ref CurrentTemplate, ScriptList);

        GUI.MultiButtonInput("massEditScriptActions",
            "massEditScriptEdit", 
            LOC.Get("PARAM_MassEdit_Action_Edit_Template_Script"),
            LOC.Get("PARAM_MassEdit_Action_Edit_Template_Script_TT"),
            EditMassEditTemplate,

            "massEditScriptReload",
            LOC.Get("PARAM_MassEdit_Action_Update_Template_List"),
            LOC.Get("PARAM_MassEdit_Action_Update_Template_List_TT"),
            ReloadScripts,

            "massEditOpenFolder",
            LOC.Get("PARAM_MassEdit_Action_Open_Template_Folder"),
            LOC.Get("PARAM_MassEdit_Action_Open_Template_Folder_TT"),
            OpenTemplateFolder);

        // Template Contents
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_MassEdit_Header_Template_Contents"),
            LOC.Get("PARAM_MassEdit_Header_Template_Contents_TT"));

        GUI.MultilineTextInput("massEditContents", ref NewScriptContents);

        GUI.MultiButtonInput("massEditContentsActions",
            "massEditScriptSave", 
            LOC.Get("PARAM_MassEdit_Action_Save_Script"),
            LOC.Get("PARAM_MassEdit_Action_Save_Script_TT"),
            SaveMassEditScript,

            "massEditScriptClear", 
            LOC.Get("PARAM_MassEdit_Action_Clear_Script"),
            LOC.Get("PARAM_MassEdit_Action_Clear_Script_TT"),
            ClearMassEditContentsAction);

        // New Template
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_MassEdit_Header_New_Template"),
            LOC.Get("PARAM_MassEdit_Header_New_Template_TT"));

        GUI.SinglelineTextInput("newTemplateName", ref NewScriptName, LOC.Get("PARAM_MassEdit_Input_New_Template"));
        GUI.Tooltip(LOC.Get("PARAM_MassEdit_Input_New_Template_TT"));

        GUI.MultiButtonInput("massEditTemplateActions",
            "massEditScriptSave",
            LOC.Get("PARAM_MassEdit_Action_Save_Script"),
            LOC.Get("PARAM_MassEdit_Action_Save_Script_TT"), 
            SaveMassEditScript);
    }

    public void LoadMassEditTemplate()
    {
        if (CurrentTemplate != null)
        {
            Parent.State.CurrentMenuInput = GenerateMassedit(CurrentTemplate);
        }
    }

    public void EditMassEditTemplate()
    {
        NewScriptName = CurrentTemplate.name;
        NewScriptContents = GenerateMassedit(CurrentTemplate);
    }

    public void ClearMassEditContentsAction()
    {
        NewScriptName = "";
        NewScriptContents = "";
    }

    public void OpenTemplateFolder()
    {
        var projectScriptDir = Path.Combine(Parent.Editor.Project.Descriptor.ProjectPath, ".smithbox", "Assets", "Scripts");

        StudioCore.Platforms.PlatformServices.Current.OpenFolder(projectScriptDir);
    }

    private void MassEditScriptSetup()
    {
        if (!InitialScriptLoad)
        {
            ReloadScripts();

            InitialScriptLoad = true;
        }

        if (ScriptList.Count > 0)
        {
            if (CurrentTemplate == null)
            {
                CurrentTemplate = ScriptList[0];
            }
        }
    }

    public void SaveMassEditScript()
    {
        if (NewScriptName == "")
        {
            Smithbox.LogError(this, LOC.Get("PARAM_MassEdit_Log_Template_Name_Empty"));
            return;
        }

        // The name becomes the file name: a path in it (C:\x, ..\x) would write outside the scripts folder
        if (!FilePathUtils.IsSafeFileName(NewScriptName))
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Invalid_File_Name", NewScriptName));
            return;
        }

        var scriptPath = Path.Combine(Parent.Editor.Project.Descriptor.ProjectPath, ".smithbox", "Assets", "Scripts", $"{NewScriptName}.txt");

        // Check both so the name is unique everywhere
        if (!File.Exists(scriptPath))
        {
            var filename = Path.GetFileNameWithoutExtension(scriptPath);

            try
            {
                // UTF-8 (ASCII turned any non-English text in the script, such as row names, into '?'), through a
                // temp file, and the stream is never left open if the write fails
                ConfigFiles.Write(scriptPath, NewScriptContents);

                Smithbox.Log(this, LOC.Get("PARAM_MassEdit_Log_Saved_Template", filename, scriptPath));
            }
            catch (Exception ex)
            {
                Smithbox.LogError(this, LOC.Get("PARAM_MassEdit_Log_Failed_Save_Template", filename, scriptPath), ex);
            }
        }
        else
        {
            Smithbox.LogError(this, LOC.Get("PARAM_MassEdit_Log_Template_Name_Exists", NewScriptName));
        }

        ReloadScripts();
    }


    public void ReloadScripts()
    {
        var cdir = Path.Join("Assets", "Scripts", "Common");
        var dir = Path.Join("Assets", "Scripts", ProjectUtils.GetGameDirectory(Parent.Project));

        ScriptList = new List<MassEditTemplate>();

        LoadScriptsFromDir(cdir);
        LoadScriptsFromDir(dir);

        var projectScriptDir = Path.Combine(Parent.Project.Descriptor.ProjectPath, ".smithbox", "Assets", "Scripts");

        if (Directory.Exists(projectScriptDir))
        {
            LoadScriptsFromDir(projectScriptDir, true);
        }
        else
        {
            Directory.CreateDirectory(projectScriptDir);
        }
    }

    private void LoadScriptsFromDir(string dir, bool isProjectScript = false)
    {
        try
        {
            if (Directory.Exists(dir))
            {
                ScriptList.AddRange(Directory.GetFiles(dir).Select(x =>
                {
                    var name = x;
                    try
                    {
                        name = Path.GetFileNameWithoutExtension(x);
                        if (isProjectScript)
                            name = $"Project: {name}";

                        return new MassEditTemplate(x, name);
                    }
                    catch (Exception e)
                    {
                        Smithbox.LogError(this, LOC.Get("PARAM_MassEdit_Log_Failed_Template_Load", name), e);
                        return null;
                    }
                }));
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PARAM_MassEdit_Log_Missing_Template_Dir", dir), e);
        }
    }

    public string GenerateMassedit(MassEditTemplate template)
    {
        var addedCommands = template.preamble.Count == 0 ? "" : "\n" + "clear;\nclearvars;\n";
        return string.Join('\n', template.preamble) + addedCommands +
               string.Join('\n', template.args.Select(x => $@"newvar {x[0]}:{x[1]};")) + '\n' +
               string.Join('\n', template.text.Skip(template.args.Count + template.preamble.Count));
    }
}
