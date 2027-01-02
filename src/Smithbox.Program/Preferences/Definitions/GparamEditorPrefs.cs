using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.GparamEditor;
using StudioCore.Interface;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Preferences;

public class GparamEditorPrefs
{
    public static Type GetPrefType()
    {
        return typeof(GparamEditorPrefs);
    }

    #region General
    public static PreferenceItem GparamEditor_Annotation_Language()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.GparamEditor,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.General,

            Title = "PREF_GparamEditor_Annotation_Language",
            Description = "PREF_GparamEditor_Annotation_Language_TT",

            Draw = () => {
                var curProject = Smithbox.Orchestrator.SelectedProject;

                if (curProject?.Handler?.GparamData == null)
                    return;

                var languages = curProject.Handler.GparamData.GparamAnnotationLanguages?.Languages;

                if (languages == null || languages.Count == 0)
                    return;

                var curLanguage = languages.FirstOrDefault(e =>
                    string.Equals(e.Name, CFG.Current.GparamEditor.GparamEditor_Annotation_Language, StringComparison.OrdinalIgnoreCase))
                    ?? languages.First();

                var previewName = GetLanguageDisplayName(curLanguage);

                DPI.ApplyInputWidth();
                if (ImGui.BeginCombo("##inputValue", previewName))
                {
                    foreach (var entry in languages)
                    {
                        if (ImGui.Selectable(GetLanguageDisplayName(entry), entry == curLanguage))
                        {
                            CFG.Current.GparamEditor.GparamEditor_Annotation_Language = entry.Name;
                        }
                    }

                    ImGui.EndCombo();
                }
            }
        };
    }

    private static string GetLanguageDisplayName(GparamAnnotationLanguageEntry entry)
    {
        if (entry == null)
            return "";

        return !string.IsNullOrEmpty(entry.Key) ? LOC.Get(entry.Key) : entry.Name;
    }
    #endregion

    #region Group List
    public static PreferenceItem GparamEditor_Group_List_Display_Descriptions()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.GparamEditor,
            Spacer = true,

            Section = SectionCategory.GparamEditor_Group_List,

            Title = "PREF_GparamEditor_Group_List_Display_Descriptions",
            Description = "PREF_GparamEditor_Group_List_Display_Descriptions_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.GparamEditor.GparamEditor_Group_List_Display_Descriptions);
            }
        };
    }
    #endregion

    #region Field List
    public static PreferenceItem GparamEditor_Field_List_Display_Descriptions()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.GparamEditor,
            Spacer = true,

            Section = SectionCategory.GparamEditor_Field_List,

            Title = "PREF_GparamEditor_Field_List_Display_Descriptions",
            Description = "PREF_GparamEditor_Field_List_Display_Descriptions_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.GparamEditor.GparamEditor_Field_List_Display_Descriptions);
            }
        };
    }
    public static PreferenceItem GparamEditor_Highlight_Viewport_Fields()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.GparamEditor,
            Spacer = true,

            Section = SectionCategory.GparamEditor_Field_List,

            Title = "PREF_GparamEditor_Highlight_Viewport_Fields",
            Description = "PREF_GparamEditor_Highlight_Viewport_Fields_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.GparamEditor.GparamEditor_Highlight_Viewport_Fields);
            }
        };
    }
    #endregion

    #region Value List
    public static PreferenceItem GparamEditor_Value_List_Display_Color_Edit_V4()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.GparamEditor,
            Spacer = true,

            Section = SectionCategory.GparamEditor_Value_List,

            Title = "PREF_GparamEditor_Value_List_Display_Color_Edit_V4",
            Description = "PREF_GparamEditor_Value_List_Display_Color_Edit_V4_TT",

            Draw = () => {
                ImGui.Checkbox("##inputValue", ref CFG.Current.GparamEditor.GparamEditor_Value_List_Display_Color_Edit_V4);
            }
        };
    }
    #endregion

    #region Color Edit
    public static PreferenceItem GparamEditor_Color_Edit_Mode()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.GparamEditor,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.GparamEditor_Color_Edit,

            Title = "PREF_GparamEditor_Color_Edit_Mode",
            Description = "PREF_GparamEditor_Color_Edit_Mode_TT",

            Draw = () => {
                var curMode = CFG.Current.GparamEditor.GparamEditor_Color_Edit_Mode;

                var previewName = LOC.Get(curMode.GetDisplayName());

                DPI.ApplyInputWidth();
                if (ImGui.BeginCombo("##inputValue", previewName))
                {
                    foreach (var entry in Enum.GetValues(typeof(ColorEditDisplayMode)))
                    {
                        var mode = (ColorEditDisplayMode)entry;

                        var displayName = LOC.Get(mode.GetDisplayName());

                        if (ImGui.Selectable(displayName, curMode == mode))
                        {
                            CFG.Current.GparamEditor.GparamEditor_Color_Edit_Mode = mode;
                        }
                    }

                    ImGui.EndCombo();
                }
            }
        };
    }
    #endregion
}
