using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::RendManImp</summary>
[GameClass("CS::RendManImp", Vtable = 0x3AE1400, Size = 0x1A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A8)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x8)]
    [Source("1519FC0 passes it to the constructor of StageRend, which keeps it as SceneList")]
    public RendMan_8* SceneList;

    /// <summary>The scene of the map with its camera, only there while a map is loaded.</summary>
    [FieldOffset(0x10)]
    [Source("1519FC0 creates it (151B1E0) and 151A370 destroys it; 151A570 updates it every frame")]
    public StageRend* StageRend;

    /// <summary>Scene layer for the debug drawing.</summary>
    [FieldOffset(0x18)]
    [Source("1519FC0 adds SgEzDraw to it and puts it into the world of StageRend; 151A370 takes both out again")]
    public GXSgLayerFlat* DebugLayer;

    /// <summary>Debug drawing that is part of the scene.</summary>
    [FieldOffset(0x20)]
    [Source("1519FC0 adds it to the layer at 18")]
    public CSSgEzDraw* SgEzDraw;

    /// <summary>Debug lines and text drawn in the world.</summary>
    [FieldOffset(0x28)]
    [Source("15194D0 draws it with the camera of the stage")]
    public CSEzDraw* EzDraw;

    /// <summary>Debug lines and text drawn just before the interface.</summary>
    [FieldOffset(0x30)]
    [Source("1519240 draws it; 1292B20 calls that right before the Scaleform pass 58F5E1F")]
    public CSEzDraw* BeforeUiEzDraw;

    /// <summary>Debug drawer for code that runs on other threads.</summary>
    [FieldOffset(0x38)]
    [Source("inferred: 13A9C30 hands it out after locking it at 28; 1518880 destroys it with the other debug drawers")]
    public CSEzDraw* LockedEzDraw;

    /// <summary>Not named yet. Seen: returned by 1519A70 virtual CS::RendManImp[18].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Debug drawing that comes after everything else.</summary>
    [FieldOffset(0x70)]
    [Source("1519180 draws it; 1292B20 calls that after the interface and the debug menus")]
    public CSEzDraw* LastEzDraw;

    [FieldOffset(0x78)]
    [Source("list allocator, 1518CA0")]
    public nint OffscreenDrawersAllocator;

    /// <summary>List of everything that draws something beside the main picture.</summary>
    [FieldOffset(0x80)]
    [Source("1518CA0 adds a drawer at the end, 1519D40 takes it out; menu models, marking painters and depth point checks add themselves")]
    public nint OffscreenDrawersHead;

    [FieldOffset(0x88)]
    [Source("1518CA0 raises it and 1519D40 lowers it")]
    public ulong OffscreenDrawerCount;

    /// <summary>Drawers of this frame.</summary>
    [FieldOffset(0x98)]
    [Source("151A730 fills it from the list at OffscreenDrawersHead; 1519240 draws each one")]
    public nint FrameDrawersBegin;

    [FieldOffset(0xA0)]
    [Source("151A670 calls the end function of each drawer and empties the list")]
    public nint FrameDrawersEnd;

    [FieldOffset(0xB0)]
    [Source("1518CA0 and 1519D40 hold it while they change the list")]
    public DLPlainLightMutex OffscreenDrawersLock;

    [FieldOffset(0xE0)]
    [Source("1519240, 1519D40 and 151A670 hold it while they use the drawers of the frame")]
    public DLPlainLightMutex FrameDrawersLock;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to 1395980; passed as rcx to 325BF8C.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Turns off the interface and the debug drawing around it.</summary>
    [FieldOffset(0x118)]
    [Source("1519240 skips the drawing before the interface when it is set")]
    public bool IsUiHidden;

    /// <summary>Brightness option from -1 to 1, 0 being neutral. Rewritten every frame.</summary>
    [FieldOffset(0x11C)]
    [Source("B976E0 writes the brightness option every frame; 151A730 uses 2.2 + 0.4 * value as gamma, then clears it")]
    public float Brightness;

    [FieldOffset(0x120)]
    [Source("151A570 raises it by one on every update")]
    public uint FrameCount;

    [FieldOffset(0x128)]
    [Source("list allocator, 1519FC0")]
    public nint HeldGparamsAllocator;

    /// <summary>Files with the common scene settings, held while a map is loaded.</summary>
    [FieldOffset(0x130)]
    [Source("1519FC0 loads two common .gparam files and keeps them here; 151A370 gives them back to CSFile")]
    public nint HeldGparamsBegin;

    [FieldOffset(0x138)]
    [Source("1519FC0 adds at the end")]
    public nint HeldGparamsEnd;

    [FieldOffset(0x140)]
    [Source("1519FC0 grows the list when HeldGparamsEnd reaches it")]
    public nint HeldGparamsCapacityEnd;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x150)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.TextureFilterLevel")]
    public int TextureFilterLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x154)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.AntiAliasingLevel")]
    public int AntiAliasingLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x158)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.SsaoLevel")]
    public int SsaoLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x15C)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.DepthOfFieldLevel")]
    public int DepthOfFieldLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x160)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.MotionBlurLevel")]
    public int MotionBlurLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x164)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.ShadowLevel")]
    public int ShadowLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x168)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.LightingLevel")]
    public int LightingLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x16C)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.EffectLevel")]
    public int EffectLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x170)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.DecalLevel")]
    public int DecalLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x174)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.ReflectionLevel")]
    public int ReflectionLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x178)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.WaterLevel")]
    public int WaterLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x17C)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.ShaderLevel")]
    public int ShaderLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x180)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.VolumetricLevel")]
    public int VolumetricLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0x184)]
    [Source("B90510 copies the player option; 12909B0 and 22EB850 copy it to GXRenderingSystem.RaytracingLevel")]
    public int RaytracingLevel;

    /// <summary>Not named yet. Seen: set to a new object of 88h bytes; returned by 1519CA0; passed as xmm0 to 28EC1B0.</summary>
    [FieldOffset(0x188)]
    public RendMan_188* Unk_188;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes; passed as rcx to 2921E60; passed as rcx to 13131B0.</summary>
    [FieldOffset(0x190)]
    public RendMan_190* Unk_190;

    /// <summary>Not named yet. Seen: set to the result of 1314720; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x198)]
    public RendMan_198* Unk_198;
}
