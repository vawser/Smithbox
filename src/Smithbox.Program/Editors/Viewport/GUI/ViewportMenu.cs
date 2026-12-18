using Hexa.NET.ImGui;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using StudioCore.Application;
using StudioCore.Editors.AnimationEditor;
using StudioCore.Editors.BehaviorEditor;
using StudioCore.Editors.Common;
using StudioCore.Editors.CutsceneEditor;
using StudioCore.Editors.FaceGenEditor;
using StudioCore.Editors.FxEditor;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.LuaEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.ProjectileEditor;
using StudioCore.Editors.TimeActEditor;
using StudioCore.Keybinds;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Numerics;
using Veldrid;

namespace StudioCore.Editors.Viewport;

public class ViewportMenu
{
    public IUniverse Owner;
    public VulkanViewport Parent;

    public ViewportMenu(VulkanViewport parent)
    {
        Parent = parent;
        Owner = parent.Owner;
    }

    public void Draw()
    {
        ImGui.BeginMenuBar();

        CogMenu();

        // Filter Buttons
        ImGui.Separator();

        if (Owner is MapUniverse mapUniverse)
        {
            mapUniverse.View.Editor.QuickActionBar();
        }
        if (Owner is ModelUniverse modelUniverse)
        {
            modelUniverse.View.ViewportFilters.QuickActionBar();
        }
        if (Owner is TimeActUniverse timeActUniverse)
        {
            timeActUniverse.View.ViewportFilters.QuickActionBar();
        }
        if (Owner is AnimationUniverse animationUniverse)
        {
            animationUniverse.View.ViewportControls.QuickActionBar();
        }
        if (Owner is CutsceneUniverse cutsceneUniverse)
        {
            cutsceneUniverse.View.ViewportControls.QuickActionBar();
        }
        if (Owner is BehaviorUniverse behaviorUniverse)
        {
            behaviorUniverse.Viewer?.QuickActionBar();
        }
        if (Owner is GparamUniverse gparamUniverse)
        {
            gparamUniverse.View.ViewportWindow?.QuickActionBar();
        }
        if (Owner is FxUniverse fxUniverse)
        {
            fxUniverse.View.ViewportControls?.QuickActionBar();
        }
        if (Owner is ProjectileUniverse projectileUniverse)
        {
            projectileUniverse.View.ViewportControls?.QuickActionBar();
        }
        if (Owner is FaceGenUniverse faceGenUniverse)
        {
            faceGenUniverse.View.ViewportWindow?.QuickActionBar();
        }
        if (Owner is LuaUniverse luaUniverse)
        {
            luaUniverse.Controls?.QuickActionBar();
        }

        // Render Mode Buttons
        ImGui.Separator();

        if (CFG.Current.Viewport.Viewport_Render_Mode == 0)
        {
            if (ImGui.Button($"{Icons.PuzzlePiece}##editorMode", DPI.IconButtonSize))
            {
                CFG.Current.Viewport.Viewport_Render_Mode = (int)ViewportRenderMode.Game; // Reversed since it should display the mode it is in, whilst switching if clicked
            }
            GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Render_Mode_Editor_TT"));
        }
        else
        {
            if (ImGui.Button($"{Icons.Globe}##gameMode", DPI.IconButtonSize))
            {
                CFG.Current.Viewport.Viewport_Render_Mode = (int)ViewportRenderMode.Editor; // Reversed since it should display the mode it is in, whilst switching if clicked
            }
            GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Render_Mode_Game_TT"));
        }

        // Control Hint Button
        ImGui.Separator();

        ControlsHint();

        ImGui.EndMenuBar();
    }

