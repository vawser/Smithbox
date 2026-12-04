#nullable enable
using StudioCore.Application;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.AnimationEditor;

/// <summary>
/// The Animation Editor's Tools window (see Claude/Documentation/UI.md (Tools window conventions)):
/// Animation → Clip, Root Motion, Batch, Retarget; Transform → Layers, Bones, Constraints, Pose Library; Preview → Configuration, Weapon Assignment; Data → FBX; Viewport →
/// Grid Configuration (the shared ViewportGridTool, saved in InterfaceSettings.Interface_AnimationEditor_Grids).
/// </summary>
public class AnimationToolWindow
{
    private readonly AnimationEditorView View;
    private readonly ToolSections Sections = new();

    public AnimationToolWindow(AnimationEditorView view)
    {
        View = view;
    }

    public void Display()
    {
        Sections.Begin();

        // Animation: the clip as a whole
        if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Clip ||
            CFG.Current.Interface.Interface_AnimationEditor_Tool_Root_Motion ||
            CFG.Current.Interface.Interface_AnimationEditor_Tool_Batch ||
            CFG.Current.Interface.Interface_AnimationEditor_Tool_Retarget ||
            CFG.Current.Interface.Interface_AnimationEditor_Tool_Transition)
        {
            ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Animation"));

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Clip)
                View.ClipView.OnToolWindow();

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Root_Motion)
                View.RootMotionTool.OnToolWindow();

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Batch)
                View.BatchTool.OnToolWindow();

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Retarget)
                View.RetargetTool.OnToolWindow();

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Transition)
                View.TransitionTool.OnToolWindow();
        }

        // Transform: moving and turning bones, on the layers of offset keys
        if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Layers ||
            CFG.Current.Interface.Interface_AnimationEditor_Tool_Bones ||
            CFG.Current.Interface.Interface_AnimationEditor_Tool_Poses ||
            CFG.Current.Interface.Interface_AnimationEditor_Tool_Constraints)
        {
            ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Transform"));

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Layers)
                View.LayersTool.OnToolWindow();

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Bones)
                View.BonesView.OnToolWindow();

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Constraints)
                View.ConstraintsTool.OnToolWindow();

            if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Poses)
                View.PoseLibraryTool.OnToolWindow();
        }

        // Preview: how the character is shown and dressed
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        // Character Preview: how the character is drawn, and the weapons it holds
        ToolSections.TabbedTool(LOC.Get("ANIM_Tool_Character_Preview"), "animationCharacterPreviewTool",
            new ToolTab(LOC.Get("ANIM_Tool_Configuration"), View.ConfigurationTool.Display,
                CFG.Current.Interface.Interface_AnimationEditor_Tool_Configuration),
            new ToolTab(LOC.Get("ANIM_Tool_Weapon_Assignment"), View.WeaponAssignmentTool.Display,
                CFG.Current.Interface.Interface_AnimationEditor_Tool_Weapon_Assignment));

        // Data: the clip to and from other tools' files
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Fbx)
            View.FbxTool.OnToolWindow();

        // Viewport
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Viewport"));

        if (CFG.Current.Interface.Interface_AnimationEditor_Tool_Grid)
            View.GridTool.OnToolWindow();

        Sections.End();
    }
}
