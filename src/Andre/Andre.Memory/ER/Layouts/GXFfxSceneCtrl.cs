using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFFX::GXFfxSceneCtrl</summary>
[GameClass("GXFFX::GXFfxSceneCtrl", Vtable = 0x305F888, Size = 0x2E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E0)]
public unsafe struct GXFfxSceneCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Entity that puts the effects into a render layer</summary>
    [FieldOffset(0x8)]
    [Source("1CA5DB0 creates it and links it to the scene control")]
    public GXSgEntity* SceneEntity;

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

    /// <summary>Not named yet. Seen: passed as rdx to 1AD4E30; set to 23h.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Whether this object started the effect library</summary>
    [FieldOffset(0x44)]
    [Source("the constructor starts the library (1D27010) when it is 0 and sets it; 1CA5970 stops it again")]
    public bool OwnsEffectLibrary;

    /// <summary>Points to a CS::CSFfxSoundManager</summary>
    [FieldOffset(0x48)]
    public nint FfxSoundManager;

    /// <summary>Not named yet. Seen: passed as r8 to 1E95830; set through 1C9EEF0 to 200000h, by D90460 sets up or destroys CS::CSSfxImp; set to argument r8.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; address passed as rcx to 1E95830; passed as rcx to 1E9F0E0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 1EBD580; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: set to global47F6400+28; set to 0.</summary>
    [FieldOffset(0x68)]
    public uint Unk_68;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1CBD120; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: copied to GXFFX::GXFfxSceneCtrl+188.</summary>
    [FieldOffset(0x7F)]
    public uint Unk_7F;

    /// <summary>Not named yet. Seen: copied to GXFFX::GXFfxSceneCtrl+18C.</summary>
    [FieldOffset(0x87)]
    public uint Unk_87;

    /// <summary>Not named yet. Seen: copied to GXFFX::GXFfxSceneCtrl+190.</summary>
    [FieldOffset(0x8F)]
    public uint Unk_8F;

    /// <summary>Bit mask of the draw groups whose effects are hidden, collected during the frame</summary>
    [FieldOffset(0xF0)]
    [Source("D94320 adds the inverse of the current draw mask to it by OR; 1CA7560 copies it to +F4 and clears it each frame")]
    public uint HiddenDrawMask;

    /// <summary>Mask of hidden draw groups collected in the last frame</summary>
    [FieldOffset(0xF4)]
    [Source("1CA7560 copies +F0 into it at the start of the frame")]
    public uint LastHiddenDrawMask;

    /// <summary>Render scene the effects are in</summary>
    [FieldOffset(0xF8)]
    [Source("1CA6FE0 stores it and registers the object for system messages, 0 when taken out")]
    public nint RenderScene;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x118)]
    [Source("1CA7560 switches its drawing from +203 and +204")]
    public SfxDebugDrawer* DebugDrawer;

    /// <summary>Not named yet. Seen: passed as r8 to 1CA0540 sets up or destroys RootUpdatePass; passed as r9 to 1CA70A0; set to GXFFX::GXFfxSceneCtrl+67.</summary>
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

    /// <summary>Handle of the effector that holds the colliders for effects</summary>
    [FieldOffset(0x178)]
    [Source("1CA5DB0 takes it from the effector manager (1C97260); 1CA7560 reads the colliders with it")]
    public nint EffectorHandle;

    /// <summary>Texture with one row of 512 computed values, bound before the effects are drawn</summary>
    [FieldOffset(0x180)]
    [Source("constructor 1C9EEF0 has 1C9D440 create it, 512 by 1, and fill each texel with a function; 1CA5280 binds it before drawing")]
    public GXTexture2D* LookupTexture;

    /// <summary>Not named yet. Seen: passed as r8 to 1CA01A0 sets up or destroys GXFFX::I::GXFfxUpdater; set to GXFFX::GXFfxSceneCtrl+7F.</summary>
    [FieldOffset(0x188)]
    public uint Unk_188;

    /// <summary>Not named yet. Seen: set to GXFFX::GXFfxSceneCtrl+87.</summary>
    [FieldOffset(0x18C)]
    public uint Unk_18C;

    /// <summary>Not named yet. Seen: set to GXFFX::GXFfxSceneCtrl+8F.</summary>
    [FieldOffset(0x190)]
    public uint Unk_190;

    /// <summary>Not named yet. Seen: set to the result of 1EBD430; tested for 0; set to 0.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Debug: work-around for the trail shader</summary>
    [FieldOffset(0x1A0)]
    [Source("debug menu \"Enable TraceShaderWorkAround\"")]
    public bool EnableTraceShaderWorkaround;

    /// <summary>Lock of the two lists of effect files</summary>
    [FieldOffset(0x1A8)]
    [Source("1CA7FD0, 1CA7F60 and 1CA9760 take it around both lists")]
    public nint ResourceListLock;

    /// <summary>Allocator of the list of used effect files</summary>
    [FieldOffset(0x1B8)]
    [Source("head of the vector that 1CA7FD0 appends to")]
    public nint UsedResourcesAllocator;

    /// <summary>Start of the list of effect IDs whose files got a user</summary>
    [FieldOffset(0x1C0)]
    [Source("1CA9760 calls the game's function that raises the use count (D99730) for each ID")]
    public nint UsedResourcesBegin;

    /// <summary>End of the list of effect IDs whose files got a user</summary>
    [FieldOffset(0x1C8)]
    [Source("1CA9760 sets it back to the start after the frame")]
    public nint UsedResourcesEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x1D0)]
    [Source("third pointer of the vector at +1C0 (1C9EEF0)")]
    public nint UsedResourcesCapacityEnd;

    /// <summary>Allocator of the list of released effect files</summary>
    [FieldOffset(0x1D8)]
    [Source("head of the vector that 1CA7F60 appends to")]
    public nint ReleasedResourcesAllocator;

    /// <summary>Start of the list of effect IDs whose files lost a user</summary>
    [FieldOffset(0x1E0)]
    [Source("1CA9760 calls the game's function that lowers the use count (D99600) for each ID")]
    public nint ReleasedResourcesBegin;

    /// <summary>End of the list of effect IDs whose files lost a user</summary>
    [FieldOffset(0x1E8)]
    [Source("1CA9760 sets it back to the start after the frame")]
    public nint ReleasedResourcesEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x1F0)]
    [Source("third pointer of the vector at +1E0 (1C9EEF0)")]
    public nint ReleasedResourcesCapacityEnd;

    /// <summary>Whether the game is told which effect files are in use</summary>
    [FieldOffset(0x1F8)]
    [Source("1CA7560 runs 1CA9760 only when it is set")]
    public bool ReportsResourceUse;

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

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 60.</summary>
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

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: set to the result of 1CA80A0; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Debug: blend mode used for all effects: -1 each effect's own, 0 modulate, 2 overlay</summary>
    [FieldOffset(0x290)]
    [Source("debug menu \"Debug Force ColorBlendMode\" in 1CA24B0 with its choices")]
    public int ForcedColorBlendMode;

    /// <summary>Not named yet. Seen: set to 1388h.</summary>
    [FieldOffset(0x294)]
    public uint Unk_294;

    /// <summary>Debug: uses the gravity set here for effects</summary>
    [FieldOffset(0x29C)]
    [Source("debug menu, group \"Gravity Direction\"")]
    public bool OverrideGravityDirection;

    /// <summary>Debug: yaw and pitch of the gravity direction</summary>
    [FieldOffset(0x2A0)]
    [Source("debug menu, yaw and pitch control (1D80C80) next to DirX, DirY and DirZ")]
    public Vector2 GravityAngle;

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

    /// <summary>Allocator of the list at LightListHead</summary>
    [FieldOffset(0x2C0)]
    [Source("head of the list made by 1CA8040")]
    public nint LightListAllocator;

    /// <summary>Sentinel node of the list of effect lights shown for debugging</summary>
    [FieldOffset(0x2C8)]
    [Source("1CA5280 walks it and writes \"Light[ID][index]\" at each entry within 50 m")]
    public nint LightListHead;

    /// <summary>Number of effect lights in the list</summary>
    [FieldOffset(0x2D0)]
    [Source("count of the list at +2C8 (1C9EEF0)")]
    public long LightCount;
}