    private void CogMenu()
    {
        if (ImGui.Button($"{Icons.Cogs}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("viewportCogMenu");
        }

        if (ImGui.BeginPopupContextItem($@"viewportCogMenu"))
        {
            // FX Editor: its playback actions and preview toggles come first, then its submenus
            if (Owner is FxUniverse fxUniverse)
            {
                fxUniverse.View.ViewportControls?.DisplayMenu();
            }

            // Projectile Editor: its playback actions and toggles come first, then its display submenus
            if (Owner is ProjectileUniverse projectileUniverse)
            {
                projectileUniverse.View.ViewportControls?.DisplayMenu();
            }

            // FaceGen Editor: its camera actions and toggles come first, then its turntable and body submenus
            if (Owner is FaceGenUniverse faceGenUniverse)
            {
                faceGenUniverse.View.ViewportWindow?.DisplayMenu();
            }

            // Lua Editor: its simulation and first person actions and toggles come first, then its display submenus
            if (Owner is LuaUniverse luaUniverse)
            {
                luaUniverse.Controls?.DisplayMenu();
            }

            OverlayMenu();
            GizmoMenu();

            // Gparam Editor
            if (Owner is GparamUniverse gparamUniverse)
            {
                gparamUniverse.View.ViewportWindow?.DisplayMenu();
            }

            // Map Editor
            if (Owner is MapUniverse mapUniverse)
            {
                mapUniverse.View.Editor.FilterMenu();
            }

            // Model Editor
            if (Owner is ModelUniverse modelUniverse)
            {
                modelUniverse.View.ViewportFilters.Display();
            }

            // Time Act Editor
            if (Owner is TimeActUniverse timeActUniverse)
            {
                timeActUniverse.View.ViewportFilters.Display();
            }

            // Animation Editor
            if (Owner is AnimationUniverse animationUniverse)
            {
                animationUniverse.View.ViewportControls.DisplayMenu();
            }

            // Cutscene Editor
            if (Owner is CutsceneUniverse cutsceneUniverse)
            {
                cutsceneUniverse.View.ViewportControls.DisplayMenu();
            }

            // Behavior Editor
            if (Owner is BehaviorUniverse behaviorUniverse)
            {
                behaviorUniverse.Viewer?.DisplayMenu();
            }

            RenderingMenu();
            SettingsMenu();

            ImGui.EndPopup();
        }
    }

    private void ControlsHint()
    {
        if (ImGui.Button($"{Icons.QuestionCircle}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("controlHintMenu");
        }

        if (ImGui.BeginPopupContextItem($@"controlHintMenu"))
        {
            if (Parent.ViewportCamera.ViewMode is ViewMode.Perspective)
            {
                ImGui.Text(LOC.Get("VIEWPORT_Overlay_Perspective_Controls"));
            }

            if (Parent.ViewportCamera.ViewMode is ViewMode.Orthographic or ViewMode.Oblique)
            {
                ImGui.Text(LOC.Get("VIEWPORT_Overlay_OrthoOblique_Controls"));
            }

            ImGui.EndPopup();
        }
    }

    public void OverlayMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Overlay")}##overlayMenuHeader"))
        {
            // Controls
            ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Toggle_Controls")}##controlsToggle", ref CFG.Current.Viewport.Viewport_DisplayControls);
            GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Toggle_Controls_TT"));

