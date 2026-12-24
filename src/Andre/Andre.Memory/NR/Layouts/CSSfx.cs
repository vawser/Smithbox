using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSfxImp</summary>
[GameClass("CS::CSSfxImp", Vtable = 0x2CB5A38, Size = 0x2D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D0)]
public unsafe struct CSSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Shaders of the effects</summary>
    [FieldOffset(0x40)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public CSFfxShaderContainer* ShaderContainer;

    /// <summary>
    /// Textures of the effects<br/>
    /// Points to a CS::CSFfxGxTextureRepository<br/>
    /// </summary>
    [FieldOffset(0x48)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public nint TextureRepository;

    /// <summary>Models of the effects</summary>
    [FieldOffset(0x50)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public CSFfxFlverContainer* ModelContainer;

    /// <summary>
    /// Starts the sounds of the effects<br/>
    /// Points to a CS::CSFfxSoundManager<br/>
    /// </summary>
    [FieldOffset(0x58)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public nint SoundManager;

    /// <summary>Runs the effects and holds their settings</summary>
    [FieldOffset(0x60)]
    [Source("constructor EDA3B0 creates it (1E8AE90)")]
    public GXFfxSceneCtrl* SceneControl;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Whether the effect manager is ready</summary>
    [FieldOffset(0x88)]
    [Source("EDAF1E sets it at the end of the constructor EDA3B0")]
    public bool IsInitialized;

    /// <summary>Whether effects should pause</summary>
    [FieldOffset(0x89)]
    [Source("set by the pause code 566EA0 and the cutscene code D14A50 and D14C00")]
    public bool IsPauseRequested;

    [FieldOffset(0x8A)]
    public byte Unk_8A;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Debug: how effect IDs are drawn, 0 = not</summary>
    [FieldOffset(0x1A0)]
    [Source("constructor EDA3B0 turns the drawing of effect IDs on when it isn't 0 and passes on whether it is 2")]
    public int DebugIdDrawMode;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x1B0)]
    [Source("constructor EDA3B0 creates it and stores it in the scene control's +120")]
    public SfxDebugDrawer* DebugDrawer;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;
}
