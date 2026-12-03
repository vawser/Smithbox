#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;

namespace StudioCore.Editors.AnimationEditor;

/// <summary>
/// The Animation Editor's part of the shared viewport menubar: the quick action bar (on/off icons for the mesh, the
/// skeleton overlay and root motion, and Frame Character) and the cog menu's Display menu. Both change the same
/// settings as the Configuration tool, which keeps them all too.
/// </summary>
public class AnimationViewportControls
{
    private readonly AnimationEditorView View;

    // The opacity the mesh toggle brings back (not saved: a hidden mesh comes back opaque in a new session)
    private float ShownOpacity = 1f;

    public AnimationViewportControls(AnimationEditorView view)
    {
        View = view;
    }

    // ---- quick action bar

    public void QuickActionBar()
    {
        var cfg = CFG.Current.Interface;
        var skeleton = cfg.Interface_AnimationEditor_Skeleton;

        // Mesh: opacity 0 hides it, and the toggle brings back the opacity it had
        var meshShown = cfg.Interface_AnimationEditor_Mesh_Opacity > 0f;
        if (AnimationQuickBar.Toggle(Icons.Cube, "animationViewportMesh", ref meshShown, LOC.Get("ANIM_Viewport_Mesh_Toggle_TT")))
            SetMeshShown(meshShown);

        AnimationQuickBar.Toggle(Icons.Male, "animationViewportSkeleton",
            ref cfg.Interface_AnimationEditor_Skeleton, LOC.Get("ANIM_Viewport_Show_Skeleton_TT"));

        // The overlay's parts are drawn with the skeleton only
        AnimationQuickBar.Toggle(Icons.DotCircleO, "animationViewportJoints",
            ref cfg.Interface_AnimationEditor_Skeleton_Joints, LOC.Get("ANIM_Viewport_Show_Joints_TT"), skeleton);

        AnimationQuickBar.Toggle(Icons.Random, "animationViewportBoneTrail",
            ref cfg.Interface_AnimationEditor_Bone_Trail, LOC.Get("ANIM_Bone_Trail_TT"), skeleton);

        AnimationQuickBar.Toggle(Icons.Clone, "animationViewportOnionSkin",
            ref cfg.Interface_AnimationEditor_Onion_Skin, LOC.Get("ANIM_Onion_Skin_TT"), skeleton);

        AnimationQuickBar.Toggle(Icons.Road, "animationViewportRootPath",
            ref cfg.Interface_AnimationEditor_Root_Path, LOC.Get("ANIM_Viewport_Show_Root_Path_TT"));

        AnimationQuickBar.Toggle(Icons.LocationArrow, "animationViewportTravel",
            ref cfg.Interface_AnimationEditor_Apply_Root_Motion, LOC.Get("ANIM_Viewport_Apply_Root_Motion_TT"));

        ImGui.Separator();

        if (AnimationQuickBar.Button(Icons.Crosshairs, "animationViewportFrame", LOC.Get("ANIM_Playback_Frame_Character_TT"),
                View.Bank.Character != null))
            View.ViewportWindow.FrameCharacter();
    }

    private void SetMeshShown(bool shown)
    {
        var cfg = CFG.Current.Interface;

        if (shown)
        {
            cfg.Interface_AnimationEditor_Mesh_Opacity = ShownOpacity > 0f ? ShownOpacity : 1f;
        }
        else
        {
            ShownOpacity = cfg.Interface_AnimationEditor_Mesh_Opacity;
            cfg.Interface_AnimationEditor_Mesh_Opacity = 0f;
        }
    }

    // ---- cog menu