            // Profiling
            ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Toggle_Profiling")}##profilingToggle", ref CFG.Current.Viewport.Viewport_Display_Profiling);
            GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Toggle_Profiling_TT"));

            if (Owner is MapUniverse mapUniverse)
            {
                // Active Map
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Toggle_Active_Map")}##activeMapToggle", ref CFG.Current.Viewport.Viewport_DisplayActiveMap);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Toggle_Active_Map_TT"));

                // Translation Increment
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Toggle_Translation_Increment")}##translationIncrementToggle", ref CFG.Current.Viewport.Viewport_DisplayTranslationIncrement);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Toggle_Translation_Increment_TT"));

                // Rotation Increment
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Toggle_Rotation_Increment")}##rotationIncrementToggle", ref CFG.Current.Viewport.Viewport_DisplayRotationIncrement);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Toggle_Rotation_Increment_TT"));

                // Quick View Tooltip
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Toggle_Viewport_Tooltip")}##viewportTooltipToggle", ref CFG.Current.MapEditor.QuickView_DisplayTooltip);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Toggle_Viewport_Tooltip_TT"));

                // Compass
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Toggle_Compass")}##compassToggle", ref CFG.Current.Viewport.DisplayCompass);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Toggle_Compass_TT"));
            }

            ImGui.EndMenu();
        }
    }

    public void GizmoMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Gizmos")}##gizmosMenuHeader"))
        {
            GizmoState.OnMenu(Parent);

            ImGui.EndMenu();
        }
    }


    public void RenderingMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Rendering")}##renderingMenu"))
        {
            // General
            if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Rendering_General")}##renderingMenu_General"))
            {
                // Toggle Rendering
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Enable_Rendering")}##renderToggle", ref CFG.Current.Viewport.Viewport_Enable_Rendering);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Enable_Rendering_TT"));

                // Toggle Texturing
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Enable_Texturing")}##textureToggle", ref CFG.Current.Viewport.Viewport_Enable_Texturing);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Enable_Texturing_TT"));

                // Toggle Culling
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Enable_Culling")}##cullingToggle", ref CFG.Current.Viewport.Viewport_Enable_Culling);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Enable_Culling_TT"));

                // Toggle Depth Prepass (read in Game mode only)
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Depth_Prepass")}##depthPrepassToggle", ref CFG.Current.Viewport.Viewport_Depth_Prepass);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Depth_Prepass_TT"));

                // The same switches as the Rendering tool's tabs; the pipeline reads them every frame. GI and map
                // lighting are only offered where the viewport has them (AC6, ER, NR). Editor mode overrides them all,
                // so they are shown but can't be changed there.
                var pipeline = Parent.ViewPipeline;

                // Disabled items show no tooltip, so say why they're greyed out
                if (!RenderMode.IsGame)
                {
                    ImGui.TextDisabled(LOC.Get("VIEWPORT_Menubar_Setting_Game_Mode_Only"));
                }
                else if (pipeline?.MapLightsOnly == true)
                {
                    // GI, map lighting and shadows are all left off there (GparamProfile.MapLightsOnly)
                    ImGui.TextDisabled(LOC.Get("VIEWPORT_Menubar_Setting_Map_Lights_Only"));
                }

                ImGui.BeginDisabled(!RenderMode.IsGame || pipeline?.MapLightsOnly == true);

                if (pipeline?.UseIrradianceVolumes == true)
                {
                    ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Enable_Global_Illumination")}##giToggle", ref CFG.Current.Viewport.Viewport_GI_Enable);
                    GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Enable_Global_Illumination_TT"));
                }

                if (pipeline?.UseMapLighting == true)
                {
                    ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Enable_Lighting")}##lightingToggle", ref CFG.Current.Viewport.Viewport_Map_Lighting);
                    GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Enable_Lighting_TT"));
                }

                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Enable_Shadows")}##shadowsToggle", ref CFG.Current.Viewport.Viewport_Shadows);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Enable_Shadows_TT"));

                ImGui.EndDisabled();

                if (Owner is MapUniverse mapUniverse)
                {
                    ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Enable_Model_Masks")}##modelMaskToggle", ref CFG.Current.Viewport.Viewport_Enable_Model_Masks);
                    GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Enable_Model_Masks_TT"));
                }

                ImGui.EndMenu();
            }

            // Render Mode
            if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Rendering_RenderMode")}##renderModeMenu"))
            {
                var mode = RenderMode.Current;

                var editorMode = mode == ViewportRenderMode.Editor;
                var gameMode = mode == ViewportRenderMode.Game;

                // Editor Mode
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Render_Mode_Editor")}##renderModeEditor", ref editorMode);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.Viewport.Viewport_Render_Mode = (int)ViewportRenderMode.Editor;
                }
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Render_Mode_Editor_TT"));

                // Game Mode
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Render_Mode_Game")}##renderModeGame", ref gameMode);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.Viewport.Viewport_Render_Mode = (int)ViewportRenderMode.Game;
                }
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Render_Mode_Game_TT"));

                ImGui.EndMenu();
            }

            // Texture Mode
            if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Rendering_TextureMode")}##textureModeMenu"))
            {
                var texturing = RenderMode.Texturing;

                var diffuseMode = texturing == ViewportTexturingMode.Diffuse;
                var normalMode = texturing == ViewportTexturingMode.Normal;

                // Diffuse Mode
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Texturing_Diffuse")}##texturingDiffuse", ref diffuseMode);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.Viewport.Viewport_Texturing_Mode = (int)ViewportTexturingMode.Diffuse;
                }
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Texturing_Diffuse_TT"));

                // Normal Mode
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Texturing_Normal")}##texturingNormal", ref normalMode);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.Viewport.Viewport_Texturing_Mode = (int)ViewportTexturingMode.Normal;
                }
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Texturing_Normal_TT"));

                ImGui.EndMenu();
            }

            // Wireframe Mode
            if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Rendering_WireframeMode")}##wireframeModeMenu"))
            {
                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Wireframe")}##wireframeToggle", ref CFG.Current.Viewport.Viewport_Wireframe_Enable);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_TT"));

                ImGui.Checkbox($"{LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Only")}##wireframeOnly", ref CFG.Current.Viewport.Viewport_Wireframe_Only);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Only_TT"));

                ImGui.ColorEdit3($"{LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Color")}##wireframeColor",
                    ref CFG.Current.Viewport.Viewport_Wireframe_Line_Color);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Color_TT"));

                ImGui.SliderFloat($"{LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Opacity")}##wireframeOpacity",
                    ref CFG.Current.Viewport.Viewport_Wireframe_Line_Opacity, 0.0f, 1.0f);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Opacity_TT"));

                ImGui.SliderFloat($"{LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Width")}##wireframeWidth",
                    ref CFG.Current.Viewport.Viewport_Wireframe_Line_Width, 0.5f, 8.0f);
                GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Wireframe_Width_TT"));

                ImGui.EndMenu();
            }

            ImGui.EndMenu();
        }
    }

    public void SettingsMenu()
    {
        if (Owner is AnimationUniverse animationUniverse)
        {
            return;
        }

        if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Settings")}##settingsMenuHeader"))
        {
            if (Owner is MapUniverse mapUniverse)
            {
                if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Quick_View")}##viewportTooltipMenuHeader"))
                {
                    mapUniverse.View.AutomaticPreviewTool.HandleQuickViewProperties();

                    ImGui.EndMenu();
                }

                if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Placement_Orb")}##placementOrbMenuHeader"))
                {
                    ImGui.DragFloat(
                        $"{LOC.Get("VIEWPORT_Menubar_Setting_Orb_Distance")}##orbDistance", 
                        ref CFG.Current.MapEditor.PlacementOrb_Distance, 0.1f, 1f, 100f);

                    GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Orb_Distance_TT"));

                    ImGui.EndMenu();
                }

                if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Compass")}##compassMenuHeader"))
                {
                    ImGui.DragInt(
                        $"{LOC.Get("VIEWPORT_Menubar_Setting_Compass_Size")}##compassSize",
                        ref CFG.Current.Viewport.CompassSize, 1, 16, 512);

                    GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Compass_Size_TT"));

                    ImGui.DragFloat(
                        $"{LOC.Get("VIEWPORT_Menubar_Setting_Compass_North_Offset")}##compassNorthOffset",
                        ref CFG.Current.Viewport.CompassNorthOffset, 0.1f, -360.0f, 360f);

                    GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Compass_North_Offset_TT"));

                    ImGui.EndMenu();
                }
            }

            if (Owner is ModelUniverse modelUniverse)
            {
                ModelSettingsMenu(modelUniverse.View.ViewportWindow.UpdateDisplayNodes);
            }

            if (Owner is TimeActUniverse timeActUniverse)
            {
                ModelSettingsMenu(timeActUniverse.View.ViewportWindow.UpdateDisplayNodes);
            }



            ImGui.EndMenu();
        }
    }

    private void ModelSettingsMenu(Action updateDisplayNodes)
    {
        // Viewport Refresh
        if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Viewport_Refresh")}##viewportRefresh"))
        {
            // Live Preview
            ImGui.Checkbox($"{LOC.Get("MODEL_Editor_Viewport_Live_Preview")}", ref CFG.Current.ModelEditor.ModelEditor_Viewport_Live_Preview);
            GUI.Tooltip($"{LOC.Get("MODEL_Editor_Viewport_Live_Preview_TT")}");

            ImGui.EndMenu();
        }

        // Display Nodes
        if (ImGui.BeginMenu($"{LOC.Get("VIEWPORT_Menubar_Header_Display_Nodes")}##displayNodeMenuHeader"))
        {
            ImGui.DragFloat(
                $"{LOC.Get("VIEWPORT_Menubar_Setting_Dummy_Size")}##dummyMeshSize",
                ref CFG.Current.Viewport.DummyMeshSize, 0.1f, 0.0001f, 1f);

            GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Dummy_Size_TT"));

            if(ImGui.IsItemDeactivatedAfterEdit())
            {
                RenderableHelper.UpdateProxySizes();
                updateDisplayNodes();
            }

            ImGui.DragFloat(
                $"{LOC.Get("VIEWPORT_Menubar_Setting_Node_Size")}##nodeMeshSize",
                ref CFG.Current.Viewport.NodeMeshSize, 0.1f, 0.0001f, 1f);

            GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Node_Size_TT"));

            if (ImGui.IsItemDeactivatedAfterEdit())
            {
                RenderableHelper.UpdateProxySizes();
                updateDisplayNodes();
            }

            ImGui.DragFloat(
                $"{LOC.Get("VIEWPORT_Menubar_Setting_Label_Scale")}##labelScale",
                ref CFG.Current.ModelEditor.ModelEditor_LabelScale, 0.05f, 0.25f, 5f);

            GUI.Tooltip(LOC.Get("VIEWPORT_Menubar_Setting_Label_Scale_TT"));

            ImGui.EndMenu();
        }
    }
}
