using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.ParamEditor;
using StudioCore.Interface;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Preferences;

public class SystemPrefs
{
    public static Type GetPrefType()
    {
        return typeof(SystemPrefs);
    }

    #region General
    public static PreferenceItem System_Program_Language()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.System,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.General,

            Title = "PREF_Program_Language",
            Description = "PREF_Program_Language_TT",

            Draw = () => {
                var curLanguage = LOC.CurrentLanguage();

                if (curLanguage != null)
                {
                    var previewName = LOC.Get(curLanguage.Key);

                    DPI.ApplyInputWidth();
                    if (ImGui.BeginCombo("##inputValue", previewName))
                    {
                        foreach (var entry in LOC.LanguageList)
                        {
                            var displayName = LOC.Get(entry.Key);

                            if (ImGui.Selectable(displayName))
                            {
                                Startup.Current.Program_Language = entry.Name;
                                LocalizedAssets.OnLanguageChanged(); // Refresh the localization and caches
                                SyncAnnotationLanguages(entry.Name);
                            }
                        }
                        ImGui.EndCombo();
                    }
                }
            }
        };
    }

    /// <summary>
    /// When the user picks a program language in the preferences, also select the matching annotation
    /// language for PARAM/TAE and GPARAM when that language is registered. Users can still override
    /// each annotation language independently in its editor's preferences.
    /// </summary>
    private static void SyncAnnotationLanguages(string programLanguage)
    {
        if (string.IsNullOrWhiteSpace(programLanguage))
            return;

        var handler = Smithbox.Orchestrator?.SelectedProject?.Handler;
        if (handler == null)
            return;

        var changed = false;

        var paramLanguages = handler.ParamData?.ParamAnnotationLanguages?.Languages;
        if (paramLanguages != null &&
            paramLanguages.Any(e => string.Equals(e.Name, programLanguage, StringComparison.OrdinalIgnoreCase)) &&
            !string.Equals(CFG.Current.ParamEditor.ParamEditor_Annotation_Language, programLanguage, StringComparison.OrdinalIgnoreCase))
        {
            CFG.Current.ParamEditor.ParamEditor_Annotation_Language = programLanguage;
            changed = true;
        }

        var gparamLanguages = handler.GparamData?.GparamAnnotationLanguages?.Languages;
        if (gparamLanguages != null &&
            gparamLanguages.Any(e => string.Equals(e.Name, programLanguage, StringComparison.OrdinalIgnoreCase)) &&
            !string.Equals(CFG.Current.GparamEditor.GparamEditor_Annotation_Language, programLanguage, StringComparison.OrdinalIgnoreCase))
        {
            CFG.Current.GparamEditor.GparamEditor_Annotation_Language = programLanguage;
            changed = true;
        }

        if (changed)
            LocalizedAssets.OnAnnotationLanguageChanged();
    }

    public static PreferenceItem System_Ignore_Read_Asserts()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_System_Ignore_Read_Asserts",
            Description = "PREF_System_Ignore_Read_Asserts_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.System_Ignore_Read_Asserts);
                if(ImGui.IsItemDeactivatedAfterEdit())
                {
                    BinaryReaderEx.IgnoreAsserts = CFG.Current.Program.System_Ignore_Read_Asserts;
                }
            }
        };
    }

    public static PreferenceItem System_Apply_DCX_Heuristic()
    {
        return new PreferenceItem
        {
            OrderID = 4,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_System_Apply_DCX_Heuristic",
            Description = "PREF_System_Apply_DCX_Heuristic_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.System_Apply_DCX_Heuristic);
            }
        };
    }

    #endregion

    #region Loggers
    public static PreferenceItem Logger_Enable_Action_Log()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Enable_Action_Log",
            Description = "PREF_Logger_Enable_Action_Log_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Logger_Enable_Action_Log);
            }
        };
    }

    public static PreferenceItem Logger_Action_Fade_Time()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.System,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Action_Fade_Time",
            Description = "PREF_Logger_Action_Fade_Time_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputInt("##inputValue", ref CFG.Current.Program.Logger_Action_Fade_Time);
            }
        };
    }

    public static PreferenceItem Logger_Enable_Warning_Log()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Enable_Warning_Log",
            Description = "PREF_Logger_Enable_Warning_Log_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Logger_Enable_Warning_Log);
            }
        };
    }

    public static PreferenceItem Logger_Warning_Fade_Time()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.System,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Warning_Fade_Time",
            Description = "PREF_Logger_Warning_Fade_Time_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputInt("##inputValue", ref CFG.Current.Program.Logger_Warning_Fade_Time);
            }
        };
    }

    public static PreferenceItem Logger_Enable_Color_Fade()
    {
        return new PreferenceItem()
        {
            OrderID = 4,
            Category = PreferenceCategory.System,
            Spacer = true,
            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Enable_Color_Fade",
            Description = "PREF_Logger_Enable_Color_Fade_TT",
            Draw = () =>
            {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Logger_Enable_Color_Fade);
            }
        };
    }

    public static PreferenceItem Logger_Enable_Log_Popups()
    {
        return new PreferenceItem
        {
            OrderID = 5,
            Category = PreferenceCategory.System,
            Spacer = true,
            
            Section = SectionCategory.Loggers,
            
            Title = "PREF_Logger_Enable_Log_Popups",
            Description = "PREF_Logger_Enable_Log_Popups_TT",
            
            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Logger_Enable_Log_Popups);
            }
        };
    }
    public static PreferenceItem Logger_Enable_Scope_Logging()
    {
        return new PreferenceItem
        {
            OrderID = 6,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Enable_Scope_Logging",
            Description = "PREF_Logger_Enable_Scope_Logging_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Logger_Enable_Scope_Logging);
            }
        };
    }
    public static PreferenceItem Logger_Hide_File_Dictionary_Warnings()
    {
        return new PreferenceItem
        {
            OrderID = 7,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Hide_File_Dictionary_Warnings",
            Description = "PREF_Logger_Hide_File_Dictionary_Warnings_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Logger_Hide_File_Dictionary_Warnings);
            }
        };
    }
    public static PreferenceItem Logger_Enable_Project_Load_Log()
    {
        return new PreferenceItem
        {
            OrderID = 8,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.Loggers,

            Title = "PREF_Logger_Enable_Project_Load_Log",
            Description = "PREF_Logger_Enable_Project_Load_Log_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Logger_Enable_Project_Load_Log);
            }
        };
    }

    #endregion

    #region Developer
    public static PreferenceItem Developer_Enable_Tools()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.Developer,

            Title = "PREF_Developer_Enable_Tools",
            Description = "PREF_Developer_Enable_Tools_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Developer.Developer_Enable_Tools);
            }
        };
    }

    public static PreferenceItem Developer_Smithbox_Build_Folder()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.System,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Developer,

            Title = "PREF_Developer_Smithbox_Build_Folder",
            Description = "PREF_Developer_Smithbox_Build_Folder_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Developer.Developer_Smithbox_Build_Folder, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("DIALOG_Select")}##smithboxBuildDirSelect", DPI.SelectorButtonSize))
                {
                    var smithboxBuildDir = "";
                    var result = PlatformUtils.Instance.OpenFolderDialog(
                        LOC.Get("DIALOG_Select_Directory"), out smithboxBuildDir);

                    if (result)
                    {
                        CFG.Current.Developer.Developer_Smithbox_Build_Folder = smithboxBuildDir;
                    }
                }
            }
        };
    }

    #endregion

    #region MCP Server
    public static PreferenceItem Mcp_Enable_Server()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.McpServer,

            Title = "PREF_Mcp_Enable_Server",
            Description = "PREF_Mcp_Enable_Server_TT",

            Draw = () => {
                if (ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Mcp_Enable_Server))
                {
                    StudioCore.Utilities.MCP.McpServerHost.ApplySettings();
                }
            }
        };
    }

    public static PreferenceItem Mcp_Port()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.McpServer,

            Title = "PREF_Mcp_Port",
            Description = "PREF_Mcp_Port_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputInt("##inputValue", ref CFG.Current.Program.Mcp_Port, 0, 0);

                // Applied when the field is left, so the server doesn't restart on every digit
                if (GUI.InputCommitted())
                {
                    CFG.Current.Program.Mcp_Port = Math.Clamp(CFG.Current.Program.Mcp_Port, 1, 65535);
                    StudioCore.Utilities.MCP.McpServerHost.ApplySettings();
                }
            }
        };
    }

    public static PreferenceItem Mcp_Allow_Edits()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.McpServer,

            Title = "PREF_Mcp_Allow_Edits",
            Description = "PREF_Mcp_Allow_Edits_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Mcp_Allow_Edits);
            }
        };
    }

    public static PreferenceItem Mcp_Allow_Saving()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.McpServer,

            Title = "PREF_Mcp_Allow_Saving",
            Description = "PREF_Mcp_Allow_Saving_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Mcp_Allow_Saving);
            }
        };
    }

    public static PreferenceItem Mcp_Allow_File_Access()
    {
        return new PreferenceItem
        {
            OrderID = 4,
            Category = PreferenceCategory.System,
            Spacer = true,

            Section = SectionCategory.McpServer,

            Title = "PREF_Mcp_Allow_File_Access",
            Description = "PREF_Mcp_Allow_File_Access_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Program.Mcp_Allow_File_Access);
            }
        };
    }

    public static PreferenceItem Mcp_Tool_Groups()
    {
        return new PreferenceItem
        {
            OrderID = 5,
            Category = PreferenceCategory.System,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.McpServer,

            Title = "PREF_Mcp_Tool_Groups",
            Description = "PREF_Mcp_Tool_Groups_TT",

            Draw = () => {
                if (ImGui.BeginTable("##mcpToolGroups", 2, ImGuiTableFlags.SizingFixedFit))
                {
                    foreach (var group in StudioCore.Utilities.MCP.McpToolGroups.Groups)
                    {
                        ImGui.TableNextRow();

                        ImGui.TableSetColumnIndex(0);
                        ImGui.AlignTextToFramePadding();
                        ImGui.TextUnformatted(LOC.Get(group.LocKey));

                        ImGui.TableSetColumnIndex(1);

                        var mode = StudioCore.Utilities.MCP.McpToolGroups.GetMode(group.Key);

                        DPI.ApplyInputWidth();
                        if (ImGui.BeginCombo($"##mcpGroup_{group.Key}", LOC.Get($"PREF_Mcp_Group_Mode_{mode}")))
                        {
                            foreach (var option in Enum.GetValues<StudioCore.Utilities.MCP.McpToolGroups.Mode>())
                            {
                                if (ImGui.Selectable(LOC.Get($"PREF_Mcp_Group_Mode_{option}"), option == mode))
                                {
                                    StudioCore.Utilities.MCP.McpToolGroups.SetMode(group.Key, option);
                                }
                            }

                            ImGui.EndCombo();
                        }
                    }

                    ImGui.EndTable();
                }
            }
        };
    }

    public static PreferenceItem Mcp_Status()
    {
        return new PreferenceItem
        {
            OrderID = 6,
            Category = PreferenceCategory.System,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.McpServer,

            Title = "PREF_Mcp_Status",
            Description = "PREF_Mcp_Status_TT",

            Draw = () => {
                var url = StudioCore.Utilities.MCP.McpServerHost.Url;

                if (StudioCore.Utilities.MCP.McpServerHost.IsRunning)
                {
                    ImGui.TextWrapped(LOC.Get("PREF_Mcp_Status_Running", url));
                }
                else if (StudioCore.Utilities.MCP.McpServerHost.LastError != null && CFG.Current.Program.Mcp_Enable_Server)
                {
                    ImGui.TextWrapped(StudioCore.Utilities.MCP.McpServerHost.LastError);
                }
                else
                {
                    ImGui.TextWrapped(LOC.Get("PREF_Mcp_Status_Stopped"));
                }

                if (ImGui.Button($"{LOC.Get("PREF_Mcp_Copy_Url")}##mcpCopyUrl"))
                {
                    PlatformUtils.Instance.SetClipboardText(url);
                }

                // For clients that start a command: the stdio shim next to Smithbox, when it's there
                var shim = System.IO.Path.Combine(AppContext.BaseDirectory,
                    OperatingSystem.IsWindows() ? "Smithbox.Mcp.exe" : "Smithbox.Mcp");

                if (System.IO.File.Exists(shim))
                {
                    ImGui.SameLine();

                    if (ImGui.Button($"{LOC.Get("PREF_Mcp_Copy_Stdio_Config")}##mcpCopyStdio"))
                    {
                        var config = "{\n  \"mcpServers\": {\n    \"smithbox\": {\n" +
                            $"      \"command\": {System.Text.Json.JsonSerializer.Serialize(shim)},\n" +
                            $"      \"args\": [\"--port\", \"{CFG.Current.Program.Mcp_Port}\"]\n" +
                            "    }\n  }\n}";

                        PlatformUtils.Instance.SetClipboardText(config);
                    }
                }
            }
        };
    }

    #endregion
}