    /// <summary>The viewport cog menu's Display menu: the mesh, the skeleton overlay, root motion and Compare With</summary>
    public void DisplayMenu()
    {
        if (!ImGui.BeginMenu($"{LOC.Get("ANIM_Viewport_Display_Menu")}##animationViewportDisplayMenu"))
            return;

        var cfg = CFG.Current.Interface;
        var width = 160 * DPI.UIScale();

        // Mesh
        if (ImGui.MenuItem($"{LOC.Get("ANIM_Playback_Frame_Character")}##animationViewportFrameMenu", "", false, View.Bank.Character != null))
            View.ViewportWindow.FrameCharacter();
        GUI.Tooltip(LOC.Get("ANIM_Playback_Frame_Character_TT"));

        ImGui.Separator();

        if (ImGui.BeginMenu($"{LOC.Get("ANIM_Config_Mesh_Header")}##animationViewportMeshMenu"))
        {
            ImGui.SetNextItemWidth(width);
            ImGui.SliderFloat($"{LOC.Get("ANIM_Viewport_Mesh_Opacity")}##animationViewportMeshOpacity",
                ref cfg.Interface_AnimationEditor_Mesh_Opacity, 0f, 1f, "%.2f");
            GUI.Tooltip(LOC.Get("ANIM_Viewport_Mesh_Opacity_TT"));

            ImGui.EndMenu();
        }

        // Skeleton
        if (ImGui.BeginMenu($"{LOC.Get("ANIM_Config_Skeleton_Header")}##animationViewportSkeletonMenu"))
        {
            AnimationQuickBar.Checkbox("ANIM_Menu_Show_Skeleton", "animationViewportSkeletonMenuToggle",
                ref cfg.Interface_AnimationEditor_Skeleton, "ANIM_Viewport_Show_Skeleton_TT");

            ImGui.BeginDisabled(!cfg.Interface_AnimationEditor_Skeleton);

            AnimationQuickBar.Checkbox("ANIM_Viewport_Show_Joints", "animationViewportJointsMenu",
                ref cfg.Interface_AnimationEditor_Skeleton_Joints, "ANIM_Viewport_Show_Joints_TT");

            AnimationQuickBar.Checkbox("ANIM_Bone_Trail", "animationViewportBoneTrailMenu",
                ref cfg.Interface_AnimationEditor_Bone_Trail, "ANIM_Bone_Trail_TT");

            AnimationQuickBar.Checkbox("ANIM_Onion_Skin", "animationViewportOnionSkinMenu",
                ref cfg.Interface_AnimationEditor_Onion_Skin, "ANIM_Onion_Skin_TT");

            ImGui.Separator();

            ImGui.SetNextItemWidth(width);
            ImGui.SliderFloat($"{LOC.Get("ANIM_Viewport_Joint_Size")}##animationViewportJointSize",
                ref cfg.Interface_AnimationEditor_Joint_Size, 0.25f, 4f, "%.2fx");
            GUI.Tooltip(LOC.Get("ANIM_Viewport_Joint_Size_TT"));

            ImGui.BeginDisabled(!cfg.Interface_AnimationEditor_Onion_Skin);

            ImGui.SetNextItemWidth(width);
            ImGui.SliderInt($"{LOC.Get("ANIM_Onion_Count")}##animationViewportOnionCount",
                ref cfg.Interface_AnimationEditor_Onion_Count, 1, AnimationSkeletonOverlay.MaxOnion);
            GUI.Tooltip(LOC.Get("ANIM_Onion_Count_TT"));

            ImGui.SetNextItemWidth(width);
            ImGui.SliderInt($"{LOC.Get("ANIM_Onion_Step")}##animationViewportOnionStep",
                ref cfg.Interface_AnimationEditor_Onion_Step, 1, 30);
            GUI.Tooltip(LOC.Get("ANIM_Onion_Step_TT"));

            ImGui.EndDisabled();
            ImGui.EndDisabled();

            ImGui.EndMenu();
        }

        // Root motion
        if (ImGui.BeginMenu($"{LOC.Get("ANIM_Config_Root_Header")}##animationViewportRootMenu"))
        {
            AnimationQuickBar.Checkbox("ANIM_Viewport_Show_Root_Path", "animationViewportRootPathMenu",
                ref cfg.Interface_AnimationEditor_Root_Path, "ANIM_Viewport_Show_Root_Path_TT");

            AnimationQuickBar.Checkbox("ANIM_Viewport_Apply_Root_Motion", "animationViewportTravelMenu",
                ref cfg.Interface_AnimationEditor_Apply_Root_Motion, "ANIM_Viewport_Apply_Root_Motion_TT");

            ImGui.EndMenu();
        }

        // Compare With
        if (ImGui.BeginMenu($"{LOC.Get("ANIM_Compare_Menu")}##animationViewportCompareMenu"))
        {
            CompareOption(AnimationCompareSource.None, "ANIM_Compare_None");
            CompareOption(AnimationCompareSource.Anibnd, "ANIM_Compare_Anibnd");
            CompareOption(AnimationCompareSource.Vanilla, "ANIM_Compare_Vanilla");

            if (cfg.Interface_AnimationEditor_Compare != AnimationCompareSource.None && !cfg.Interface_AnimationEditor_Skeleton)
                ImGui.TextDisabled(LOC.Get("ANIM_Compare_Needs_Skeleton"));

            ImGui.EndMenu();
        }
        GUI.Tooltip(LOC.Get("ANIM_Compare_Menu_TT"));

        ImGui.EndMenu();
    }

    private static void CompareOption(AnimationCompareSource value, string key)
    {
        var current = CFG.Current.Interface.Interface_AnimationEditor_Compare;
        if (ImGui.MenuItem($"{LOC.Get(key)}##animationViewportCompare_{value}", "", current == value))
            CFG.Current.Interface.Interface_AnimationEditor_Compare = value;
        GUI.Tooltip(LOC.Get($"{key}_TT"));
    }
}
