using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXFFX::GXFfxSceneCtrl</summary>
[GameClass("GXFFX::GXFfxSceneCtrl", Vtable = 0x3FB8820, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct GXFfxSceneCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Entity that puts the effects into a render layer</summary>
    [FieldOffset(0x8)]
    [Source("269F0E0 creates it and links it to the scene control")]
    public GXSgEntity* SceneEntity;

    /// <summary>Allocator of the effect scene</summary>
    [FieldOffset(0x10)]
    [Source("containers and pools of the class are created with it")]
    public nint Allocator;

    /// <summary>Manager that runs the effects of this scene</summary>
    [FieldOffset(0x18)]
    [Source("269F0E0 creates it with 26D06D0")]
    public GXFfxManager* Manager;

    /// <summary>Whether the running effects are updated</summary>
    [FieldOffset(0x20)]
    [Source("set to 1 by the constructor; 26A0CA0 skips the effect update when 0")]
    public bool IsUpdateEnabled;

    /// <summary>Manager of the effects' graphics resources</summary>
    [FieldOffset(0x28)]
    [Source("set by the constructor, class seen at the call in 26A0CA0")]
    public GXFfxGraphicsResourceManager* GraphicsResourceManager;

    /// <summary>Not named yet. Seen: passed as rdx to 2412EB0; set to 26h.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Whether this object started the effect library</summary>
    [FieldOffset(0x44)]
    [Source("the constructor starts the library (272FF00) when it is 0 and sets it; 269EAC0 stops it again")]
    public bool OwnsEffectLibrary;

    /// <summary>Not named yet. Seen: passed as r8 to 28F9200; set to argument r8.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 28EEC10; address passed as rcx to 28F9200; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 29233D0; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: set to global4F71B70+28; set to 0.</summary>
    [FieldOffset(0x68)]
    public uint Unk_68;

    /// <summary>Not named yet. Seen: set to the result of 26C3760; passed as rcx to 26C3330; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Bit mask of the draw groups whose effects are hidden, collected during the frame</summary>
    [FieldOffset(0x110)]
    [Source("1625900 ORs the bits of hidden groups into it; 26A0CA0 takes it over each frame")]
    public uint HiddenDrawMask;

    /// <summary>Mask of hidden draw groups collected in the last frame</summary>
    [FieldOffset(0x114)]
    [Source("26A0CA0 copies +110 into it at the start of the frame")]
    public uint LastHiddenDrawMask;

    /// <summary>Render scene the effects are in</summary>
    [FieldOffset(0x118)]
    [Source("26A04B0 stores it and registers the object for system messages, 0 when taken out")]
    public nint RenderScene;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x120)]
    [Source("26A0CA0 switches its drawing from +243 and +244")]
    public SfxDebugDrawer* DebugDrawer;

    /// <summary>Position and rotation of the camera the effects are drawn for</summary>
    [FieldOffset(0x130)]
    [Source("26A02C0 copies the matrix of the render camera into it")]
    public Matrix4x4 CameraTransform;

    /// <summary>Not named yet. Seen: passed as r8 to 24A2E00; passed as r8 to 2698EA0 sets up or destroys RootUpdatePass.</summary>
    [FieldOffset(0x170)]
    public uint Unk_170;

    /// <summary>Memory for data that lasts one frame</summary>
    [FieldOffset(0x178)]
    [Source("269F0E0 creates it with the size at +170")]
    public GXLinearAllocator* FrameAllocator;

    /// <summary>Allocator of the effect pools</summary>
    [FieldOffset(0x180)]
    [Source("second allocator argument, set to +10 when none is given")]
    public nint PoolAllocator;

    /// <summary>Debug: turns off the refusal of textures without a suffix</summary>
    [FieldOffset(0x188)]
    [Source("debug menu \"Disable - Denial No Suffix Texture\"")]
    public bool DisableDenialNoSuffixTexture;

    /// <summary>Handle of the effector that holds the colliders for effects</summary>
    [FieldOffset(0x190)]
    [Source("269F0E0 takes it from the effector manager (268F440); 26A0CA0 reads the colliders with it")]
    public nint EffectorHandle;

    /// <summary>Texture with one row of 512 computed values, bound before the effects are drawn</summary>
    [FieldOffset(0x198)]
    [Source("constructor 2697820 has 2695A40 create it, 512 by 1, and fill each texel with a function; 269E3B0 binds it before drawing")]
    public GXTexture2D* LookupTexture;

    /// <summary>Not named yet. Seen: passed as r8 to 2698AF0 sets up or destroys GXFFX::I::GXFfxUpdater.</summary>
    [FieldOffset(0x1A0)]
    public uint Unk_1A0;

    [FieldOffset(0x1A4)]
    public uint Unk_1A4;

    [FieldOffset(0x1A8)]
    public uint Unk_1A8;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x1AC)]
    public uint Unk_1AC;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as r9 to 26E0CE0; passed as r8 to 26D06D0 sets up or destroys GXFFX::GXFfxManager.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Debug: work-around for the trail shader</summary>
    [FieldOffset(0x1B8)]
    [Source("debug menu \"Enable TraceShaderWorkAround\"")]
    public bool EnableTraceShaderWorkaround;

    /// <summary>Not named yet. Seen: address passed as r8 to 26A0A20; set to 0.</summary>
    [FieldOffset(0x1BC)]
    public ulong Unk_1BC;

    /// <summary>Lock of the two lists of effect files</summary>
    [FieldOffset(0x1C8)]
    [Source("26A1C50, 26A1B80 and 26A37F0 take it around both lists")]
    public nint ResourceListLock;

    /// <summary>Allocator of the list of used effect files</summary>
    [FieldOffset(0x1F8)]
    [Source("head of the vector that 26A1C50 appends to")]
    public nint UsedResourcesAllocator;

    /// <summary>Start of the list of effect IDs whose files got a user</summary>
    [FieldOffset(0x200)]
    [Source("26A37F0 calls the game's function that raises the use count (1629A30) for each ID")]
    public nint UsedResourcesBegin;

    /// <summary>End of the list of effect IDs whose files got a user</summary>
    [FieldOffset(0x208)]
    [Source("26A37F0 sets it back to the start after the frame")]
    public nint UsedResourcesEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x210)]
    [Source("third pointer of the vector at +1F8 (2697820)")]
    public nint UsedResourcesCapacityEnd;

    /// <summary>Allocator of the list of released effect files</summary>
    [FieldOffset(0x218)]
    [Source("head of the vector that 26A1B80 appends to")]
    public nint ReleasedResourcesAllocator;

    /// <summary>Start of the list of effect IDs whose files lost a user</summary>
    [FieldOffset(0x220)]
    [Source("26A37F0 calls the game's function that lowers the use count (1629900) for each ID")]
    public nint ReleasedResourcesBegin;

    /// <summary>End of the list of effect IDs whose files lost a user</summary>
    [FieldOffset(0x228)]
    [Source("26A37F0 sets it back to the start after the frame")]
    public nint ReleasedResourcesEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x230)]
    [Source("third pointer of the vector at +218 (2697820)")]
    public nint ReleasedResourcesCapacityEnd;

    /// <summary>Whether the game is told which effect files are in use</summary>
    [FieldOffset(0x238)]
    [Source("26A0CA0 runs 26A37F0 only when it is set")]
    public bool ReportsResourceUse;

    /// <summary>Debug: hides the post-process effects</summary>
    [FieldOffset(0x239)]
    [Source("debug menu \"Disable - PostProcessDraw\"")]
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
    [Source("debug menu \"Enable - BillBoardArea\"")]
    public bool DrawBillboardArea;

    /// <summary>Debug: draws the ID of each effect</summary>
    [FieldOffset(0x243)]
    [Source("debug menu \"Enable - FfxIdDraw\"; 26A0CA0 puts it into bit 0 of the drawer's +158")]
    public bool DrawEffectIds;

    /// <summary>Debug: draws the bounding box of each effect</summary>
    [FieldOffset(0x244)]
    [Source("debug menu \"Enable - FfxAabbDraw\"; 26A0CA0 puts it into bit 1 of the drawer's +158")]
    public bool DrawEffectBounds;

    /// <summary>Debug: effect that the menu creates</summary>
    [FieldOffset(0x248)]
    [Source("debug menu \"SFX-ID\"")]
    public int DebugCreateSfxId;

    /// <summary>Play speed of all effects, 1 = normal</summary>
    [FieldOffset(0x24C)]
    [Source("debug menu \"PlaySpeed Rate\", multiplied with the frame time in 26A0CA0")]
    public float PlaySpeed;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 60.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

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
    [Source("debug menu \"Enable - AlphaChack\"")]
    public bool EnableAlphaCheck;

    /// <summary>Debug: uses the old soft volume method</summary>
    [FieldOffset(0x25D)]
    [Source("debug menu \"Enable - OldVfxSoftVolume\"")]
    public bool EnableOldSoftVolume;

    /// <summary>Whether the new collision with the depth buffer is used</summary>
    [FieldOffset(0x25E)]
    [Source("debug menu \"Enable - NewVfxDepthHit\"")]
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
    [Source("debug menu \"Enable - NewMultiBillboard\" in 269B030")]
    public bool EnableNewMultiBillboard;

    /// <summary>Strength of the shadows on billboards</summary>
    [FieldOffset(0x268)]
    [Source("debug menu \"BillboardShadow Intensity\"; the constructor sets 1")]
    public float BillboardShadowIntensity;

    /// <summary>Debug: distance at which the menu creates an effect</summary>
    [FieldOffset(0x2B0)]
    [Source("debug menu \"SfxCreate-Distance\"")]
    public float DebugCreateDistance;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 162B8E0.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>Not named yet. Seen: set to the result of 6345E62; set to 0.</summary>
    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>Debug: blend mode used for all effects: -1 each effect's own, 0 modulate, 2 overlay</summary>
    [FieldOffset(0x2D0)]
    [Source("debug menu \"Debug Force ColorBlendMode\" in 269B030 with its choices")]
    public int ForcedColorBlendMode;

    /// <summary>Not named yet. Seen: set to 1388h.</summary>
    [FieldOffset(0x2D4)]
    public ulong Unk_2D4;

    /// <summary>Debug: uses the gravity set here for effects</summary>
    [FieldOffset(0x2DC)]
    [Source("debug menu, group \"Gravity Direction\"")]
    public bool OverrideGravityDirection;

    /// <summary>Debug: yaw and pitch of the gravity direction</summary>
    [FieldOffset(0x2E0)]
    [Source("debug menu, yaw and pitch control (27963F0) next to DirX, DirY and DirZ")]
    public Vector2 GravityAngle;

    /// <summary>Debug: X part of the gravity direction</summary>
    [FieldOffset(0x2E8)]
    [Source("debug menu \"DirX\"")]
    public float GravityDirectionX;

    /// <summary>Debug: Y part of the gravity direction</summary>
    [FieldOffset(0x2EC)]
    [Source("debug menu \"DirY\"")]
    public float GravityDirectionY;

    /// <summary>Debug: Z part of the gravity direction</summary>
    [FieldOffset(0x2F0)]
    [Source("debug menu \"DirZ\"")]
    public float GravityDirectionZ;

    /// <summary>Debug: length of the gravity vector</summary>
    [FieldOffset(0x2F4)]
    [Source("debug menu, group \"Gravity Direction\", default 1")]
    public float GravityLength;

    /// <summary>Debug: stops the update of the effect debugger</summary>
    [FieldOffset(0x2F8)]
    [Source("debug menu \"Disable - Debugger Proceed\"")]
    public bool DisableDebuggerProceed;

    /// <summary>Allocator of the list at LightListHead</summary>
    [FieldOffset(0x300)]
    [Source("head of the list made by 26A1D80")]
    public nint LightListAllocator;

    /// <summary>Sentinel node of the list of effect lights shown for debugging</summary>
    [FieldOffset(0x308)]
    [Source("269E3B0 walks it and writes \"Light[ID][index]\" at each entry within 50 m")]
    public nint LightListHead;

    /// <summary>Number of effect lights in the list</summary>
    [FieldOffset(0x310)]
    [Source("count of the list at +300 (2697820)")]
    public long LightCount;
}
