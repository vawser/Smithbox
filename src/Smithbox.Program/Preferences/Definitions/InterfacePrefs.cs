using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Numerics;

namespace StudioCore.Preferences;

public class InterfacePrefs
{
    public static Type GetPrefType()
    {
        return typeof(InterfacePrefs);
    }

    #region General
    public static PreferenceItem Interface_UI_Scale()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.General,

            Title = "PREF_Interface_UI_Scale",
            Description = "PREF_Interface_UI_Scale_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                // AlwaysClamp keeps a typed (ctrl+click) value inside the range: a scale of 0 would collapse the UI
                ImGui.SliderFloat("##inputValue", ref PreferencesUtil.TempScale, CFG.MinUIScale, CFG.MaxUIScale, "%.2f",
                    ImGuiSliderFlags.AlwaysClamp);

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.Interface.Interface_UI_Scale = (float)Math.Round(PreferencesUtil.TempScale * 20) / 20;
                    PreferencesUtil.TempScale = CFG.Current.Interface.Interface_UI_Scale;
                    DPI.UIScaleChanged?.Invoke(null, EventArgs.Empty);
                }

                ImGui.SameLine();

                if (ImGui.Button("Reset", DPI.SelectorButtonSize))
                {
                    CFG.Current.Interface.Interface_UI_Scale = CFG.Default.Interface.Interface_UI_Scale;
                    PreferencesUtil.TempScale = CFG.Current.Interface.Interface_UI_Scale;
                    DPI.UIScaleChanged?.Invoke(null, EventArgs.Empty);
                }
            }
        };
    }

    public static PreferenceItem Interface_Scale_by_DPI()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_Interface_Scale_by_DPI",
            Description = "PREF_Interface_Scale_by_DPI_TT",

            Draw = () => {
                ImGui.Checkbox($"##inputValue", ref CFG.Current.Interface.Interface_Scale_by_DPI);

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    DPI.UIScaleChanged?.Invoke(null, EventArgs.Empty);
                }

            },
            PostDraw = () =>
            {
                ImGui.TextDisabled($"DPI: {(DPI.Dpi / 96).ToString("P0", new NumberFormatInfo { PercentPositivePattern = 1, PercentNegativePattern = 1 })}");
            }
        };
    }

    public static PreferenceItem Interface_Font_Size()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.General,

            Title = "PREF_Interface_Font_Size",
            Description = "PREF_Interface_Font_Size_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.SliderFloat("##inputValue", ref CFG.Current.Interface.Interface_Font_Size, CFG.MinFontSize, CFG.MaxFontSize, "%.0f",
                    ImGuiSliderFlags.AlwaysClamp);

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.Interface.Interface_Font_Size = (float)Math.Round(CFG.Current.Interface.Interface_Font_Size);
                    DPI.UIScaleChanged?.Invoke(null, EventArgs.Empty);
                }
            }
        };
    }

    public static PreferenceItem Interface_Alias_Wordwrap_General()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_Interface_Alias_Wordwrap_General",
            Description = "PREF_Interface_Alias_Wordwrap_General_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Alias_Wordwrap_General);
            }
        };
    }

    public static PreferenceItem Interface_Alias_Wordwrap_Map_Editor()
    {
        return new PreferenceItem
        {
            OrderID = 4,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_Interface_Alias_Wordwrap_Map_Editor",
            Description = "PREF_Interface_Alias_Wordwrap_Map_Editor_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Alias_Wordwrap_Map_Editor);
            }
        };
    }
    public static PreferenceItem Interface_Alias_Wordwrap_Model_Editor()
    {
        return new PreferenceItem
        {
            OrderID = 5,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_Interface_Alias_Wordwrap_Model_Editor",
            Description = "PREF_Interface_Alias_Wordwrap_Model_Editor_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Alias_Wordwrap_Model_Editor);
            }
        };
    }
    public static PreferenceItem Interface_Alias_Wordwrap_Animation_Editor()
    {
        return new PreferenceItem
        {
            OrderID = 6,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_Interface_Alias_Wordwrap_Animation_Editor",
            Description = "PREF_Interface_Alias_Wordwrap_Animation_Editor_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Alias_Wordwrap_Animation_Editor);
            }
        };
    }
    public static PreferenceItem Interface_Allow_Window_Movement()
    {
        return new PreferenceItem
        {
            OrderID = 7,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.General,

            Title = "PREF_Interface_Allow_Window_Movement",
            Description = "PREF_Interface_Allow_Window_Movement_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Allow_Window_Movement);
            }
        };
    }

    #endregion

    #region Editor Rail
    public static PreferenceItem Interface_Editor_Rail_Text_Labels()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.EditorRail,

            Title = "PREF_Interface_Editor_Rail_Text_Labels",
            Description = "PREF_Interface_Editor_Rail_Text_Labels_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Editor_Rail_Text_Labels);
            }
        };
    }

    public static PreferenceItem Interface_Editor_Rail_Icon_Scale()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.EditorRail,

            Title = "PREF_Interface_Editor_Rail_Icon_Scale",
            Description = "PREF_Interface_Editor_Rail_Icon_Scale_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                // AlwaysClamp keeps a typed (ctrl+click) value inside the range
                ImGui.SliderFloat("##inputValue", ref CFG.Current.Interface.Interface_Editor_Rail_Icon_Scale,
                    CFG.MinRailIconScale, CFG.MaxRailIconScale, "%.2f", ImGuiSliderFlags.AlwaysClamp);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Interface_Editor_Rail_Icon_Scale_Reset")}##resetRailIconScale",
                        DPI.SelectorButtonSize))
                {
                    CFG.Current.Interface.Interface_Editor_Rail_Icon_Scale = CFG.Default.Interface.Interface_Editor_Rail_Icon_Scale;
                }
            }
        };
    }

    public static PreferenceItem Interface_Editor_Rail_Order()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.EditorRail,

            Title = "PREF_Interface_Editor_Rail_Order",
            Description = "PREF_Interface_Editor_Rail_Order_TT",

            Draw = () => {
                ImGui.BeginDisabled(!EditorRail.HasCustomOrder);

                if (ImGui.Button($"{LOC.Get("PREF_Interface_Editor_Rail_Order_Reset")}##resetRailOrder",
                        DPI.SelectorButtonSize))
                {
                    EditorRail.ResetOrder();
                }

                ImGui.EndDisabled();
            }
        };
    }

    public static PreferenceItem Interface_Editor_Rail_Colors_Header()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.Interface,
            Spacer = false,

            Section = SectionCategory.EditorRail,

            Title = "PREF_Interface_Editor_Rail_Colors",
            Description = "PREF_Interface_Editor_Rail_Colors_TT",
        };
    }

    /// <summary>One color setting per editor, listed under <see cref="Interface_Editor_Rail_Colors_Header"/></summary>
    public static List<PreferenceItem> Interface_Editor_Rail_Colors()
    {
        var items = new List<PreferenceItem>();
        var order = 4;

        foreach (var (id, labelKey) in EditorRail.AllEditors())
        {
            var editorId = id;

            items.Add(new PreferenceItem
            {
                OrderID = order++,
                Category = PreferenceCategory.Interface,
                Spacer = false,
                InlineName = true,

                Section = SectionCategory.EditorRail,

                // The editor's name, which also makes the row searchable by it
                Title = labelKey,

                Draw = () => {
                    CFG.Current.Interface.Interface_Editor_Rail_Colors ??= new Dictionary<string, Vector3>();
                    var colors = CFG.Current.Interface.Interface_Editor_Rail_Colors;

                    var isSet = colors.TryGetValue(editorId, out var color);

                    if (!isSet)
                    {
                        unsafe
                        {
                            var text = *ImGui.GetStyleColorVec4(ImGuiCol.Text);
                            color = new Vector3(text.X, text.Y, text.Z);
                        }
                    }

                    // The swatch edits live, so there is no typed value to lose on leaving it
                    if (ImGui.ColorEdit3("##railColor", ref color,
                            ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel))
                    {
                        colors[editorId] = color;
                    }

                    ImGui.SameLine();

                    ImGui.BeginDisabled(!isSet);

                    if (ImGui.Button($"{LOC.Get("PREF_Interface_Editor_Rail_Colors_Reset")}##railColorReset"))
                        colors.Remove(editorId);

                    ImGui.EndDisabled();
                }
            });
        }

        // Space after the list, as after other settings
        if (items.Count > 0)
            items[^1].Spacer = true;

        return items;
    }

    #endregion

    #region Editor Presentation
    public static PreferenceItem Interface_Display_Title_Headers()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.EditorPresentation,

            Title = "PREF_Interface_Display_Title_Headers",
            Description = "PREF_Interface_Display_Title_Headers_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Display_Title_Headers);
            }
        };
    }
    public static PreferenceItem Interface_Display_Searchbar_Minimize()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.EditorPresentation,

            Title = "PREF_Interface_Display_Searchbar_Minimize",
            Description = "PREF_Interface_Display_Searchbar_Minimize_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Display_Searchbar_Minimize);
            }
        };
    }

    public static PreferenceItem Interface_Vanilla_Highlight()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.EditorPresentation,

            Title = "PREF_Interface_Vanilla_Highlight",
            Description = "PREF_Interface_Vanilla_Highlight_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_Vanilla_Highlight);
            }
        };
    }

    #endregion

    #region Script Editor
    public static PreferenceItem Interface_CodeEditor_TabSize()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.CodeEditor,

            Title = "PREF_Code_Editor_Tab_Size",
            Description = "PREF_Code_Editor_Tab_Size_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                if (ImGui.InputInt("##inputValue", ref CFG.Current.Interface.Interface_CodeEditor_TabSize))
                    CFG.Current.Interface.Interface_CodeEditor_TabSize = Math.Clamp(CFG.Current.Interface.Interface_CodeEditor_TabSize, 1, 16);
            }
        };
    }

    public static PreferenceItem Interface_CodeEditor_InsertSpaces()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.CodeEditor,

            Title = "PREF_Code_Editor_Insert_Spaces",
            Description = "PREF_Code_Editor_Insert_Spaces_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_CodeEditor_InsertSpaces);
            }
        };
    }

    public static PreferenceItem Interface_CodeEditor_ShowWhitespace()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.CodeEditor,

            Title = "PREF_Code_Editor_Show_Whitespace",
            Description = "PREF_Code_Editor_Show_Whitespace_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_CodeEditor_ShowWhitespace);
            }
        };
    }

    public static PreferenceItem Interface_CodeEditor_AutoComplete()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.CodeEditor,

            Title = "PREF_Code_Editor_AutoComplete",
            Description = "PREF_Code_Editor_AutoComplete_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_CodeEditor_AutoComplete);
            }
        };
    }

    public static PreferenceItem Interface_CodeEditor_HoverDocs()
    {
        return new PreferenceItem
        {
            OrderID = 4,
            Category = PreferenceCategory.Interface,
            Spacer = true,

            Section = SectionCategory.CodeEditor,

            Title = "PREF_Code_Editor_HoverDocs",
            Description = "PREF_Code_Editor_HoverDocs_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Interface.Interface_CodeEditor_HoverDocs);
            }
        };
    }

    #endregion

    #region Fonts
    public static PreferenceItem Interface_English_Font()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Fonts,

            Title = "PREF_English_Font",
            Description = "PREF_English_Font_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Interface.English_Font, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Set_Font")}##setFontAction", DPI.SelectorButtonSize))
                {
                    PlatformUtils.Instance.OpenFileDialog(LOC.Get("PREF_Select_Font"), ["*"], out string path);
                    if (File.Exists(path))
                    {
                        CFG.Current.Interface.English_Font = path;
                        Smithbox.FontRebuildRequest = true;
                    }
                }
            }
        };
    }

    public static PreferenceItem Interface_Arabic_Font()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Fonts,

            Title = "PREF_Arabic_Font",
            Description = "PREF_Arabic_Font_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Interface.Arabic_Font, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Set_Font")}##setFontAction", DPI.SelectorButtonSize))
                {
                    PlatformUtils.Instance.OpenFileDialog(LOC.Get("PREF_Select_Font"), ["*"], out string path);
                    if (File.Exists(path))
                    {
                        CFG.Current.Interface.Arabic_Font = path;
                        Smithbox.FontRebuildRequest = true;
                    }
                }
            }
        };
    }

    public static PreferenceItem Interface_Additional_Font_1()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Fonts,

            Title = "PREF_Additional_Font_1",
            Description = "PREF_Additional_Font_1_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Interface.Additional_Font_1, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Set_Font")}##setFontAction", DPI.SelectorButtonSize))
                {
                    PlatformUtils.Instance.OpenFileDialog(LOC.Get("PREF_Select_Font"), ["*"], out string path);
                    if (File.Exists(path))
                    {
                        CFG.Current.Interface.Additional_Font_1 = path;
                        Smithbox.FontRebuildRequest = true;
                    }
                }
            }
        };
    }

    public static PreferenceItem Interface_Additional_Font_2()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Fonts,

            Title = "PREF_Additional_Font_2",
            Description = "PREF_Additional_Font_2_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Interface.Additional_Font_2, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Set_Font")}##setFontAction", DPI.SelectorButtonSize))
                {
                    PlatformUtils.Instance.OpenFileDialog(LOC.Get("PREF_Select_Font"), ["*"], out string path);
                    if (File.Exists(path))
                    {
                        CFG.Current.Interface.Additional_Font_2 = path;
                        Smithbox.FontRebuildRequest = true;
                    }
                }
            }
        };
    }

    public static PreferenceItem Interface_Additional_Font_3()
    {
        return new PreferenceItem
        {
            OrderID = 4,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Fonts,

            Title = "PREF_Additional_Font_3",
            Description = "PREF_Additional_Font_3_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Interface.Additional_Font_3, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Set_Font")}##setFontAction", DPI.SelectorButtonSize))
                {
                    PlatformUtils.Instance.OpenFileDialog(LOC.Get("PREF_Select_Font"), ["*"], out string path);
                    if (File.Exists(path))
                    {
                        CFG.Current.Interface.Additional_Font_3 = path;
                        Smithbox.FontRebuildRequest = true;
                    }
                }
            }
        };
    }

    public static PreferenceItem Interface_Additional_Font_4()
    {
        return new PreferenceItem
        {
            OrderID = 5,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Fonts,

            Title = "PREF_Additional_Font_4",
            Description = "PREF_Additional_Font_4_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Interface.Additional_Font_4, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Set_Font")}##setFontAction", DPI.SelectorButtonSize))
                {
                    PlatformUtils.Instance.OpenFileDialog(LOC.Get("PREF_Select_Font"), ["*"], out string path);
                    if (File.Exists(path))
                    {
                        CFG.Current.Interface.Additional_Font_4 = path;
                        Smithbox.FontRebuildRequest = true;
                    }
                }
            }
        };
    }

    public static PreferenceItem Interface_Additional_Font_5()
    {
        return new PreferenceItem
        {
            OrderID = 6,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Fonts,

            Title = "PREF_Additional_Font_5",
            Description = "PREF_Additional_Font_5_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##inputValue", ref CFG.Current.Interface.Additional_Font_5, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Set_Font")}##setFontAction", DPI.SelectorButtonSize))
                {
                    PlatformUtils.Instance.OpenFileDialog(LOC.Get("PREF_Select_Font"), ["*"], out string path);
                    if (File.Exists(path))
                    {
                        CFG.Current.Interface.Additional_Font_5 = path;
                        Smithbox.FontRebuildRequest = true;
                    }
                }
            }
        };
    }

    #endregion

    #region Theme
    public static PreferenceItem ThemeSelector()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Theme,

            Title = "PREF_Theme_Selection",
            Description = "PREF_Theme_Selection_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                if (ImGui.BeginCombo("##themeSelect", PreferencesUtil.CurrentThemeName))
                {
                    // Listed only while the list is open (it read the folder every frame), and a missing themes
                    // folder gives an empty list rather than an exception
                    var folder = ProjectUtils.GetThemeFolder();

                    var themeFiles = new List<string>();
                    if (Directory.Exists(folder))
                    {
                        foreach (var file in Directory.EnumerateFiles(folder))
                        {
                            themeFiles.Add(Path.GetFileNameWithoutExtension(file));
                        }
                    }

                    foreach (var entry in themeFiles)
                    {
                        if (ImGui.Selectable(entry, entry == PreferencesUtil.CurrentThemeName))
                        {
                            PreferencesUtil.CurrentThemeName = entry;
                            CFG.Current.Interface.Interface_Selected_Theme = PreferencesUtil.CurrentThemeName;
                            UI.LoadTheme(entry);
                        }
                    }

                    ImGui.EndCombo();
                }

                if (ImGui.Button($"{LOC.Get("PREF_Theme_Reset")}##themeReset", DPI.SelectorButtonSize))
                {
                    UI.LoadDefault();
                }

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Theme_Open_Folder")}##themeOpenFolder", DPI.SelectorButtonSize))
                {
                    StudioCore.Platforms.PlatformServices.Current.OpenFolder(Path.Join(AppContext.BaseDirectory, "Assets", "Themes")); 
                }
            }
        };
    }

    // NB: not split up for user ease-of-use, as otherwise the ordering would be messy.
    // However, this does mean the search doesn't see the colorEdit names
    public static PreferenceItem ThemeBuilder()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Interface,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.ThemeBuilder,

            Title = "PREF_Theme_Builder",
            Description = "SYS_Blank",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.InputText("##themeName", ref PreferencesUtil.NewThemeName, 255);

                ImGui.SameLine();

                if (ImGui.Button($"{LOC.Get("PREF_Theme_Builder_Save")}##themeBuilderSave", DPI.SelectorButtonSize))
                {
                    UI.ExportTheme(PreferencesUtil.NewThemeName);
                }

                var flags = ImGuiColorEditFlags.AlphaOpaque;

                // Theme Editor
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor"),
                    LOC.Get("PREF_Theme_Editor_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_MainBg")}##ImGui_MainBg", 
                    ref UI.Current.ImGui_MainBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ChildBg")}##ImGui_ChildBg", 
                    ref UI.Current.ImGui_ChildBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_PopupBg")}##ImGui_PopupBg", 
                    ref UI.Current.ImGui_PopupBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Border")}##ImGui_Border", 
                    ref UI.Current.ImGui_Border, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_TitleBarBg")}##ImGui_TitleBarBg", 
                    ref UI.Current.ImGui_TitleBarBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_TitleBarBg_Active")}##ImGui_TitleBarBg_Active", 
                    ref UI.Current.ImGui_TitleBarBg_Active, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_MenuBarBg")}##ImGui_MenuBarBg", 
                    ref UI.Current.ImGui_MenuBarBg, flags);

                // Moveable Window
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Moveable_Window"),
                    LOC.Get("PREF_Theme_Editor_Moveable_Window_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_Imgui_Moveable_MainBg")}##Imgui_Moveable_MainBg", 
                    ref UI.Current.Imgui_Moveable_MainBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_Imgui_Moveable_ChildBg")}##Imgui_Moveable_ChildBg", 
                    ref UI.Current.Imgui_Moveable_ChildBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_Imgui_Moveable_ChildBgSecondary")}##Imgui_Moveable_ChildBgSecondary", 
                    ref UI.Current.Imgui_Moveable_ChildBgSecondary, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_Imgui_Moveable_Header")}##Imgui_Moveable_Header", 
                    ref UI.Current.Imgui_Moveable_Header, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_Imgui_Moveable_TitleBg")}##Imgui_Moveable_TitleBg", 
                    ref UI.Current.Imgui_Moveable_TitleBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_Imgui_Moveable_TitleBg_Active")}##Imgui_Moveable_TitleBg_Active", 
                    ref UI.Current.Imgui_Moveable_TitleBg_Active, flags);

                // Scrollbar
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Scrollbar"),
                    LOC.Get("PREF_Theme_Editor_Scrollbar_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ScrollbarBg")}##ImGui_ScrollbarBg", 
                    ref UI.Current.ImGui_ScrollbarBg, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ScrollbarGrab")}##ImGui_ScrollbarGrab", 
                    ref UI.Current.ImGui_ScrollbarGrab, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ScrollbarGrab_Hover")}##ImGui_ScrollbarGrab_Hover", 
                    ref UI.Current.ImGui_ScrollbarGrab_Hover, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ScrollbarGrab_Active")}##ImGui_ScrollbarGrab_Active", 
                    ref UI.Current.ImGui_ScrollbarGrab_Active, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_SliderGrab")}##ImGui_SliderGrab", 
                    ref UI.Current.ImGui_SliderGrab, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_SliderGrab_Active")}##ImGui_SliderGrab_Active", 
                    ref UI.Current.ImGui_SliderGrab_Active, flags);

                // Tab
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Tab"),
                    LOC.Get("PREF_Theme_Editor_Tab_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Tab")}##ImGui_Tab",
                    ref UI.Current.ImGui_Tab, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Tab_Hover")}##ImGui_Tab_Hover",
                    ref UI.Current.ImGui_Tab_Hover, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Tab_Active")}##ImGui_Tab_Active",
                    ref UI.Current.ImGui_Tab_Active, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_UnfocusedTab")}##ImGui_UnfocusedTab",
                    ref UI.Current.ImGui_UnfocusedTab, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_UnfocusedTab_Active")}##ImGui_UnfocusedTab_Active",
                    ref UI.Current.ImGui_UnfocusedTab_Active, flags);

                // Button
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Button"),
                    LOC.Get("PREF_Theme_Editor_Button_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Button")}##ImGui_Button",
                    ref UI.Current.ImGui_Button, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Button_Hovered")}##ImGui_Button_Hovered",
                    ref UI.Current.ImGui_Button_Hovered, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ButtonActive")}##ImGui_ButtonActive",
                    ref UI.Current.ImGui_ButtonActive, flags);

                // Selection
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Selection"),
                    LOC.Get("PREF_Theme_Editor_Selection_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Selection")}##ImGui_Selection",
                    ref UI.Current.ImGui_Selection, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Selection_Hover")}##ImGui_Selection_Hover",
                    ref UI.Current.ImGui_Selection_Hover, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Selection_Active")}##ImGui_Selection_Active",
                    ref UI.Current.ImGui_Selection_Active, flags);

                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Inputs"),
                    LOC.Get("PREF_Theme_Editor_Inputs_TT"));

                // Inputs
                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_Background")}##ImGui_Input_Background",
                    ref UI.Current.ImGui_Input_Background, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_Background_Hover")}##ImGui_Input_Background_Hover",
                    ref UI.Current.ImGui_Input_Background_Hover, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_Background_Active")}##ImGui_Input_Background_Active",
                    ref UI.Current.ImGui_Input_Background_Active, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_CheckMark")}##ImGui_Input_CheckMark",
                    ref UI.Current.ImGui_Input_CheckMark, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_Conflict_Background")}##ImGui_Input_Conflict_Background",
                    ref UI.Current.ImGui_Input_Conflict_Background, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_Vanilla_Background")}##ImGui_Input_Vanilla_Background",
                    ref UI.Current.ImGui_Input_Vanilla_Background, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_Default_Background")}##ImGui_Input_Default_Background",
                    ref UI.Current.ImGui_Input_Default_Background, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_AuxVanilla_Background")}##ImGui_Input_AuxVanilla_Background",
                    ref UI.Current.ImGui_Input_AuxVanilla_Background, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Input_DiffCompare_Background")}##ImGui_Input_DiffCompare_Background",
                    ref UI.Current.ImGui_Input_DiffCompare_Background, flags);

                // Vanilla Comparison
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Vanilla"),
                    LOC.Get("PREF_Theme_Editor_Vanilla_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Vanilla_Modified_Text")}##ImGui_Vanilla_Modified_Text",
                    ref UI.Current.ImGui_Vanilla_Modified_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Vanilla_Added_Text")}##ImGui_Vanilla_Added_Text",
                    ref UI.Current.ImGui_Vanilla_Added_Text, flags);

                // Code Editor
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Code"),
                    LOC.Get("PREF_Theme_Editor_Code_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_Keyword")}##ImGui_Code_Keyword",
                    ref UI.Current.ImGui_Code_Keyword, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_Builtin")}##ImGui_Code_Builtin",
                    ref UI.Current.ImGui_Code_Builtin, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_Function")}##ImGui_Code_Function",
                    ref UI.Current.ImGui_Code_Function, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_Constant")}##ImGui_Code_Constant",
                    ref UI.Current.ImGui_Code_Constant, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_Number")}##ImGui_Code_Number",
                    ref UI.Current.ImGui_Code_Number, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_String")}##ImGui_Code_String",
                    ref UI.Current.ImGui_Code_String, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_Comment")}##ImGui_Code_Comment",
                    ref UI.Current.ImGui_Code_Comment, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Code_Operator")}##ImGui_Code_Operator",
                    ref UI.Current.ImGui_Code_Operator, flags);

                // Backgrounds
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Backgrounds"),
                    LOC.Get("PREF_Theme_Editor_Backgrounds_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ParamRowDiffBackgroundColor")}##ParamRowDiffBackgroundColor",
                    ref UI.Current.ParamRowDiffBackgroundColor, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ParamRowModifiedFilterBackgroundColor")}##ParamRowModifiedFilterBackgroundColor",
                    ref UI.Current.ParamRowModifiedFilterBackgroundColor, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ParamDiffBackgroundColor")}##ParamDiffBackgroundColor",
                    ref UI.Current.ParamDiffBackgroundColor, flags);

                // Text
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Text"),
                    LOC.Get("PREF_Theme_Editor_Text_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Default_Text_Color")}##ImGui_Default_Text_Color",
                    ref UI.Current.ImGui_Default_Text_Color, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Warning_Text_Color")}##ImGui_Warning_Text_Color",
                    ref UI.Current.ImGui_Warning_Text_Color, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Benefit_Text_Color")}##ImGui_Benefit_Text_Color",
                    ref UI.Current.ImGui_Benefit_Text_Color, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Invalid_Text_Color")}##ImGui_Invalid_Text_Color",
                    ref UI.Current.ImGui_Invalid_Text_Color, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ParamRef_Text")}##ImGui_ParamRef_Text",
                    ref UI.Current.ImGui_ParamRef_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ParamRefMissing_Text")}##ImGui_ParamRefMissing_Text",
                    ref UI.Current.ImGui_ParamRefMissing_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ParamRefInactive_Text")}##ImGui_ParamRefInactive_Text",
                    ref UI.Current.ImGui_ParamRefInactive_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_EnumName_Text")}##ImGui_EnumName_Text",
                    ref UI.Current.ImGui_EnumName_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_EnumValue_Text")}##ImGui_EnumValue_Text",
                    ref UI.Current.ImGui_EnumValue_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_FmgLink_Text")}##ImGui_FmgLink_Text",
                    ref UI.Current.ImGui_FmgLink_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_FmgRef_Text")}##ImGui_FmgRef_Text",
                    ref UI.Current.ImGui_FmgRef_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_FmgRefInactive_Text")}##ImGui_FmgRefInactive_Text",
                    ref UI.Current.ImGui_FmgRefInactive_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_IsRef_Text")}##ImGui_IsRef_Text",
                    ref UI.Current.ImGui_IsRef_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_VirtualRef_Text")}##ImGui_VirtualRef_Text",
                    ref UI.Current.ImGui_VirtualRef_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Ref_Text")}##ImGui_Ref_Text",
                    ref UI.Current.ImGui_Ref_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_AuxConflict_Text")}##ImGui_AuxConflict_Text",
                    ref UI.Current.ImGui_AuxConflict_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_AuxAdded_Text")}##ImGui_AuxAdded_Text",
                    ref UI.Current.ImGui_AuxAdded_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_PrimaryChanged_Text")}##ImGui_PrimaryChanged_Text",
                    ref UI.Current.ImGui_PrimaryChanged_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ModifiedFilter_Text")}##ImGui_ModifiedFilter_Text",
                    ref UI.Current.ImGui_ModifiedFilter_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_ParamRow_Text")}##ImGui_ParamRow_Text",
                    ref UI.Current.ImGui_ParamRow_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_AliasName_Text")}##ImGui_AliasName_Text",
                    ref UI.Current.ImGui_AliasName_Text, flags);

                // The Text Editor's modified / unique entry colours, the Texture Editor's project-file colour and
                // the Gparam Editor's previewable colour are gone: list colours are the shared Vanilla Comparison
                // pair (previewable is a tooltip note). Their UI fields stay so saved themes still load.

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_TextureEditor_ModifiedFile_Text")}##ImGui_TextureEditor_ModifiedFile_Text",
                    ref UI.Current.ImGui_TextureEditor_ModifiedFile_Text, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_TextureEditor_Cell")}##ImGui_TextureEditor_Cell",
                    ref UI.Current.ImGui_TextureEditor_Cell, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_TextureEditor_Cell_Hovered")}##ImGui_TextureEditor_Cell_Hovered",
                    ref UI.Current.ImGui_TextureEditor_Cell_Hovered, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_TextureEditor_Cell_Selected")}##ImGui_TextureEditor_Cell_Selected",
                    ref UI.Current.ImGui_TextureEditor_Cell_Selected, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_TextureEditor_Cell_Half")}##ImGui_TextureEditor_Cell_Half",
                    ref UI.Current.ImGui_TextureEditor_Cell_Half, flags);

                // Logger
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Logger"),
                    LOC.Get("PREF_Theme_Editor_Logger_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Logger_Information_Color")}##ImGui_Logger_Information_Color",
                    ref UI.Current.ImGui_Logger_Information_Color, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Logger_Warning_Color")}##ImGui_Logger_Warning_Color",
                    ref UI.Current.ImGui_Logger_Warning_Color, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_ImGui_Logger_Error_Color")}##ImGui_Logger_Error_Color",
                    ref UI.Current.ImGui_Logger_Error_Color, flags);

                // Display Group Tool
                GUI.SimpleHeader(
                    LOC.Get("PREF_Theme_Editor_Display_Group"),
                    LOC.Get("PREF_Theme_Editor_Display_Group_TT"));

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_DisplayGroupEditor_Border_Highlight")}##DisplayGroupEditor_Border_Highlight",
                    ref UI.Current.DisplayGroupEditor_Border_Highlight, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_DisplayGroupEditor_DisplayActive_Frame")}##DisplayGroupEditor_DisplayActive_Frame",
                    ref UI.Current.DisplayGroupEditor_DisplayActive_Frame, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_DisplayGroupEditor_DisplayActive_Checkbox")}##DisplayGroupEditor_DisplayActive_Checkbox",
                    ref UI.Current.DisplayGroupEditor_DisplayActive_Checkbox, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_DisplayGroupEditor_DrawActive_Frame")}##DisplayGroupEditor_DrawActive_Frame",
                    ref UI.Current.DisplayGroupEditor_DrawActive_Frame, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_DisplayGroupEditor_DrawActive_Checkbox")}##DisplayGroupEditor_DrawActive_Checkbox",
                    ref UI.Current.DisplayGroupEditor_DrawActive_Checkbox, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_DisplayGroupEditor_CombinedActive_Frame")}##DisplayGroupEditor_CombinedActive_Frame",
                    ref UI.Current.DisplayGroupEditor_CombinedActive_Frame, flags);

                ImGui.ColorEdit4(
                    $"{LOC.Get("PREF_CE_DisplayGroupEditor_CombinedActive_Checkbox")}##DisplayGroupEditor_CombinedActive_Checkbox",
                    ref UI.Current.DisplayGroupEditor_CombinedActive_Checkbox, flags);
            }
        };
    }
    #endregion
}
