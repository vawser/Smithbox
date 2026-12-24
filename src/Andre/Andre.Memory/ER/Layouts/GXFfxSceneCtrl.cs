using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFFX::GXFfxSceneCtrl</summary>
[GameClass("GXFFX::GXFfxSceneCtrl", Vtable = 0x305F888, Size = 0x2E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E0)]
public unsafe struct GXFfxSceneCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Allocator of the effect scene</summary>
    [FieldOffset(0x10)]
    [Source("containers and pools of the class are created with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    public GXFfxManager* GXFfxManager;

    /// <summary>Whether the running effects are updated</summary>
    [FieldOffset(0x20)]
    [Source("set to 1 by the constructor; 1CA7560 skips the effect update when 0")]
    public bool IsUpdateEnabled;

    /// <summary>Manager of the effects' graphics resources</summary>
    [FieldOffset(0x28)]
    [Source("set by the constructor, class seen at the call in 1CA7560")]
    public GXFfxGraphicsResourceManager* GraphicsResourceManager;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x44)]
    public byte Unk_44;

    /// <summary>Points to a CS::CSFfxSoundManager</summary>
    [FieldOffset(0x48)]
    public nint FfxSoundManager;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x7F)]
    public uint Unk_7F;

    [FieldOffset(0x87)]
    public uint Unk_87;

    [FieldOffset(0x8F)]
    public uint Unk_8F;

    /// <summary>Counter that is collected during the frame</summary>
    [FieldOffset(0xF0)]
    [Source("1CA7560 copies it to +F4 and clears it each frame")]
    public int CurrentFrameCount;

    /// <summary>Value the counter reached in the last frame</summary>
    [FieldOffset(0xF4)]
    [Source("copy of +F0 taken at the start of the frame")]
    public int PreviousFrameCount;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x118)]
    [Source("1CA7560 switches its drawing from +203 and +204")]
    public SfxDebugDrawer* DebugDrawer;

    [FieldOffset(0x160)]
    public uint Unk_160;

    /// <summary>Allocator of the effect pools</summary>
    [FieldOffset(0x168)]
    [Source("second allocator argument, set to +10 when none is given")]
    public nint PoolAllocator;

    /// <summary>Debug: turns off the refusal of textures without a suffix</summary>
    [FieldOffset(0x170)]
    [Source("debug menu \"Disable - Denial No Suffix Texture\"")]
    public bool DisableDenialNoSuffixTexture;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x18C)]
    public uint Unk_18C;

    [FieldOffset(0x190)]
    public uint Unk_190;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Debug: work-around for the trail shader</summary>
    [FieldOffset(0x1A0)]
    [Source("debug menu \"Enable TraceShaderWorkAround\"")]
    public bool EnableTraceShaderWorkaround;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F8)]
    public byte Unk_1F8;

    /// <summary>Debug: hides the post-process effects</summary>
    [FieldOffset(0x1F9)]
    [Source("debug menu \"Disable - PostProcessDraw\"")]
    public bool DisablePostProcessDraw;

    /// <summary>Debug: turns off the soft sprite shader</summary>
    [FieldOffset(0x1FA)]
    [Source("debug menu \"Disable - SoftSpriteShader\"")]
    public bool DisableSoftSpriteShader;

    /// <summary>Debug: turns off the bump sprite shader</summary>
    [FieldOffset(0x1FB)]
    [Source("debug menu \"Disable - BumpSpriteShader\"")]
    public bool DisableBumpSpriteShader;

    /// <summary>Debug: turns off the specular sprite shader</summary>
    [FieldOffset(0x1FC)]
    [Source("debug menu \"Disable - SpecularSpriteShader\"")]
    public bool DisableSpecularSpriteShader;

    /// <summary>Debug: turns off the effect interaction</summary>
    [FieldOffset(0x1FD)]
    [Source("debug menu \"Disable - InteractionDisable\"")]
    public bool DisableInteraction;

    /// <summary>Debug: stops the update of the effect interaction</summary>
    [FieldOffset(0x1FE)]
    [Source("debug menu \"Disable - InteractionUpdateDisable\"")]
    public bool DisableInteractionUpdate;

    /// <summary>Debug: turns all effects off</summary>
    [FieldOffset(0x1FF)]
    [Source("debug menu \"SFX-OFF\"")]
    public bool DisableSfx;

    /// <summary>Debug: logs each effect that is created</summary>
    [FieldOffset(0x200)]
    [Source("debug menu \"Enable - Log(CreateSfx)\"")]
    public bool EnableCreateLog;

    /// <summary>Debug: hides the models in effects</summary>
    [FieldOffset(0x201)]
    [Source("debug menu \"Disable - Model\"")]
    public bool DisableModel;

    /// <summary>Debug: shows the area that billboards cover</summary>
    [FieldOffset(0x202)]
    [Source("debug menu \"Enable - BillBoardArea\"")]
    public bool DrawBillboardArea;

    /// <summary>Debug: draws the ID of each effect</summary>
    [FieldOffset(0x203)]
    [Source("debug menu \"Enable - FfxIdDraw\", bit 1 of the drawer's +138")]
    public bool DrawEffectIds;

    /// <summary>Debug: draws the bounding box of each effect</summary>
    [FieldOffset(0x204)]
    [Source("debug menu \"Enable - FfxAabbDraw\", bit 2 of the drawer's +138")]
    public bool DrawEffectBounds;

    /// <summary>Debug: effect that the menu creates</summary>
    [FieldOffset(0x208)]
    [Source("debug menu \"SFX-ID\"")]
    public int DebugCreateSfxId;

    /// <summary>Play speed of all effects, 1 = normal</summary>
    [FieldOffset(0x20C)]
    [Source("debug menu \"PlaySpeed Rate\", multiplied with the frame time in 1CA7560")]
    public float PlaySpeed;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    /// <summary>Debug: draws effects that are out of view too</summary>
    [FieldOffset(0x218)]
    [Source("debug menu \"Disable - Culling\"")]
    public bool DisableCulling;

    /// <summary>Whether blending with premultiplied alpha is on</summary>
    [FieldOffset(0x21B)]
    [Source("debug menu \"Enable - PreAlphaMul Blend\"")]
    public bool EnablePreAlphaBlend;

    /// <summary>Debug: draws the effects as wireframe</summary>
    [FieldOffset(0x21C)]
    [Source("debug menu \"Enable - Wireframe\"")]
    public bool EnableWireframe;

    /// <summary>Debug: display to check the alpha</summary>
    [FieldOffset(0x21D)]
    [Source("debug menu \"Enable - AlphaChack\"")]
    public bool EnableAlphaCheck;

    /// <summary>Debug: uses the old soft volume method</summary>
    [FieldOffset(0x21E)]
    [Source("debug menu \"Enable - OldVfxSoftVolume\"")]
    public bool EnableOldSoftVolume;

    /// <summary>Whether the new collision with the depth buffer is used</summary>
    [FieldOffset(0x21F)]
    [Source("debug menu \"Enable - NewVfxDepthHit\"")]
    public bool EnableNewDepthHit;

    /// <summary>Random distribution for noise: 0 default, 1 triangular, 2 triangular range, 3 triangular step, 4 uniform, 5 uniform range, 6 uniform step, 7-12 the same for lights, 13 old</summary>
    [FieldOffset(0x220)]
    [Source("debug menu, list of distributions")]
    public int NoiseDistribution;

    /// <summary>Whether the new colour calculation is used</summary>
    [FieldOffset(0x224)]
    [Source("debug menu \"Enable - NewClacColor\"")]
    public bool EnableNewColorCalc;

    /// <summary>Strength of the shadow on billboards, 1 = normal</summary>
    [FieldOffset(0x228)]
    [Source("debug menu \"BillboardShadow Intensity\"")]
    public float BillboardShadowIntensity;

    /// <summary>Debug: distance at which the menu creates an effect</summary>
    [FieldOffset(0x270)]
    [Source("debug menu \"SfxCreate-Distance\"")]
    public float DebugCreateDistance;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Debug: blend mode used for all effects: -1 each effect's own, 0 modulate, 2 overlay</summary>
    [FieldOffset(0x290)]
    [Source("debug menu \"Debug Force ColorBlendMode\" in 1CA24B0 with its choices")]
    public int ForcedColorBlendMode;

    [FieldOffset(0x294)]
    public uint Unk_294;

    /// <summary>Debug: uses the gravity set here for effects</summary>
    [FieldOffset(0x29C)]
    [Source("debug menu, group \"Gravity Direction\"")]
    public bool OverrideGravityDirection;

    /// <summary>Debug: X part of the gravity direction</summary>
    [FieldOffset(0x2A8)]
    [Source("debug menu \"DirX\"")]
    public float GravityDirectionX;

    /// <summary>Debug: Y part of the gravity direction</summary>
    [FieldOffset(0x2AC)]
    [Source("debug menu \"DirY\"")]
    public float GravityDirectionY;

    /// <summary>Debug: Z part of the gravity direction</summary>
    [FieldOffset(0x2B0)]
    [Source("debug menu \"DirZ\"")]
    public float GravityDirectionZ;

    /// <summary>Debug: length of the gravity vector</summary>
    [FieldOffset(0x2B4)]
    [Source("debug menu, group \"Gravity Direction\", default 1")]
    public float GravityLength;

    /// <summary>Debug: stops the update of the effect debugger</summary>
    [FieldOffset(0x2B8)]
    [Source("debug menu \"Disable - Debugger Proceed\"")]
    public bool DisableDebuggerProceed;

    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;
}
