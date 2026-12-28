#nullable enable
using StudioCore.Application;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.AnimationEditor;

/// <summary>
/// The Animation Editor's Tools window (see Claude/Documentation/UI.md (Tools window conventions)):
/// Animation → Clip, Root Motion, Batch, Retarget; Transform → Layers, Bones, Constraints, Pose Library; Preview → Character Preview (Configuration, Equipment); Data → FBX, Convert; Viewport →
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
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Animation"));

        View.ClipView.OnToolWindow();
        View.RootMotionTool.OnToolWindow();
        View.BatchTool.OnToolWindow();
        View.RetargetTool.OnToolWindow();
        View.TransitionTool.OnToolWindow();

        // Transform: moving and turning bones, on the layers of offset keys
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Transform"));

        View.LayersTool.OnToolWindow();
        View.BonesView.OnToolWindow();
        View.ConstraintsTool.OnToolWindow();
        View.PoseLibraryTool.OnToolWindow();

        // Preview: how the character is shown and dressed
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        // Character Preview: how the character is drawn, and what it wears and holds (the Model Editor's tool)
        ToolSections.TabbedTool(LOC.Get("ANIM_Tool_Character_Preview"), "animationCharacterPreviewTool",
            new ToolTab(LOC.Get("ANIM_Tool_Configuration"), View.ConfigurationTool.Display),
            new ToolTab(LOC.Get("MODEL_CharacterPreview_Tab_Equipment"), View.CharacterPreview.DisplayContent));

        // Data: the clip to and from other tools' files
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        View.FbxTool.OnToolWindow();
        View.ConvertTool.OnToolWindow();

        // Viewport
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Viewport"));

        View.GridTool.OnToolWindow();

        Sections.End();
    }
}
