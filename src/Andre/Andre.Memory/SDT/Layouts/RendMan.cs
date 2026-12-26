using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::RendManImp</summary>
[GameClass("NS_SPRJ::RendManImp", Vtable = 0x2B8B348, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x8)]
    [Source("10782C0 passes it to the constructor of StageRend, which keeps it as SceneList")]
    public RendMan_8* SceneList;

    [FieldOffset(0x10)]
    public StageRend* StageRend;

    [FieldOffset(0x18)]
    public CSOffscreenRend* OffscreenRend;

    [FieldOffset(0x20)]
    public GXSgLayerFlat* GXSgLayerFlat;

    /// <summary>Debug drawing that is part of the scene.</summary>
    [FieldOffset(0x28)]
    [Source("10782C0 adds it to the layer at 18")]
    public CSSgEzDraw* SgEzDraw;

    /// <summary>Debug lines and text drawn in the world.</summary>
    [FieldOffset(0x30)]
    [Source("1077A20 draws it after the scene and after the first screen capture")]
    public SprjEzDraw* EzDraw;

    /// <summary>Debug lines and text drawn just before the interface.</summary>
    [FieldOffset(0x38)]
    [Source("1077A20 draws it right before the interface; 815590 writes distances with it")]
    public SprjEzDraw* BeforeUiEzDraw;

    /// <summary>Debug lines and text drawn on top of the interface. The fade does not go through it in this game.</summary>
    [FieldOffset(0x40)]
    [Source("1077A20 draws it after the interface and before a screen capture; C52B80 and C52FC0 draw the old mini map with it; F298A0 skips drawing the fade with it because 8C4670 is always true")]
    public SprjEzDraw* AfterUiEzDraw;

    /// <summary>Debug text that does not show up in screen captures.</summary>
    [FieldOffset(0x48)]
    [Source("1077A20 draws it after the last screen capture")]
    public SprjEzDraw* AfterCaptureEzDraw;

    /// <summary>Debug drawing that comes after everything else.</summary>
    [FieldOffset(0x50)]
    [Source("1077A20 draws it after every other pass; F78D70 shows textures with it")]
    public SprjEzDraw* LastEzDraw;

    /// <summary>Draws the windows of the debug interface.</summary>
    [FieldOffset(0x70)]
    [Source("F2BE90 (SprjGuiManagerImp) hands it to the debug windows")]
    public SprjEzDraw* GuiEzDraw;

    /// <summary>Draws a picture into a texture right away, outside the normal frame.</summary>
    [FieldOffset(0x78)]
    [Source("1077EC0 draws it on its own as soon as 993F00 has filled it")]
    public SprjEzDraw* ImmediateEzDraw;

    [FieldOffset(0x80)]
    [Source("1076E90 creates it; 1078590 updates it every frame")]
    public SprjDebugMarker* DebugMarker;

    /// <summary>Turns off the interface and the debug drawing around it. No game code sets it.</summary>
    [FieldOffset(0x88)]
    [Source("label DisableMenuRend in 10787B0; A76470 hands the opposite to the menu, which sets IsMenuDisabled")]
    public bool IsUiHidden;

    /// <summary>Brightness option from -1 to 1, 0 being neutral. Rewritten every frame.</summary>
    [FieldOffset(0x8C)]
    [Source("838B50 stores the player option; 1078660 multiplies it by BrightnessGammaScale and clears it")]
    public float Brightness;

    /// <summary>How strongly the brightness option changes the picture.</summary>
    [FieldOffset(0x90)]
    [Source("label BrightnessGammaScale in 10787B0; 1078660 multiplies Brightness by it; the constructor sets 0.5")]
    public float BrightnessGammaScale;

    [FieldOffset(0x94)]
    [Source("label BrightnessOffsetForHDR in 10787B0; 1078660 adds it while HDR output is on")]
    public float BrightnessOffsetForHdr;

    /// <summary>The quality levels of the graphics options.</summary>
    [FieldOffset(0x98)]
    [Source("1076E90 constructs it; 1078660 applies it with F015D0")]
    public CSGraphicsConfig GraphicsConfig;
}
