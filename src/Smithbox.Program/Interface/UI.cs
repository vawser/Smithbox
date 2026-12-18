using Microsoft.Extensions.Logging;
using StudioCore.Editors.Common;
using StudioCore.Logger;
using StudioCore.Utilities;
using System;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Text.Json;

namespace StudioCore.Application;

/// <summary>
/// This is for all ImGui coloring and presentation adjustments
/// ONLY those elements should be in here, to allow interface themes to be easily handled
/// -- The theme is simply an alternative UI JSON that is loaded in.
/// </summary>
public class UI
{
    ///------------------------------------------------------------
    /// Interface: General Coloring
    ///------------------------------------------------------------
    // Fixed Window
    public Vector4 ImGui_MainBg = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);
    public Vector4 ImGui_ChildBg = new Vector4(0.145f, 0.145f, 0.149f, 1.0f);
    public Vector4 ImGui_PopupBg = new Vector4(0.106f, 0.106f, 0.110f, 1.0f);
    public Vector4 ImGui_Border = new Vector4(0.247f, 0.247f, 0.275f, 1.0f);
    public Vector4 ImGui_TitleBarBg = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);
    public Vector4 ImGui_TitleBarBg_Active = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);
    public Vector4 ImGui_MenuBarBg = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);

    // Moveable Window
    public Vector4 Imgui_Moveable_MainBg = new Vector4(0.0f, 0.0f, 0.0f, 1.0f);
    public Vector4 Imgui_Moveable_ChildBg = new Vector4(0.145f, 0.145f, 0.149f, 1.0f);
    public Vector4 Imgui_Moveable_ChildBgSecondary = new Vector4(0.1f, 0.1f, 0.1f, 1.0f);
    public Vector4 Imgui_Moveable_TitleBg = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);
    public Vector4 Imgui_Moveable_TitleBg_Active = new Vector4(0.25f, 0.25f, 0.25f, 1.0f);
    public Vector4 Imgui_Moveable_Header = new Vector4(0.3f, 0.3f, 0.6f, 0.4f);

    // Scroll
    public Vector4 ImGui_ScrollbarBg = new Vector4(0.243f, 0.243f, 0.249f, 1.0f);
    public Vector4 ImGui_ScrollbarGrab = new Vector4(0.408f, 0.408f, 0.408f, 1.0f);
    public Vector4 ImGui_ScrollbarGrab_Hover = new Vector4(0.635f, 0.635f, 0.635f, 1.0f);
    public Vector4 ImGui_ScrollbarGrab_Active = new Vector4(1.000f, 1.000f, 1.000f, 1.0f);
    public Vector4 ImGui_SliderGrab = new Vector4(0.635f, 0.635f, 0.635f, 1.0f);
    public Vector4 ImGui_SliderGrab_Active = new Vector4(1.000f, 1.000f, 1.000f, 1.0f);

    // Tab
    public Vector4 ImGui_Tab = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);
    public Vector4 ImGui_Tab_Hover = new Vector4(0.110f, 0.592f, 0.918f, 1.0f);
    public Vector4 ImGui_Tab_Active = new Vector4(0.200f, 0.600f, 1.000f, 1.0f);
    public Vector4 ImGui_UnfocusedTab = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);
    public Vector4 ImGui_UnfocusedTab_Active = new Vector4(0.247f, 0.247f, 0.275f, 1.0f);

    // Button
    public Vector4 ImGui_Button = new Vector4(0.176f, 0.176f, 0.188f, 1.0f);
    public Vector4 ImGui_Button_Hovered = new Vector4(0.247f, 0.247f, 0.275f, 1.0f);
    public Vector4 ImGui_ButtonActive = new Vector4(0.200f, 0.600f, 1.000f, 1.0f);

    // Selection
    public Vector4 ImGui_Selection = new Vector4(0.087f, 0.296f, 0.437f, 1.000f);
    public Vector4 ImGui_Selection_Hover = new Vector4(0.247f, 0.247f, 0.275f, 1.0f);
    public Vector4 ImGui_Selection_Active = new Vector4(0.161f, 0.550f, 0.939f, 1.0f);

    // Input 
    public Vector4 ImGui_Input_Background = new Vector4(0.200f, 0.200f, 0.216f, 1.0f);
    public Vector4 ImGui_Input_Background_Hover = new Vector4(0.247f, 0.247f, 0.275f, 1.0f);
    public Vector4 ImGui_Input_Background_Active = new Vector4(0.200f, 0.200f, 0.216f, 1.0f);
    public Vector4 ImGui_Input_CheckMark = new Vector4(1.000f, 1.000f, 1.000f, 1.0f);
    public Vector4 ImGui_Input_Conflict_Background = new Vector4(0.25f, 0.2f, 0.2f, 1.0f);
    public Vector4 ImGui_Input_Vanilla_Background = new Vector4(0.2f, 0.22f, 0.2f, 1.0f);
    public Vector4 ImGui_Input_Default_Background = new Vector4(0.180f, 0.180f, 0.196f, 1.0f);
    public Vector4 ImGui_Input_AuxVanilla_Background = new Vector4(0.2f, 0.2f, 0.35f, 1.0f);
    public Vector4 ImGui_Input_DiffCompare_Background = new Vector4(0.2f, 0.2f, 0.35f, 1.0f);
    public Vector4 ImGui_MultipleInput_Background = new Vector4(0.0f, 0.5f, 0.0f, 0.1f);
    public Vector4 ImGui_ErrorInput_Background = new Vector4(0.8f, 0.2f, 0.2f, 1.0f);

    // Text
    public Vector4 ImGui_Default_Text_Color = new Vector4(0.9f, 0.9f, 0.9f, 1.0f);
    public Vector4 ImGui_Warning_Text_Color = new Vector4(1.0f, 0f, 0f, 1.0f);
    public Vector4 ImGui_Benefit_Text_Color = new Vector4(0.0f, 1.0f, 0.0f, 1.0f);
    public Vector4 ImGui_Invalid_Text_Color = new Vector4(1.0f, 0.3f, 0.3f, 1.0f);

    public Vector4 ImGui_ParamRef_Text = new Vector4(1.0f, 0.5f, 0.5f, 1.0f);
    public Vector4 ImGui_ParamRefMissing_Text = new Vector4(0.0f, 0.0f, 0.0f, 1.0f);
    public Vector4 ImGui_ParamRefInactive_Text = new Vector4(0.7f, 0.7f, 0.7f, 1.0f);
    public Vector4 ImGui_EnumName_Text = new Vector4(1.0f, 1.0f, 0.0f, 1.0f);
    public Vector4 ImGui_EnumValue_Text = new Vector4(1.0f, 0.5f, 0.5f, 1.0f);
    public Vector4 ImGui_FmgLink_Text = new Vector4(1.0f, 1.0f, 0.0f, 1.0f);
    public Vector4 ImGui_FmgRef_Text = new Vector4(1.0f, 0.5f, 0.5f, 1.0f);
    public Vector4 ImGui_FmgRefInactive_Text = new Vector4(0.7f, 0.7f, 0.7f, 1.0f);
    public Vector4 ImGui_IsRef_Text = new Vector4(1.0f, 0.5f, 1.0f, 1.0f);
    public Vector4 ImGui_VirtualRef_Text = new Vector4(1.0f, 0.75f, 1.0f, 1.0f);
    public Vector4 ImGui_Ref_Text = new Vector4(1.0f, 0.75f, 0.75f, 1.0f);
    public Vector4 ImGui_AuxConflict_Text = new Vector4(1, 0.7f, 0.7f, 1);
    public Vector4 ImGui_AuxAdded_Text = new Vector4(0.7f, 0.7f, 1, 1);
    public Vector4 ImGui_PrimaryChanged_Text = new Vector4(0.7f, 1, 0.7f, 1);
    public Vector4 ImGui_ModifiedFilter_Text = new Vector4(1.0f, 0.8f, 0.35f, 1.0f); // AMBER

    // Vanilla comparison, shared by every editor (VanillaMarkers): an item that differs from the game's copy, and
    // one the game doesn't have. Themes saved before these existed take them from the older per-editor colours
    // (MigrateVanillaColours).
    public Vector4 ImGui_Vanilla_Modified_Text = new Vector4(0.7f, 1, 0.7f, 1);
    public Vector4 ImGui_Vanilla_Added_Text = new Vector4(0.7f, 0.7f, 1, 1);

    // Code editor syntax colours (CodeEditorWidget). Text no token covers uses the normal text colour.
    public Vector4 ImGui_Code_Keyword = new Vector4(0.337f, 0.612f, 0.839f, 1.0f);
    public Vector4 ImGui_Code_Builtin = new Vector4(0.306f, 0.788f, 0.690f, 1.0f);
    public Vector4 ImGui_Code_Function = new Vector4(0.863f, 0.863f, 0.667f, 1.0f);
    public Vector4 ImGui_Code_Constant = new Vector4(0.773f, 0.525f, 0.753f, 1.0f);
    public Vector4 ImGui_Code_Number = new Vector4(0.710f, 0.808f, 0.659f, 1.0f);
    public Vector4 ImGui_Code_String = new Vector4(0.808f, 0.569f, 0.471f, 1.0f);
    public Vector4 ImGui_Code_Comment = new Vector4(0.416f, 0.600f, 0.333f, 1.0f);
    public Vector4 ImGui_Code_Operator = new Vector4(0.706f, 0.706f, 0.706f, 1.0f);

    // Map Editor vanilla compare: objects that differ from, or aren't in, the vanilla map (as PrimaryChanged / AuxAdded)
    // Superseded by ImGui_Vanilla_Modified_Text / ImGui_Vanilla_Added_Text; kept so saved themes still load.
    public Vector4 ImGui_MapEditor_VanillaModified_Text = new Vector4(0.7f, 1, 0.7f, 1);
    public Vector4 ImGui_MapEditor_VanillaAdded_Text = new Vector4(0.7f, 0.7f, 1, 1);
    public Vector4 ImGui_ParamRow_Text = new Vector4(0.8f, 0.8f, 0.8f, 1.0f);
    public Vector4 ImGui_AliasName_Text = new Vector4(1.0f, 1.0f, 0.0f, 1.0f);
    // Unused since the shared vanilla colours (previewable is now a tooltip note); kept so saved themes still load.
    public Vector4 ImGui_GparamPreviewable_Text = new Vector4(0.45f, 0.85f, 1.0f, 1.0f);

    // Logger
    public Vector4 ImGui_Logger_Information_Color = new Vector4(0.0f, 1.0f, 0.0f, 1.0f);
    public Vector4 ImGui_Logger_Warning_Color = new Vector4(1.0f, 0f, 0f, 1.0f);
    public Vector4 ImGui_Logger_Error_Color = new Vector4(1.0f, 0.5f, 0.5f, 1.0f);

    /// <summary>
    /// Coloring for the border highlight in the Render Group window.
    /// </summary>
    public Vector4 DisplayGroupEditor_Border_Highlight = new Vector4(1.0f, 0.2f, 0.2f, 1.0f);

    /// <summary>
    /// Coloring for the dispgroup active frame in the Render Group window.
    /// </summary>
    public Vector4 DisplayGroupEditor_DisplayActive_Frame = new Vector4(0.4f, 0.06f, 0.06f, 1.0f);

    /// <summary>
    /// Coloring for the dispgroup active checkbox in the Render Group window.
    /// </summary>
    public Vector4 DisplayGroupEditor_DisplayActive_Checkbox = new Vector4(1.0f, 0.2f, 0.2f, 1.0f);

    /// <summary>
    /// Coloring for the drawgroup active frame in the Render Group window.
    /// </summary>
    public Vector4 DisplayGroupEditor_DrawActive_Frame = new Vector4(0.02f, 0.3f, 0.02f, 1.0f);

    /// <summary>
    /// Coloring for the drawgroup active checkbox in the Render Group window.
    /// </summary>
    public Vector4 DisplayGroupEditor_DrawActive_Checkbox = new Vector4(0.2f, 1.0f, 0.2f, 1.0f);

    /// <summary>
    /// Coloring for the disp/drawgroup combined frame in the Render Group window.
    /// </summary>
    public Vector4 DisplayGroupEditor_CombinedActive_Frame = new Vector4(0.4f, 0.4f, 0.06f, 1.0f);

    /// <summary>
    /// Coloring for the disp/drawgroup combined checkbox in the Render Group window.
    /// </summary>
    public Vector4 DisplayGroupEditor_CombinedActive_Checkbox = new Vector4(1f, 1f, 0.02f, 1.0f);

    /// <summary>
    /// Coloring for a modified text entry in the Text Editor.
    /// </summary>
    // Unused since the shared vanilla colours (VanillaMarkers); kept so saved themes still load.
    public Vector4 ImGui_TextEditor_ModifiedTextEntry_Text = new Vector4(1.0f, 1.0f, 0.0f, 1.0f);

    /// <summary>
    /// Coloring for a Texture Editor container or TPF that the project holds (game data files keep the default color).
    /// </summary>
    // Unused since the shared vanilla colours (VanillaMarkers); kept so saved themes still load.
    public Vector4 ImGui_TextureEditor_ProjectFile_Text = new Vector4(0.55f, 0.8f, 1.0f, 1.0f);

    /// <summary>
    /// Coloring for a Texture Editor container or TPF with unsaved changes.
    /// </summary>
    public Vector4 ImGui_TextureEditor_ModifiedFile_Text = new Vector4(1.0f, 1.0f, 0.0f, 1.0f);

    /// <summary>Texture Editor layout overlay: cell outlines, the hovered cell, selected cells, half-resolution cells.</summary>
    public Vector4 ImGui_TextureEditor_Cell = new Vector4(0.35f, 0.8f, 1.0f, 0.7f);
    public Vector4 ImGui_TextureEditor_Cell_Hovered = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
    public Vector4 ImGui_TextureEditor_Cell_Selected = new Vector4(1.0f, 0.75f, 0.1f, 1.0f);
    public Vector4 ImGui_TextureEditor_Cell_Half = new Vector4(0.8f, 0.45f, 1.0f, 0.8f);

    /// <summary>
    /// Coloring for an unique text entry in the Text Editor.
    /// </summary>
    // Unused since the shared vanilla colours (VanillaMarkers); kept so saved themes still load.
    public Vector4 ImGui_TextEditor_UniqueTextEntry_Text = new Vector4(0.409f, 0.967f, 0.693f, 1.0f);

    public Vector4 ImGui_TimeAct_InfoText_1_Color = new Vector4(1.0f, 1.0f, 0.0f, 1.0f); // Green
    public Vector4 ImGui_TimeAct_InfoText_2_Color = new Vector4(0.409f, 0.967f, 0.693f, 1.0f); // Cyan
    public Vector4 ImGui_TimeAct_InfoText_3_Color = new Vector4(0.237f, 0.925f, 1.000f, 1.0f); // Light Blue
    public Vector4 ImGui_TimeAct_InfoText_4_Color = new Vector4(1f, 0.470f, 0.884f, 1.0f); // Purple

    public Vector4 ParamDiffBackgroundColor = new Vector4(0.255f, 0.412f, 0.125f, 1.0f); // DARK GREEN
    public Vector4 ParamConflictBackgroundColor = new Vector4(0.38f, 0.231f, 0.231f, 1.0f); // DARK RED
    public Vector4 ParamCompareDiffBackgroundColor = new Vector4(0.2f, 0.2f, 0.35f, 1.0f); // DARK BLUE

    public Vector4 ParamRowDiffBackgroundColor = new Vector4(0.255f, 0.412f, 0.125f, 1.0f); // DARK GREEN
    public Vector4 ParamRowModifiedFilterBackgroundColor = new Vector4(0.45f, 0.33f, 0.08f, 1.0f); // DARK AMBER

    public Vector4 ImGui_Viewport_Filter_OFF_Text_Color = new Vector4(1.0f, 0f, 0f, 1.0f);
    public Vector4 ImGui_Viewport_Filter_ON_Text_Color = new Vector4(0.0f, 1.0f, 0.0f, 1.0f);

    //****************************
    // UI
    //****************************
    public static UI Current { get; private set; }
    public static UI Default { get; } = new();

    public static void Setup()
    {
        Current = new UI();
    }

    public static void Load()
    {
        if(CFG.Current.Interface.Interface_Selected_Theme != "")
        {
            LoadTheme(CFG.Current.Interface.Interface_Selected_Theme);
        }
        else
        {
            LoadDefault();
        }
    }

    public static void LoadDefault()
    {
        var folder = ProjectUtils.GetConfigurationFolder();
        var file = Path.Combine(folder, "Interface.json");

        if (!File.Exists(file))
        {
            Current = new UI();
            TrySave();
        }
        else
        {
            try
            {
                var filestring = File.ReadAllText(file);

                Current = JsonSerializer.Deserialize(filestring, ProjectJsonSerializerContext.Default.UI);

                if (Current == null)
                {
                    throw new Exception(LOC.Get("INTERFACE_UI_Failed_Deseralize"));
                }

                MigrateVanillaColours(Current, filestring);

                // What's on disk: SaveIfChanged writes the file again only if loading or the user changed it
                _lastSavedJson = filestring;
            }
            catch (Exception e)
            {
                Smithbox.LogError<UI>(LOC.Get("INTERFACE_UI_Failed_Read", file), e);

                // The read can fail on a file that is only locked for a moment, so it's copied before the defaults
                // are saved over it
                ConfigFiles.KeepUnreadable(file, typeof(UI));

                Current = new UI();
                TrySave();
            }
        }
    }

    public static void LoadTheme(string name)
    {
        var folder = ProjectUtils.GetThemeFolder();
        var file = Path.Combine(folder, $"{name}.json");

        if (!File.Exists(file))
        {
            // Saving defaults here would overwrite the user's Interface.json, so the saved interface is used instead
            LoadDefault();
        }
        else
        {
            try
            {
                var filestring = File.ReadAllText(file);

                Current = JsonSerializer.Deserialize(filestring, ProjectJsonSerializerContext.Default.UI);

                if (Current == null)
                {
                    throw new Exception(LOC.Get("INTERFACE_Theme_Failed_Deseralize"));
                }

                MigrateVanillaColours(Current, filestring);
            }
            catch (Exception e)
            {
                Smithbox.LogError<UI>(LOC.Get("INTERFACE_Theme_Failed_Read", file), e);

                LoadDefault();
            }
        }
    }

    public static void ExportTheme(string name)
    {
        var folder = ProjectUtils.GetThemeFolder();
        var file = Path.Combine(folder, $"{name}.json");

        if (File.Exists(file))
        {
            var result = PlatformUtils.Instance.MessageBox(
                LOC.Get("INTERFACE_Theme_Already_Exists"),
                LOC.Get("SYS_Warning_Header"), 
                MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if(result  == DialogResult.OK)
            {
                var json = JsonSerializer.Serialize(Current, ProjectJsonSerializerContext.Default.UI);

                StudioCore.Application.ConfigFiles.Write(file, json);
            }
        }
        else if (name != "" && FilePathUtils.IsValidFileName(name))
        {
            var json = JsonSerializer.Serialize(Current, ProjectJsonSerializerContext.Default.UI);

            StudioCore.Application.ConfigFiles.Write(file, json);
        }
        else
        {
            PlatformUtils.Instance.MessageBox(
                LOC.Get("INTERFACE_Theme_Invalid_Filename"),
                LOC.Get("SYS_Warning_Header"), 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static void Save()
    {
        var folder = ProjectUtils.GetConfigurationFolder();
        var file = Path.Combine(folder, "Interface.json");

        var json = JsonSerializer.Serialize(Current, ProjectJsonSerializerContext.Default.UI);

        ConfigFiles.Write(file, json);
        _lastSavedJson = json;
    }

    /// <summary>
    /// <see cref="Save"/>, logging a warning instead of throwing when the file can't be written.
    /// </summary>
    public static bool TrySave()
    {
        var file = Path.Combine(ProjectUtils.GetConfigurationFolder(), "Interface.json");
        var json = JsonSerializer.Serialize(Current, ProjectJsonSerializerContext.Default.UI);

        // Recorded even when the write fails, so SaveIfChanged doesn't retry (and warn) every check
        _lastSavedJson = json;

        return ConfigFiles.TryWrite(file, json, typeof(UI));
    }

    // Interface.json's content as last read or written (see ConfigFiles.SaveChanged)
    private static string _lastSavedJson;

    /// <summary>Saves Interface.json if a colour or other interface value has changed since it was last saved</summary>
    public static void SaveIfChanged()
    {
        if (Current == null)
            return;

        var file = Path.Combine(ProjectUtils.GetConfigurationFolder(), "Interface.json");
        ConfigFiles.WriteIfChanged(file,
            () => JsonSerializer.Serialize(Current, ProjectJsonSerializerContext.Default.UI),
            ref _lastSavedJson, typeof(UI));
    }

    /// <summary>
    /// A theme or Interface.json written before the shared vanilla colours existed keeps the colours it had: the
    /// Map Editor's vanilla pair when it has them (they meant exactly this), otherwise PrimaryChanged / AuxAdded,
    /// which every other vanilla-comparing editor used. A file that has the new keys is left as it is.
    /// </summary>
    private static void MigrateVanillaColours(UI ui, string json)
    {
        static bool Has(string json, string key) => json.Contains($"\"{key}\"", StringComparison.Ordinal);

        if (!Has(json, nameof(ImGui_Vanilla_Modified_Text)))
        {
            ui.ImGui_Vanilla_Modified_Text = Has(json, nameof(ImGui_MapEditor_VanillaModified_Text))
                ? ui.ImGui_MapEditor_VanillaModified_Text
                : ui.ImGui_PrimaryChanged_Text;
        }

        if (!Has(json, nameof(ImGui_Vanilla_Added_Text)))
        {
            ui.ImGui_Vanilla_Added_Text = Has(json, nameof(ImGui_MapEditor_VanillaAdded_Text))
                ? ui.ImGui_MapEditor_VanillaAdded_Text
                : ui.ImGui_AuxAdded_Text;
        }
    }

    public static void ResetToDefault()
    {
        foreach (var field in typeof(UI).GetFields(BindingFlags.Instance | BindingFlags.Public))
        {
            field.SetValue(Current, field.GetValue(Default));
        }
    }
}
