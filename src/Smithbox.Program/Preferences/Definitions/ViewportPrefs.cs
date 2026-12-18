using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Preferences;

public class ViewportPrefs
{
    public static Type GetPrefType()
    {
        return typeof(ViewportPrefs);
    }

    #region General
    public static PreferenceItem Viewport_Frame_Rate()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.General,

            Title = "PREF_Viewport_Frame_Rate",
            Description = "PREF_Viewport_Frame_Rate_TT",

            Draw = () =>
            {
                DPI.ApplyInputWidth();
                if (ImGui.SliderFloat("##inputValue", ref CFG.Current.Viewport.Viewport_Frame_Rate, 20.0f, 240.0f))
                {
                    CFG.Current.Viewport.Viewport_Frame_Rate = (float)Math.Round(CFG.Current.Viewport.Viewport_Frame_Rate);
                }
            }
        };
    }


    #endregion

    #region Rendering
    public static PreferenceItem Viewport_Limit_Buffer_Indirect_Draw()
    {
        return new PreferenceItem
        {
            OrderID = 4,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Rendering,

            Title = "PREF_Viewport_Limit_Buffer_Indirect_Draw",
            Description = "PREF_Viewport_Limit_Buffer_Indirect_Draw_TT",

            Draw = () =>
            {
                DPI.ApplyInputWidth();
                Utils.ImGui_InputUint("##inputValue", ref CFG.Current.Viewport.Viewport_Limit_Buffer_Indirect_Draw);
            }
        };
    }

    public static PreferenceItem Viewport_Limit_Buffer_Flver_Bone()
    {
        return new PreferenceItem
        {
            OrderID = 5,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Rendering,

            Title = "PREF_Viewport_Limit_Buffer_Flver_Bone",
            Description = "PREF_Viewport_Limit_Buffer_Flver_Bone_TT",

            Draw = () =>
            {
                DPI.ApplyInputWidth();
                Utils.ImGui_InputUint("##inputValue", ref CFG.Current.Viewport.Viewport_Limit_Buffer_Flver_Bone);
            }
        };
    }

    public static PreferenceItem Viewport_GPU_Wait_After_Submit()
    {
        return new PreferenceItem
        {
            OrderID = 6,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Rendering,

            Title = "PREF_Viewport_GPU_Wait_After_Submit",
            Description = "PREF_Viewport_GPU_Wait_After_Submit_TT",

            Draw = () =>
            {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Viewport.Viewport_GPU_Wait_After_Submit);
            }
        };
    }

    #endregion

    #region Resource Loading
    private static readonly (LoadMemoryBudget.Profile Profile, string Name)[] LoadMemoryProfiles =
    {
        (LoadMemoryBudget.Profile.Low, "PREF_Viewport_Load_Memory_Profile_Low"),
        (LoadMemoryBudget.Profile.Balanced, "PREF_Viewport_Load_Memory_Profile_Balanced"),
        (LoadMemoryBudget.Profile.High, "PREF_Viewport_Load_Memory_Profile_High"),
        (LoadMemoryBudget.Profile.Unlimited, "PREF_Viewport_Load_Memory_Profile_Unlimited"),
        (LoadMemoryBudget.Profile.Custom, "PREF_Viewport_Load_Memory_Profile_Custom"),
    };

    public static PreferenceItem Viewport_Load_Memory_Profile()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.ResourceLoading,

            Title = "PREF_Viewport_Load_Memory_Profile",
            Description = "PREF_Viewport_Load_Memory_Profile_TT",

            Draw = () =>
            {
                var current = (LoadMemoryBudget.Profile)CFG.Current.Viewport.Viewport_Load_Memory_Profile;
                var preview = LoadMemoryProfiles.FirstOrDefault(p => p.Profile == current).Name ?? "";

                DPI.ApplyInputWidth();
                if (ImGui.BeginCombo("##inputValue", LOC.Get(preview)))
                {
                    foreach (var (profile, name) in LoadMemoryProfiles)
                    {
                        if (ImGui.Selectable(LOC.Get(name), profile == current))
                        {
                            CFG.Current.Viewport.Viewport_Load_Memory_Profile = (int)profile;
                        }

                        GUI.Tooltip(LOC.Get($"{name}_TT"));
                    }

                    ImGui.EndCombo();
                }

                // What the chosen profile comes to on this machine
                var budget = LoadMemoryBudget.BudgetBytes;
                var readers = LoadMemoryBudget.ContainerReaders;
                ImGui.TextDisabled(LOC.Get("PREF_Viewport_Load_Memory_Profile_Summary",
                    budget > 0 ? $"{budget / (1024 * 1024)} MB" : LOC.Get("PREF_Viewport_Load_Memory_No_Limit"),
                    readers > 0 ? readers.ToString() : LOC.Get("PREF_Viewport_Load_Memory_No_Limit")));
            }
        };
    }

    public static PreferenceItem Viewport_Load_Memory_Budget_MB()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.ResourceLoading,

            Title = "PREF_Viewport_Load_Memory_Budget_MB",
            Description = "PREF_Viewport_Load_Memory_Budget_MB_TT",

            Draw = () =>
            {
                ImGui.BeginDisabled(CFG.Current.Viewport.Viewport_Load_Memory_Profile != (int)LoadMemoryBudget.Profile.Custom);

                DPI.ApplyInputWidth();
                if (ImGui.InputInt("##inputValue", ref CFG.Current.Viewport.Viewport_Load_Memory_Budget_MB, 256, 1024))
                {
                    CFG.Current.Viewport.Viewport_Load_Memory_Budget_MB = Math.Max(0, CFG.Current.Viewport.Viewport_Load_Memory_Budget_MB);
                }

                ImGui.EndDisabled();
            }
        };
    }

    public static PreferenceItem Viewport_Load_Container_Readers()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.ResourceLoading,

            Title = "PREF_Viewport_Load_Container_Readers",
            Description = "PREF_Viewport_Load_Container_Readers_TT",

            Draw = () =>
            {
                ImGui.BeginDisabled(CFG.Current.Viewport.Viewport_Load_Memory_Profile != (int)LoadMemoryBudget.Profile.Custom);

                DPI.ApplyInputWidth();
                if (ImGui.InputInt("##inputValue", ref CFG.Current.Viewport.Viewport_Load_Container_Readers, 1, 4))
                {
                    CFG.Current.Viewport.Viewport_Load_Container_Readers = Math.Clamp(CFG.Current.Viewport.Viewport_Load_Container_Readers, 0, 256);
                }

                ImGui.EndDisabled();
            }
        };
    }

    #endregion

    #region Model Rendering
    public static PreferenceItem Viewport_Enable_LOD_Facesets()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.ModelRendering,

            Title = "PREF_Viewport_Enable_LOD_Facesets",
            Description = "PREF_Viewport_Enable_LOD_Facesets_TT",

            Draw = () =>
            {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Viewport.Viewport_Enable_LOD_Facesets);
            }
        };
    }

    public static PreferenceItem Viewport_Untextured_Model_Brightness()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.ModelRendering,

            Title = "PREF_Viewport_Flat_Model_Brightness",
            Description = "PREF_Viewport_Flat_Model_Brightness_TT",

            Draw = () =>
            {
                DPI.ApplyInputWidth();
                ImGui.InputFloat("##inputValue", ref CFG.Current.Viewport.Viewport_Flat_Model_Brightness);
            }
        };
    }
    public static PreferenceItem Viewport_Untextured_Model_Saturation()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.ModelRendering,

            Title = "PREF_Viewport_Flat_Model_Saturation",
            Description = "PREF_Viewport_Flat_Model_Saturation_TT",

            Draw = () =>
            {
                DPI.ApplyInputWidth();
                ImGui.InputFloat("##inputValue", ref CFG.Current.Viewport.Viewport_Flat_Model_Saturation);
            }
        };
    }

    #endregion

    #region Selection

    public static PreferenceItem Viewport_Enable_Selection_Outline()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.Selection,

            Title = "PREF_Viewport_Enable_Selection_Outline",
            Description = "PREF_Viewport_Enable_Selection_Outline_TT",

            Draw = () =>
            {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Viewport.Viewport_Enable_Selection_Outline);
            }
        };
    }
    public static PreferenceItem Viewport_Enable_Selection_Tint()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.Selection,

            Title = "PREF_Viewport_Enable_Selection_Tint",
            Description = "PREF_Viewport_Enable_Selection_Tint_TT",

            Draw = () =>
            {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Viewport.Viewport_Enable_Selection_Tint);
            }
        };
    }

    public static PreferenceItem Viewport_Enable_Selection_Dithering()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.Selection,

            Title = "PREF_Viewport_Enable_Selection_Dithering",
            Description = "PREF_Viewport_Enable_Selection_Dithering_TT",

            Draw = () =>
            {
                ImGui.Checkbox("##inputValue", ref CFG.Current.Viewport.Viewport_Enable_Selection_Dithering);
            }
        };
    }
    public static PreferenceItem Viewport_Selection_Dither_Opacity()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.Selection,

            Title = "PREF_Viewport_Selection_Dither_Opacity",
            Description = "PREF_Viewport_Selection_Dither_Opacity_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.DragFloat("##inputValue", ref CFG.Current.Viewport.Viewport_Selection_Dither_Opacity);
            }
        };
    }

    public static PreferenceItem Viewport_Frame_Distance()
    {
        return new PreferenceItem
        {
            OrderID = 5,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.Selection,

            Title = "PREF_Viewport_Frame_Distance",
            Description = "PREF_Viewport_Frame_Distance_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.DragFloat3("##inputValue", ref CFG.Current.Viewport.Viewport_Frame_Distance);
            }
        };
    }

    public static PreferenceItem Viewport_Frame_Offset()
    {
        return new PreferenceItem
        {
            OrderID = 6,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.Selection,

            Title = "PREF_Viewport_Frame_Offset",
            Description = "PREF_Viewport_Frame_Offset_TT",

            Draw = () => {
                DPI.ApplyInputWidth();
                ImGui.DragFloat3("##inputValue", ref CFG.Current.Viewport.Viewport_Frame_Offset);
            }
        };
    }

    #endregion

    #region Coloring
    public static PreferenceItem Viewport_Wireframe_Color_Variance()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Coloring,

            Title = "PREF_Viewport_Wireframe_Color_Variance",
            Description = "PREF_Viewport_Wireframe_Color_Variance_TT",

            Draw = () =>
            {
                DPI.ApplyInputWidth();
                ImGui.SliderFloat("##inputValue", ref CFG.Current.Viewport.Viewport_Wireframe_Color_Variance, 0.0f, 1.0f);
            }
        };
    }

    public static PreferenceItem GeneralColoring()
    {
        return new PreferenceItem
        {
            OrderID = 1,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Coloring,

            Title = "SYS_Blank",
            Description = "SYS_Blank",

            Draw = () =>
            {
                GUI.SimpleHeader(
                    LOC.Get("PREF_Viewport_Header_General"),
                    LOC.Get("PREF_Viewport_Header_General_TT"));

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Bg_Color")}##Viewport_Bg_Color", 
                    ref CFG.Current.Viewport.Viewport_Bg_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Selection_Outline_Color")}##Viewport_Selection_Outline_Color",
                    ref CFG.Current.Viewport.Viewport_Selection_Outline_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Selection_Tint_Color")}##Viewport_Selection_Tint_Color",
                    ref CFG.Current.Viewport.Viewport_Selection_Tint_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Untextured_Selection_Tint_Color")}##Viewport_Untextured_Selection_Tint_Color",
                    ref CFG.Current.Viewport.Viewport_Untextured_Selection_Tint_Color);


                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Selection_Tint_Strength")}##Viewport_Selection_Tint_Strength",
                    ref CFG.Current.Viewport.Viewport_Selection_Tint_Strength, 0.0f, 1.0f);

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    if (CFG.Current.Viewport.Viewport_Selection_Tint_Strength < 0.0f)
                        CFG.Current.Viewport.Viewport_Selection_Tint_Strength = 0.0f;

                    if (CFG.Current.Viewport.Viewport_Selection_Tint_Strength > 1.0f)
                        CFG.Current.Viewport.Viewport_Selection_Tint_Strength = 1.0f;
                }
            }
        };
    }

    public static PreferenceItem GizmoColoring()
    {
        return new PreferenceItem
        {
            OrderID = 2,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Coloring,

            Title = "SYS_Blank",
            Description = "SYS_Blank",

            Draw = () =>
            {
                GUI.SimpleHeader(
                    LOC.Get("PREF_Viewport_Header_Gizmo"),
                    LOC.Get("PREF_Viewport_Header_Gizmo_TT"));

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Gizmo_X_Base_Color")}##Viewport_Gizmo_X_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Gizmo_X_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Gizmo_X_Highlight_Color")}##Viewport_Gizmo_X_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Gizmo_X_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Gizmo_Y_Base_Color")}##Viewport_Gizmo_Y_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Gizmo_Y_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Gizmo_Y_Highlight_Color")}##Viewport_Gizmo_Y_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Gizmo_Y_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Gizmo_Z_Base_Color")}##Viewport_Gizmo_Z_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Gizmo_Z_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Gizmo_Z_Highlight_Color")}##Viewport_Gizmo_Z_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Gizmo_Z_Highlight_Color);
            }
        };
    }

    public static PreferenceItem PartsColoring()
    {
        return new PreferenceItem
        {
            OrderID = 3,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Coloring,

            Title = "SYS_Blank",
            Description = "SYS_Blank",

            Draw = () =>
            {
                GUI.SimpleHeader(
                    LOC.Get("PREF_Viewport_Header_Parts"),
                    LOC.Get("PREF_Viewport_Header_Parts_TT"));

                var curColor = Utils.GetDecimalColor(CFG.Current.Viewport.Viewport_Collision_Color);
                DPI.ApplyInputWidth();
                if (ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Collision_Color")}##Viewport_Collision_Color",
                    ref curColor))
                {
                    CFG.Current.Viewport.Viewport_Collision_Color = Utils.GetRgbColor(curColor);
                }

                curColor = Utils.GetDecimalColor(CFG.Current.Viewport.Viewport_High_Collision_Color);
                DPI.ApplyInputWidth();
                if (ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_High_Collision_Color")}##Viewport_High_Collision_Color",
                    ref curColor))
                {
                    CFG.Current.Viewport.Viewport_High_Collision_Color = Utils.GetRgbColor(curColor);
                }

                curColor = Utils.GetDecimalColor(CFG.Current.Viewport.Viewport_FallProtection_Collision_Color);
                DPI.ApplyInputWidth();
                if (ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_FallProtection_Collision_Color")}##Viewport_FallProtection_Collision_Color",
                    ref curColor))
                {
                    CFG.Current.Viewport.Viewport_FallProtection_Collision_Color = Utils.GetRgbColor(curColor);
                }

                curColor = Utils.GetDecimalColor(CFG.Current.Viewport.Viewport_Connect_Collision_Color);
                DPI.ApplyInputWidth();
                if (ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Connect_Collision_Color")}##Viewport_Connect_Collision_Color",
                    ref curColor))
                {
                    CFG.Current.Viewport.Viewport_Connect_Collision_Color = Utils.GetRgbColor(curColor);
                }

                curColor = Utils.GetDecimalColor(CFG.Current.Viewport.Viewport_Navmesh_Color);
                DPI.ApplyInputWidth();
                if (ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Navmesh_Color")}##Viewport_Navmesh_Color",
                    ref curColor))
                {
                    CFG.Current.Viewport.Viewport_Navmesh_Color = Utils.GetRgbColor(curColor);
                }

                curColor = Utils.GetDecimalColor(CFG.Current.Viewport.Viewport_Navmesh_Gate_Color);
                DPI.ApplyInputWidth();
                if (ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Navmesh_Gate_Color")}##Viewport_Navmesh_Gate_Color",
                    ref curColor))
                {
                    CFG.Current.Viewport.Viewport_Navmesh_Gate_Color = Utils.GetRgbColor(curColor);
                }

                GUI.SimpleHeader(
                    LOC.Get("PREF_Viewport_Header_Navmesh_Faces"),
                    LOC.Get("PREF_Viewport_Header_Navmesh_Faces_TT"));

                var faceColors = CFG.Current.Viewport.Viewport_Navmesh_Face_Colors();
                for (int i = 0; i < faceColors.Length; i++)
                {
                    curColor = Utils.GetDecimalColor(faceColors[i]);
                    DPI.ApplyInputWidth();
                    if (ImGui.ColorEdit3(
                        $"{LOC.Get("PREF_Viewport_Navmesh_Face_Color")} {i + 1}##Viewport_Navmesh_Face_Color_{i + 1}",
                        ref curColor))
                    {
                        CFG.Current.Viewport.Set_Viewport_Navmesh_Face_Color(i, Utils.GetRgbColor(curColor));
                    }
                }

                // Collision opacity is also set in the Rendering tool, beside the collision display options
                DrawCollisionHitFilterColors();
            }
        };
    }

    /// <summary>
    /// The colour (with opacity) each collision part is drawn in for its hit filter, for the selected project's game,
    /// listed from the hit filter values its MSB meta names (CollisionHitFilterColors).
    /// </summary>
    private static void DrawCollisionHitFilterColors()
    {
        GUI.SimpleHeader(
            LOC.Get("PREF_Viewport_Header_Collision_Hit_Filters"),
            LOC.Get("PREF_Viewport_Header_Collision_Hit_Filters_TT"));

        if (ImGui.Checkbox($"{LOC.Get("PREF_Viewport_Collision_Color_By_Hit_Filter")}##Viewport_Collision_Color_By_Hit_Filter",
            ref CFG.Current.Viewport.Viewport_Collision_Color_By_Hit_Filter))
        {
            CollisionHitFilterColors.Changed();
        }
        GUI.Tooltip(LOC.Get("PREF_Viewport_Collision_Color_By_Hit_Filter_TT"));

        DPI.ApplyInputWidth();
        ImGui.SliderFloat($"{LOC.Get("PREF_Viewport_Collision_Opacity")}##Viewport_Collision_Opacity",
            ref CFG.Current.Viewport.Viewport_Collision_Opacity, 0.0f, 1.0f);
        GUI.Tooltip(LOC.Get("PREF_Viewport_Collision_Opacity_TT"));

        var project = Smithbox.Orchestrator?.SelectedProject;
        var options = GetHitFilterOptions(project);

        if (options.Count == 0)
        {
            GUI.WrappedText(LOC.Get("PREF_Viewport_Collision_Hit_Filter_No_Project"));
            return;
        }

        var game = project.Descriptor.ProjectType.ToString();

        ImGui.BeginDisabled(!CFG.Current.Viewport.Viewport_Collision_Color_By_Hit_Filter);

        foreach (var (id, name) in options)
        {
            var color = CollisionHitFilterColors.Get(game, id);

            DPI.ApplyInputWidth();
            if (ImGui.ColorEdit4($"{id}: {name}##Viewport_Collision_Hit_Filter_{id}", ref color,
                ImGuiColorEditFlags.AlphaBar | ImGuiColorEditFlags.AlphaPreviewHalf))
            {
                CollisionHitFilterColors.Set(game, id, color);
            }
        }

        if (ImGui.Button($"{LOC.Get("PREF_Viewport_Collision_Hit_Filter_Reset_All")}##Viewport_Collision_Hit_Filter_Reset_All"))
        {
            foreach (var (id, _) in options)
            {
                CollisionHitFilterColors.Reset(game, id);
            }
        }
        GUI.Tooltip(LOC.Get("PREF_Viewport_Collision_Hit_Filter_Reset_All_TT"));

        ImGui.EndDisabled();
    }

    /// <summary>
    /// The hit filter values of the project's game and their names: the enum its collision part meta gives the
    /// HitFilterID field. DS2's meta has none, so its values come from the format's own enum.
    /// </summary>
    private static List<(int ID, string Name)> GetHitFilterOptions(ProjectEntry project)
    {
        if (project == null)
            return new();

        if (project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
        {
            return Enum.GetValues<SoulsFormats.MSB2.HitFilterType>()
                .Select(e => ((int)e, e.ToString().Replace('_', ' ')))
                .OrderBy(e => e.Item1)
                .ToList();
        }

        var metas = project.Handler?.MapData?.Meta?._MsbMetas;

        if (metas == null || !metas.TryGetValue("Part_Collision", out var meta))
            return new();

        var enumName = meta.Fields.TryGetValue("HitFilterID", out var field) ? field.EnumType : null;

        if (enumName == null || !meta.EnumList.TryGetValue(enumName, out var hitFilters))
            return new();

        var options = new List<(int ID, string Name)>();
        foreach (var (key, name) in hitFilters.Values)
        {
            if (int.TryParse(key, out var id))
                options.Add((id, name));
        }

        return options.OrderBy(e => e.ID).ToList();
    }

    public static PreferenceItem WireframeColoring()
    {
        return new PreferenceItem
        {
            OrderID = 4,
            Category = PreferenceCategory.Viewport,
            Spacer = true,
            InlineName = false,

            Section = SectionCategory.Coloring,

            Title = "SYS_Blank",
            Description = "SYS_Blank",

            Draw = () =>
            {
                GUI.SimpleHeader(
                    LOC.Get("PREF_Viewport_Header_Wireframes"),
                    LOC.Get("PREF_Viewport_Header_Wireframes_TT"));

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Box_Region_Base_Color")}##Viewport_Box_Region_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Box_Region_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Box_Region_Highlight_Color")}##Viewport_Box_Region_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Box_Region_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Cylinder_Region_Base_Color")}##Viewport_Cylinder_Region_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Cylinder_Region_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Cylinder_Region_Highlight_Color")}##Viewport_Cylinder_Region_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Cylinder_Region_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Sphere_Region_Base_Color")}##Viewport_Sphere_Region_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Sphere_Region_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Sphere_Region_Highlight_Color")}##Viewport_Sphere_Region_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Sphere_Region_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Point_Region_Base_Color")}##Viewport_Point_Region_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Point_Region_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Point_Region_Highlight_Color")}##Viewport_Point_Region_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Point_Region_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Light_Probe_Base_Color")}##GFX_Renderable_LightProbeSphere_BaseColor",
                    ref CFG.Current.Graphics.GFX_Renderable_LightProbeSphere_BaseColor);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Light_Probe_Highlight_Color")}##GFX_Renderable_LightProbeSphere_HighlightColor",
                    ref CFG.Current.Graphics.GFX_Renderable_LightProbeSphere_HighlightColor);

                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Region_Selection_Fill_Alpha")}##Viewport_Region_Selection_Fill_Alpha",
                    ref CFG.Current.Viewport.Viewport_Region_Selection_Fill_Alpha, 1.0f, 1.0f, 100.0f);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Dummy_Polygon_Base_Color")}##Viewport_Dummy_Polygon_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Dummy_Polygon_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Dummy_Polygon_Highlight_Color")}##Viewport_Dummy_Polygon_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Dummy_Polygon_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Dummy_Polygon_Alpha")}##Viewport_Dummy_Polygon_Alpha",
                    ref CFG.Current.Viewport.Viewport_Dummy_Polygon_Alpha, 1.0f, 1.0f, 100.0f);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Bone_Marker_Base_Color")}##Viewport_Bone_Marker_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Bone_Marker_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Bone_Marker_Highlight_Color")}##Viewport_Bone_Marker_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Bone_Marker_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Bone_Marker_Alpha")}##Viewport_Bone_Marker_Alpha",
                    ref CFG.Current.Viewport.Viewport_Bone_Marker_Alpha, 1.0f, 1.0f, 100.0f);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Character_Marker_Base_Color")}##Viewport_Character_Marker_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Character_Marker_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Character_Marker_Highlight_Color")}##Viewport_Character_Marker_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Character_Marker_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Character_Marker_Alpha")}##Viewport_Character_Marker_Alpha",
                    ref CFG.Current.Viewport.Viewport_Character_Marker_Alpha, 1.0f, 1.0f, 100.0f);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Object_Marker_Base_Color")}##Viewport_Object_Marker_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Object_Marker_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Object_Marker_Highlight_Color")}##Viewport_Object_Marker_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Object_Marker_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Object_Marker_Alpha")}##Viewport_Object_Marker_Alpha",
                    ref CFG.Current.Viewport.Viewport_Object_Marker_Alpha, 1.0f, 1.0f, 100.0f);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Player_Marker_Base_Color")}##Viewport_Player_Marker_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Player_Marker_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Player_Marker_Highlight_Color")}##Viewport_Player_Marker_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Player_Marker_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Player_Marker_Alpha")}##Viewport_Player_Marker_Alpha",
                    ref CFG.Current.Viewport.Viewport_Player_Marker_Alpha, 1.0f, 1.0f, 100.0f);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Other_Marker_Base_Color")}##Viewport_Other_Marker_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Other_Marker_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Other_Marker_Highlight_Color")}##Viewport_Other_Marker_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Other_Marker_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.DragFloat(
                    $"{LOC.Get("PREF_Viewport_Other_Marker_Alpha")}##Viewport_Other_Marker_Alpha",
                    ref CFG.Current.Viewport.Viewport_Other_Marker_Alpha, 1.0f, 1.0f, 100.0f);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Point_Light_Highlight_Color")}##Viewport_Point_Light_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Point_Light_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Spot_Light_Highlight_Color")}##Viewport_Splot_Light_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Spot_Light_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Directional_Light_Highlight_Color")}##Viewport_Directional_Light_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Directional_Light_Highlight_Color);

                // Light intensity scale is set in the Rendering tool, where it can follow the map's exposure

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Auto_Invade_Marker_Base_Color")}##Viewport_Auto_Invade_Marker_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Auto_Invade_Marker_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Auto_Invade_Marker_Highlight_Color")}##Viewport_Auto_Invade_Marker_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Auto_Invade_Marker_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_MultiPlayer_Wall_Base_Color")}##Viewport_MultiPlayer_Wall_Base_Color",
                    ref CFG.Current.Viewport.Viewport_MultiPlayer_Wall_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_MultiPlayer_Wall_Highlight_Color")}##Viewport_MultiPlayer_Wall_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_MultiPlayer_Wall_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Map_Limit_Wall_Base_Color")}##Viewport_Map_Limit_Wall_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Map_Limit_Wall_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Fog_Volume_Base_Color")}##Viewport_Fog_Volume_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Fog_Volume_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Fog_Volume_Highlight_Color")}##Viewport_Fog_Volume_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Fog_Volume_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Map_Limit_Wall_Highlight_Color")}##Viewport_Map_Limit_Wall_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Map_Limit_Wall_Highlight_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Level_Connector_Marker_Base_Color")}##Viewport_Level_Connector_Marker_Base_Color",
                    ref CFG.Current.Viewport.Viewport_Level_Connector_Marker_Base_Color);

                DPI.ApplyInputWidth();
                ImGui.ColorEdit3(
                    $"{LOC.Get("PREF_Viewport_Level_Connector_Marker_Highlight_Color")}##Viewport_Level_Connector_Marker_Highlight_Color",
                    ref CFG.Current.Viewport.Viewport_Level_Connector_Marker_Highlight_Color);
            }
        };
    }

    #endregion

    #region Viewport Filter Preset

    public static PreferenceItem ViewportFilterPresetBuilder()
    {
        return new PreferenceItem
        {
            OrderID = 0,
            Category = PreferenceCategory.Viewport,
            Spacer = true,

            Section = SectionCategory.FilterPresets,

            Title = "SYS_Blank",
            Description = "SYS_Blank",

            Draw = () =>
            {
                void ViewportFilterPresetEditor(int id, RenderFilterPreset preset)
                {
                    ImGui.PushID($"Preset {id}##PresetEdit");

                    GUI.SimpleHeader(
                        LOC.Get("PREF_FilterPreset_Header", id),
                        LOC.Get("PREF_FilterPreset_Header_TT"));

                    ImGui.TextUnformatted(LOC.Get("PREF_FilerPreset_Name"));
                    var nameInput = preset.Name;
                    DPI.ApplyInputWidth();
                    ImGui.InputText("##PresetName", ref nameInput, 32);
                    if (ImGui.IsItemDeactivatedAfterEdit())
                        preset.Name = nameInput;

                    ImGui.TextUnformatted("");

                    const int columns = 6;

                    ImGui.TextUnformatted(LOC.Get("PREF_FilterPreset_Filters_to_Set"));

                    if (ImGui.BeginTable("RenderFilterTable", columns, ImGuiTableFlags.SizingFixedFit))
                    {
                        int columnIndex = 0;

                        foreach (RenderFilter e in Enum.GetValues(typeof(RenderFilter)))
                        {
                            if (columnIndex == 0)
                                ImGui.TableNextRow();

                            ImGui.TableSetColumnIndex(columnIndex);

                            bool ticked = preset.Filters.HasFlag(e);

                            var displayName = LOC.Get(e.GetDisplayName());

                            // Use hidden label to avoid text affecting layout width
                            if (ImGui.Checkbox($"##{e}", ref ticked))
                            {
                                if (ticked)
                                    preset.Filters |= e;
                                else
                                    preset.Filters &= ~e;
                            }

                            // Draw label next to checkbox
                            ImGui.SameLine();
                            ImGui.TextUnformatted(displayName);

                            columnIndex = (columnIndex + 1) % columns;
                        }

                        ImGui.TextUnformatted("");

                        ImGui.EndTable();
                    }

                    ImGui.PopID();
                }

                ImGui.Text(LOC.Get("PREF_FilterPreset_Configure_Filters"));

                ViewportFilterPresetEditor(1, CFG.Current.Viewport.Viewport_Filter_Preset_1);
                ViewportFilterPresetEditor(2, CFG.Current.Viewport.Viewport_Filter_Preset_2);
                ViewportFilterPresetEditor(3, CFG.Current.Viewport.Viewport_Filter_Preset_3);
                ViewportFilterPresetEditor(4, CFG.Current.Viewport.Viewport_Filter_Preset_4);
                ViewportFilterPresetEditor(5, CFG.Current.Viewport.Viewport_Filter_Preset_5);
                ViewportFilterPresetEditor(6, CFG.Current.Viewport.Viewport_Filter_Preset_6);
            }
        };
    }
    #endregion
}