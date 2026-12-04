using StudioCore.Application;
using StudioCore.Renderer;
using System.Numerics;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// Where a User-Defined shape (<see cref="CollisionEditorUserDefined"/>) keeps its options, so more than one tool can
/// place points with it: the Collision Editor's Create tab and the Light Shell tool each keep their own settings.
/// </summary>
public interface IUserDefinedShapeSettings
{
    ref CollisionUserDefinedMode Mode { get; }

    /// <summary>The only mode offered (its combo is hidden), or null to offer every mode.</summary>
    CollisionUserDefinedMode? FixedMode { get; }

    ref CollisionUserDefinedPlacement Placement { get; }
    ref float SpawnSpacing { get; }
    ref float Height { get; }
    ref bool Closed { get; }
    ref bool Flip { get; }
    ref float PointSize { get; }
    ref bool ShowPoints { get; }
    ref bool ShowPreview { get; }

    /// <summary>The viewport filter the shape's preview is drawn with, and its colour (0-255).</summary>
    RenderFilter PreviewFilter { get; }
    Vector3 PreviewColor { get; }

    /// <summary>Localization keys of the texts that differ between the tools.</summary>
    string ShowPreviewTooltipKey { get; }
    string BoxHeightTooltipKey { get; }
}

/// <summary>The Collision Editor Create tab's User-Defined options, kept in the settings file.</summary>
public sealed class CollisionUserDefinedSettings : IUserDefinedShapeSettings
{
    public ref CollisionUserDefinedMode Mode => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Mode;
    public CollisionUserDefinedMode? FixedMode => null;
    public ref CollisionUserDefinedPlacement Placement => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Placement;
    public ref float SpawnSpacing => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Spawn_Spacing;
    public ref float Height => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Height;
    public ref bool Closed => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Closed;
    public ref bool Flip => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Flip;
    public ref float PointSize => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Point_Size;
    public ref bool ShowPoints => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Show_Points;
    public ref bool ShowPreview => ref CFG.Current.MapEditor.MapEditor_CollisionEditor_User_Show_Preview;
    public RenderFilter PreviewFilter => RenderFilter.Collision;
    public Vector3 PreviewColor => CFG.Current.Viewport.Viewport_Collision_Color;
    public string ShowPreviewTooltipKey => "MAP_CollisionEditor_User_Show_Preview_TT";
    public string BoxHeightTooltipKey => "MAP_CollisionEditor_User_Height_Box_TT";
}
