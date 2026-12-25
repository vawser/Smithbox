using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXFFX::GXFfxSceneCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxSceneCtrl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F9)]
public unsafe struct GXFfxSceneCtrl
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of GXFFX::GXFfxSceneCtrl; passed as rcx to 1E951E0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Allocator of the effect scene</summary>
    [FieldOffset(0x10)]
    [Source("first argument of the constructor 1E8AE90, used by 1E91F70 for its pools")]
    public nint Allocator;

    /// <summary>Whether the running effects are updated</summary>
    [FieldOffset(0x20)]
    [Source("constructor 1E8AE90 sets 1; the frame update 1E936D0 tests it before it moves the effects")]
    public bool IsUpdateEnabled;

    /// <summary>Manager of the effects' graphics resources</summary>
    [FieldOffset(0x28)]
    [Source("1E92E50 and 1E92EF0 hand it the shader container and the texture repository")]
    public GXFfxGraphicsResourceManager* GraphicsResourceManager;

    /// <summary>
    /// Starts the sounds of the effects<br/>
    /// Points to a CS::CSFfxSoundManager<br/>
    /// </summary>
    [FieldOffset(0x48)]
    [Source("EDAB3B stores the effect manager's +58 here")]
    public nint SoundManager;

    /// <summary>Not named yet. Seen: passed as r8 to 2123BA0.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: set to the result of 1EAFFF0; passed as rcx to 215CDB0; passed as rcx to 1EAFA70.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Bit mask of the draw groups whose effects are hidden, collected during the frame</summary>
    [FieldOffset(0x110)]
    [Source("EDE210 adds the inverse of the current draw mask to it by OR; 1E936D0 copies it to +114 and clears it each frame")]
    public uint HiddenDrawMask;

    /// <summary>Mask of hidden draw groups collected in the last frame</summary>
    [FieldOffset(0x114)]
    [Source("1E93931 copies +110 into it at the start of the frame")]
    public uint LastHiddenDrawMask;

    /// <summary>Scene the effects are drawn in</summary>
    [FieldOffset(0x118)]
    [Source("1E92F20 stores it; EDE7C0 and EDFB10 add and remove the layer in it")]
    public nint RenderScene;

    /// <summary>Draws the effect IDs, boxes and spheres for debugging</summary>
    [FieldOffset(0x120)]
    [Source("EDAE4B stores it; 1E936D0 switches its drawing from +243, +244 and +245")]
    public SfxDebugDrawer* DebugDrawer;

    /// <summary>Allocator of the effect pools</summary>
    [FieldOffset(0x180)]
    [Source("second allocator argument of 1E8AE90, set to +10 when none is given")]
    public nint PoolAllocator;

    /// <summary>Debug: turns off the refusal of textures without a suffix</summary>
    [FieldOffset(0x188)]
    [Source("debug menu \"Disable - Denial No Suffix Texture\"")]
    public bool DisableDenialNoSuffixTexture;

    /// <summary>Handle of the effector of the scene control</summary>
    [FieldOffset(0x190)]
    [Source("1E91F70 passes its address to the effector manager")]
    public nint EffectorHandle;

    /// <summary>Debug: work-around for the trail shader</summary>
    [FieldOffset(0x1B8)]
    [Source("debug menu \"Enable TraceShaderWorkAround\"")]
    public bool EnableTraceShaderWorkaround;

    /// <summary>Allocator of UsedResources</summary>
    [FieldOffset(0x1F8)]
    [Source("1E94B00 passes it as the head of the vector at +200")]
    public nint UsedResourcesAllocator;

    /// <summary>Start of the list of effect IDs that came into use</summary>
    [FieldOffset(0x200)]
    [Source("start of the vector that 1E94B00 adds to")]
    public nint UsedResourcesBegin;

    /// <summary>End of the list of effect IDs that came into use</summary>
    [FieldOffset(0x208)]
    [Source("1E94B00 writes the effect ID there and moves it on")]
    public nint UsedResourcesEnd;

    /// <summary>End of the memory of the list of effect IDs that came into use</summary>
    [FieldOffset(0x210)]
    [Source("1E94B00 compares the end with it")]
    public nint UsedResourcesCapacityEnd;

    /// <summary>Allocator of ReleasedResources</summary>
    [FieldOffset(0x218)]
    [Source("1E94A80 passes it as the head of the vector at +220")]
    public nint ReleasedResourcesAllocator;

    /// <summary>Start of the list of effect IDs no longer used</summary>
    [FieldOffset(0x220)]
    [Source("start of the vector that 1E94A80 adds to")]
    public nint ReleasedResourcesBegin;

    /// <summary>End of the list of effect IDs no longer used</summary>
    [FieldOffset(0x228)]
    [Source("1E94A80 writes the effect ID there and moves it on")]
    public nint ReleasedResourcesEnd;

    /// <summary>End of the memory of the list of effect IDs no longer used</summary>
    [FieldOffset(0x230)]
    [Source("1E94A80 compares the end with it")]
    public nint ReleasedResourcesCapacityEnd;

    /// <summary>Debug: hides the post-process effects</summary>
    [FieldOffset(0x239)]
    [Source("debug menu 1E8D870 \"Disable - PostProcessDraw\"")]
    public bool DisablePostProcessDraw;

    /// <summary>Debug: turns off the soft sprite shader</summary>
    [FieldOffset(0x23A)]
    [Source("debug menu \"Disable - SoftSpriteShader\"")]
    public bool DisableSoftSpriteShader;

    /// <summary>Debug: turns off the bump sprite shader</summary>
    [FieldOffset(0x23B)]
    [Source("debug menu \"Disable - BumpSpriteShader\"")]
    public bool DisableBumpSpriteShader;

    /// <summary>Debug: turns off the specular sprite shader</summary>
    [FieldOffset(0x23C)]
    [Source("debug menu \"Disable - SpecularSpriteShader\"")]
    public bool DisableSpecularSpriteShader;

    /// <summary>Debug: turns off the effect interaction</summary>
    [FieldOffset(0x23D)]
    [Source("debug menu \"Disable - InteractionDisable\"")]
    public bool DisableInteraction;

    /// <summary>Debug: stops the update of the effect interaction</summary>
    [FieldOffset(0x23E)]
    [Source("debug menu \"Disable - InteractionUpdateDisable\"")]
    public bool DisableInteractionUpdate;

    /// <summary>Debug: turns all effects off</summary>
    [FieldOffset(0x23F)]
    [Source("debug menu \"SFX-OFF\"")]
    public bool DisableSfx;

    /// <summary>Debug: logs each effect that is created</summary>
    [FieldOffset(0x240)]
    [Source("debug menu \"Enable - Log(CreateSfx)\"")]
    public bool EnableCreateLog;

    /// <summary>Debug: hides the models in effects</summary>
    [FieldOffset(0x241)]
    [Source("debug menu \"Disable - Model\"")]
    public bool DisableModel;

    /// <summary>Debug: shows the area that billboards cover</summary>
    [FieldOffset(0x242)]
    [Source("debug menu 1E8D870 \"Enable - BillBoardArea\"")]
    public bool DrawBillboardArea;

    /// <summary>Debug: draws the ID of each effect</summary>
    [FieldOffset(0x243)]
    [Source("debug menu 1E8D870 \"Enable - FfxIdDraw\"")]
    public bool DrawEffectIds;

    /// <summary>Debug: draws the bounding box of each effect</summary>
    [FieldOffset(0x244)]
    [Source("debug menu 1E8D870 \"Enable - FfxAabbDraw\"")]
    public bool DrawEffectBounds;

    /// <summary>Debug: draws the sphere of the distance at which each effect is hidden</summary>
    [FieldOffset(0x245)]
    [Source("debug menu 1E8D870 \"Enable - FfxDistanceCulligSphereDraw\"")]
    public bool DrawCullingSpheres;

    /// <summary>Debug: which distance the sphere shows: 0 the one in effect, 2 the automatic one</summary>
    [FieldOffset(0x246)]
    [Source("debug menu 1E8D870 \"Select - FfxDistanceCulligSphereDrawMode\" with three choices")]
    public byte CullingSphereMode;

    /// <summary>Debug: effect that the menu creates</summary>
    [FieldOffset(0x248)]
    [Source("debug menu \"SFX-ID\"")]
    public int DebugCreateSfxId;

    /// <summary>Play speed of all effects, 1 = normal</summary>
    [FieldOffset(0x24C)]
    [Source("debug menu 1E8D870 \"PlaySpeed Rate\"; 1E939B8 multiplies the frame time by it")]
    public float PlaySpeed;

    /// <summary>Debug: draws effects that are out of view too</summary>
    [FieldOffset(0x258)]
    [Source("debug menu \"Disable - Culling\"")]
    public bool DisableCulling;

    /// <summary>Whether blending with premultiplied alpha is on</summary>
    [FieldOffset(0x25B)]
    [Source("debug menu \"Enable - PreAlphaMul Blend\"")]
    public bool EnablePreAlphaBlend;

    /// <summary>Debug: display to check the alpha</summary>
    [FieldOffset(0x25C)]
    [Source("debug menu 1E8D870 \"Enable - AlphaChack\"")]
    public bool EnableAlphaCheck;

    /// <summary>Whether the new collision with the depth buffer is used</summary>
    [FieldOffset(0x25D)]
    [Source("debug menu 1E8D870 \"Enable - NewVfxDepthHit\"")]
    public bool EnableNewDepthHit;

    /// <summary>Random distribution for noise: 0 default, 1 triangular, 2 triangular range, 3 triangular step, 4 uniform, 5 uniform range, 6 uniform step, 7-12 the same for lights, 13 old</summary>
    [FieldOffset(0x260)]
    [Source("debug menu, list of distributions")]
    public int NoiseDistribution;

    /// <summary>Whether the new colour calculation is used</summary>
    [FieldOffset(0x264)]
    [Source("debug menu \"Enable - NewClacColor\"")]
    public bool EnableNewColorCalc;

    /// <summary>Whether the new method for groups of billboards is used</summary>
    [FieldOffset(0x265)]
    [Source("debug menu 1E8D870 \"Enable - NewMultiBillboard\"")]
    public bool EnableNewMultiBillboard;

    /// <summary>Whether effects outside the camera's view are left out</summary>
    [FieldOffset(0x266)]
    [Source("debug menu 1E8D870 \"Enable - VfxViewFrustumCulling\"; the constructor sets 1")]
    public bool EnableViewFrustumCulling;

    /// <summary>Strength of the shadow on billboards, 1 = normal</summary>
    [FieldOffset(0x268)]
    [Source("debug menu \"BillboardShadow Intensity\"")]
    public float BillboardShadowIntensity;

    /// <summary>Debug: distance at which the menu creates an effect</summary>
    [FieldOffset(0x2B0)]
    [Source("debug menu \"SfxCreate-Distance\"")]
    public float DebugCreateDistance;

    /// <summary>Debug: blend mode used for all effects: -1 each effect's own, 0 modulate, 2 overlay</summary>
    [FieldOffset(0x2D0)]
    [Source("debug menu \"Debug Force ColorBlendMode\" in 1E8D870 with its choices")]
    public int ForcedColorBlendMode;

    /// <summary>Debug: uses the gravity set here for effects</summary>
    [FieldOffset(0x2DC)]
    [Source("debug menu 1E8D870, group \"Gravity Direction\", \"Enable\"")]
    public bool OverrideGravityDirection;

    /// <summary>Debug: direction of the gravity as two angles</summary>
    [FieldOffset(0x2E0)]
    [Source("debug menu 1E8D870, group \"Gravity Direction\", \"Angle\"")]
    public Vector2 GravityAngle;

    /// <summary>Debug: X part of the gravity direction</summary>
    [FieldOffset(0x2E8)]
    [Source("debug menu 1E8D870 \"DirX\"")]
    public float GravityDirectionX;

    /// <summary>Debug: Y part of the gravity direction</summary>
    [FieldOffset(0x2EC)]
    [Source("debug menu 1E8D870 \"DirY\"")]
    public float GravityDirectionY;

    /// <summary>Debug: Z part of the gravity direction</summary>
    [FieldOffset(0x2F0)]
    [Source("debug menu 1E8D870 \"DirZ\"")]
    public float GravityDirectionZ;

    /// <summary>Debug: length of the gravity vector</summary>
    [FieldOffset(0x2F4)]
    [Source("debug menu 1E8D870, group \"Gravity Direction\", \"Length\"; the constructor sets 1")]
    public float GravityLength;

    /// <summary>Debug: stops the update of the effect debugger</summary>
    [FieldOffset(0x2F8)]
    [Source("debug menu 1E8D870 \"Disable - Debugger Proceed\"")]
    public bool DisableDebuggerProceed;
}
