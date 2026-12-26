using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXFFX::GXFfxSceneCtrl</summary>
[GameClass("GXFFX::GXFfxSceneCtrl", Vtable = 0x3269EC0, Size = 0x5D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5D0)]
public unsafe struct GXFfxSceneCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Entity that puts the effects into the render scene</summary>
    [FieldOffset(0x8)]
    [Source("3ED4B0 creates it")]
    public GXSgEntity* SceneEntity;

    /// <summary>Allocator of the effect scene</summary>
    [FieldOffset(0x10)]
    [Source("containers and pools of the class are created with it")]
    public nint Allocator;

    /// <summary>Creates and updates the effects</summary>
    [FieldOffset(0x18)]
    [Source("3ED4B0 creates it; 3EE030 updates it")]
    public GXFfxManager* EffectManager;

    /// <summary>Whether the effects are updated and drawn</summary>
    [FieldOffset(0x20)]
    [Source("1111720 writes it; 3EE030 and 3EE190 return at once when it is 0")]
    public bool IsUpdateEnabled;

    /// <summary>Holds the buffers and states the effects are drawn with</summary>
    [FieldOffset(0x28)]
    [Source("433F20, a virtual function of GXFFX::GXFfxAdapter, creates and stores it; 3EE030 updates it")]
    public GXFfxGraphicsResourceManager* GraphicsResourceManager;

    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Whether this object started the effect library</summary>
    [FieldOffset(0x44)]
    [Source("the constructor starts the library (568860) when it is 0 and sets it; 3ED810 stops it again")]
    public bool OwnsEffectLibrary;

    /// <summary>Points to a NS_SPRJ::SprjFfxSoundManager</summary>
    [FieldOffset(0x48)]
    public nint FfxSoundManager;

    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 24C6630; passed as rcx to 19DD420; tested for 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 19DE880; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;

    /// <summary>Not named yet. Seen: passed as rcx to 44DA20; passed as rcx to 19DD420; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xAF)]
    public byte Unk_AF;

    /// <summary>Bit mask of the draw groups whose effects are hidden, collected during the frame</summary>
    [FieldOffset(0xD0)]
    [Source("3EE030 moves it to +D4 each frame and clears it")]
    public uint HiddenDrawMask;

    /// <summary>Bit mask of the draw groups whose effects are hidden, from the last frame</summary>
    [FieldOffset(0xD4)]
    [Source("3EE030 copies +D0 into it")]
    public uint LastHiddenDrawMask;

    /// <summary>Render scene the effects are in</summary>
    [FieldOffset(0xE0)]
    [Source("3EEEC0 reads the screen size from it; 3ED810 gives it up")]
    public nint RenderScene;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>First of two render targets of half the screen size</summary>
    [FieldOffset(0x100)]
    [Source("3EEEC0 creates it with half the width and height of the screen")]
    public GXRenderTarget2D* HalfSizeTarget1;

    /// <summary>Second of two render targets of half the screen size</summary>
    [FieldOffset(0x108)]
    [Source("3EEEC0 creates it with half the width and height of the screen")]
    public GXRenderTarget2D* HalfSizeTarget2;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x110)]
    [Source("SprjSfxImp hands it over; 3EE030 sets its switches")]
    public SprjFfxDebugDrawer* DebugDrawer;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0x160)]
    public nint GXTestVolume;

    /// <summary>Size of the work memory of each update thread, in bytes</summary>
    [FieldOffset(0x440)]
    [Source("3EF0F0 and 3F2830 allocate this many bytes from +448")]
    public int WorkMemorySize;

    /// <summary>Allocator of the work memory of the update threads</summary>
    [FieldOffset(0x448)]
    [Source("second allocator argument of 3EC070, set to +10 when none is given; 3EF0F0 and 3F2830 use it")]
    public nint WorkMemoryAllocator;

    /// <summary>Shader buffer with the number table for noise</summary>
    [FieldOffset(0x450)]
    [Source("3EC070 fills 2000h bytes with a shuffled table of the numbers 0 to 255, twice; 3EE190 binds it before the effects are drawn")]
    public nint NoisePermutationBuffer;

    /// <summary>Lock of the two lists of effect files</summary>
    [FieldOffset(0x460)]
    [Source("3F2EE0, 3F2F50 and 3F2A20 lock it")]
    public DLPlainSpinLock ResourceListLock;

    /// <summary>Allocator of the list of used effect files</summary>
    [FieldOffset(0x470)]
    [Source("allocator part of the vector at +478")]
    public nint UsedResourcesAllocator;

    /// <summary>Start of the list of effect IDs whose files got a user</summary>
    [FieldOffset(0x478)]
    [Source("3F2EE0 adds an ID; 3F2A20 reports the list to the game")]
    public nint UsedResourcesBegin;

    /// <summary>End of the list of effect IDs whose files got a user</summary>
    [FieldOffset(0x480)]
    [Source("3F2A20 sets it back to the start after the frame")]
    public nint UsedResourcesEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x488)]
    [Source("third pointer of the vector at +470 (3EC070)")]
    public nint UsedResourcesCapacityEnd;

    /// <summary>Allocator of the list of released effect files</summary>
    [FieldOffset(0x490)]
    [Source("allocator part of the vector at +498")]
    public nint ReleasedResourcesAllocator;

    /// <summary>Start of the list of effect IDs whose files lost a user</summary>
    [FieldOffset(0x498)]
    [Source("3F2F50 adds an ID; 3F2A20 reports the list to the game")]
    public nint ReleasedResourcesBegin;

    /// <summary>End of the list of effect IDs whose files lost a user</summary>
    [FieldOffset(0x4A0)]
    [Source("3F2A20 sets it back to the start after the frame")]
    public nint ReleasedResourcesEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x4A8)]
    [Source("third pointer of the vector at +490 (3EC070)")]
    public nint ReleasedResourcesCapacityEnd;

    /// <summary>Whether the game is told which effect files are in use</summary>
    [FieldOffset(0x4B0)]
    [Source("3ED4B0 registers the callbacks 3F2EE0 and 3F2F50 only when it is set")]
    public bool ReportsResourceUse;

    /// <summary>Debug: hides the effects that are drawn as post-processing, such as light shafts</summary>
    [FieldOffset(0x4B1)]
    [Source("debug menu \"Disable - PostProcessDraw\" in 3EF9C0; 411580, 4571F0 and 46EA0A leave their drawing out when it is set")]
    public bool DisablePostProcessDraw;

    /// <summary>Debug: meant to turn off the soft sprite shader. Not used in this game.</summary>
    [FieldOffset(0x4B2)]
    [Source("debug menu \"Disable - SoftSpriteShader\" in 3EF9C0; nothing reads it")]
    public bool DisableSoftSpriteShader;

    /// <summary>Debug: meant to turn off the bump sprite shader. Not used in this game.</summary>
    [FieldOffset(0x4B3)]
    [Source("debug menu \"Disable - BumpSpriteShader\" in 3EF9C0; nothing reads it")]
    public bool DisableBumpSpriteShader;

    /// <summary>Debug: meant to turn off the specular sprite shader. Not used in this game.</summary>
    [FieldOffset(0x4B4)]
    [Source("debug menu \"Disable - SpecularSpriteShader\" in 3EF9C0; nothing reads it")]
    public bool DisableSpecularSpriteShader;

    /// <summary>Debug: turns off the effect interaction</summary>
    [FieldOffset(0x4B5)]
    [Source("debug menu \"Disable - InteractionDisable\" in 3EF9C0; 409F76 and 419415 leave the step out when it is set")]
    public bool DisableInteraction;

    /// <summary>Debug: stops the update of the effect interaction</summary>
    [FieldOffset(0x4B6)]
    [Source("debug menu \"Disable - InteractionUpdateDisable\" in 3EF9C0; 409E30 and 419308 leave the update out when it is set")]
    public bool DisableInteractionUpdate;

    /// <summary>Debug: turns all effects off</summary>
    [FieldOffset(0x4B7)]
    [Source("debug menu \"SFX-OFF\" in 3EF9C0; 3EE190 draws nothing and 3EE8F0 creates no effect while it is set")]
    public bool DisableSfx;

    /// <summary>Debug: meant to log each effect that is created. Not used in this game.</summary>
    [FieldOffset(0x4B8)]
    [Source("debug menu \"Enable - Log(CreateSfx)\" in 3EF9C0; nothing reads it")]
    public bool EnableCreateLog;

    /// <summary>Debug: meant to hide the models in effects. Not used in this game.</summary>
    [FieldOffset(0x4B9)]
    [Source("debug menu \"Disable - Model\" in 3EF9C0; nothing reads it")]
    public bool DisableModel;

    /// <summary>Debug: meant to log the models in effects. Not used in this game.</summary>
    [FieldOffset(0x4BA)]
    [Source("debug menu \"Enable - DebugLogModel\" in 3EF9C0; nothing reads it")]
    public bool EnableModelLog;

    /// <summary>Debug: turns off the light shafts</summary>
    [FieldOffset(0x4BB)]
    [Source("debug menu \"Disable - DebugLightShaft\" in 3EF9C0; 411580 draws no light shaft when it is set")]
    public bool DisableLightShaft;

    /// <summary>Debug: draws the area of the billboards</summary>
    [FieldOffset(0x4BC)]
    [Source("debug menu \"Enable - BillBoardArea\" in 3EF9C0; 4571F0 reads it")]
    public bool DrawBillboardArea;

    /// <summary>Debug: draws the ID of each effect</summary>
    [FieldOffset(0x4BD)]
    [Source("debug menu \"Enable - FfxIdDraw\" in 3EF9C0; 1112430 sets it when the info level is not 0; 3EE030 gives it to the drawer")]
    public bool DrawEffectIds;

    /// <summary>Debug: draws the bounding box of each effect</summary>
    [FieldOffset(0x4BE)]
    [Source("debug menu \"Enable - FfxAabbDraw\" in 3EF9C0; 3EE030 gives it to the drawer")]
    public bool DrawEffectBounds;

    /// <summary>Debug: effect that the menu creates</summary>
    [FieldOffset(0x4C0)]
    [Source("debug menu \"SFX-ID\" in 3EF9C0")]
    public int DebugCreateSfxId;

    /// <summary>Play speed of all effects, 1 = normal</summary>
    [FieldOffset(0x4C4)]
    [Source("3EE030 multiplies the frame time with it; debug menu 3EF9C0")]
    public float PlaySpeed;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 60.</summary>
    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    /// <summary>Debug: meant to draw effects that are out of view too. Not used in this game.</summary>
    [FieldOffset(0x4D4)]
    [Source("debug menu \"Disable - Culling\" in 3EF9C0; nothing reads it")]
    public bool DisableCulling;

    /// <summary>Whether blending with premultiplied alpha is on</summary>
    [FieldOffset(0x4D7)]
    [Source("debug menu \"Enable - PreAlphaMul Blend\" in 3EF9C0; 1 from the constructor; 40A23F, 4196F6 and 46FBEE read it")]
    public bool EnablePreAlphaBlend;

    /// <summary>Debug: draws the effects as wireframes</summary>
    [FieldOffset(0x4D8)]
    [Source("debug menu \"Enable - Wireframe\" in 3EF9C0; 471AC9 picks another render state when it is set")]
    public bool EnableWireframe;

    /// <summary>Debug: meant to show the transparency of the effects. Not used in this game.</summary>
    [FieldOffset(0x4D9)]
    [Source("debug menu \"Enable - AlphaChack\" in 3EF9C0; nothing reads it")]
    public bool EnableAlphaCheck;

    /// <summary>Meant to give particles the older blur. Not used in this game.</summary>
    [FieldOffset(0x4DA)]
    [Source("debug menu \"Enable - OldParticleBlur\" in 3EF9C0; nothing reads it")]
    public bool EnableOldParticleBlur;

    /// <summary>Meant as the strength of the shadow on billboards. Not used in this game.</summary>
    [FieldOffset(0x4DC)]
    [Source("debug menu \"BillboardShadow Intensity\" in 3EF9C0; 1 from the constructor; nothing reads it")]
    public float BillboardShadowIntensity;

    /// <summary>Debug: distance from the camera at which the menu creates an effect</summary>
    [FieldOffset(0x520)]
    [Source("debug menu \"SfxCreate-Distance\" in 3EF9C0; 3F18B0 multiplies the camera's direction with it; 10 at the start")]
    public float DebugCreateDistance;

    /// <summary>Debug: allocator of the list at DebugSfxListHead</summary>
    [FieldOffset(0x528)]
    [Source("3F19D0 adds a node with it")]
    public nint DebugSfxListAllocator;

    /// <summary>Debug: head node of the list of effects created from the menu</summary>
    [FieldOffset(0x530)]
    [Source("3F19D0 adds the effect the menu created; the menu entry Delete-Sfx ends them")]
    public nint DebugSfxListHead;

    /// <summary>Debug: number of effects created from the menu</summary>
    [FieldOffset(0x538)]
    [Source("count of the list at +528")]
    public long DebugSfxCount;

    /// <summary>Debug: meant as the blend mode for all effects: -1 each effect's own, 0 modulate, 2 overlay. Not used in this game.</summary>
    [FieldOffset(0x540)]
    [Source("debug menu \"Debug Force ColorBlendMode\" in 3EF9C0 with the choices Ffx, Modulate and Overlay; nothing reads it")]
    public int ForcedColorBlendMode;

    [FieldOffset(0x544)]
    public uint Unk_544;

    /// <summary>Number of effect parts updated in the frame</summary>
    [FieldOffset(0x548)]
    [Source("3EF0F0 and 3F2830 store the count after the update")]
    public int UpdatedEntityCount;

    /// <summary>Debug: whether the sound IDs that effects use are collected</summary>
    [FieldOffset(0x54C)]
    [Source("debug menu \"Enable - DebugSoundIdCollect\" in 3EF9C0; 3F1BF0 and 406010 check it")]
    public bool DebugCollectSoundIds;

    /// <summary>Debug: allocator of the set at DebugSoundIdsHead</summary>
    [FieldOffset(0x558)]
    [Source("allocator part of the hash set at +550")]
    public nint DebugSoundIdsAllocator;

    /// <summary>Debug: head node of the set of collected sound IDs</summary>
    [FieldOffset(0x560)]
    [Source("3F1BF0 adds an ID, 3F1D90 empties the set")]
    public nint DebugSoundIdsHead;

    /// <summary>Debug: number of collected sound IDs</summary>
    [FieldOffset(0x568)]
    [Source("count of the hash set at +550")]
    public long DebugSoundIdCount;

    /// <summary>Debug: allocator of the bucket table of the set of sound IDs</summary>
    [FieldOffset(0x570)]
    [Source("allocator part of the vector at +578, set by the constructor 3EC070")]
    public nint DebugSoundIdBucketsAllocator;

    /// <summary>Debug: bucket table of the set of sound IDs</summary>
    [FieldOffset(0x578)]
    [Source("3ED350 frees it and clears the three pointers")]
    public nint DebugSoundIdBuckets;

    /// <summary>Debug: end of the bucket table</summary>
    [FieldOffset(0x580)]
    [Source("second pointer of the vector at +578 (3EC070, 3ED350)")]
    public nint DebugSoundIdBucketsEnd;

    /// <summary>Debug: end of the bucket table's memory</summary>
    [FieldOffset(0x588)]
    [Source("third pointer of the vector at +578 (3EC070, 3ED350)")]
    public nint DebugSoundIdBucketsCapacityEnd;

    /// <summary>Debug: meant to stop the effect debugger from going on. Not used in this game.</summary>
    [FieldOffset(0x5A0)]
    [Source("debug menu \"Disable - Debugger Proceed\" in 3EF9C0; nothing reads it")]
    public bool DisableDebuggerProceed;

    /// <summary>Allocator of the list at LightListHead</summary>
    [FieldOffset(0x5B0)]
    [Source("allocator part of the list at +5B8")]
    public nint LightListAllocator;

    /// <summary>Sentinel node of the list of effect lights shown for debugging</summary>
    [FieldOffset(0x5B8)]
    [Source("3EE190 walks it and writes \"Light[ID][index]\" at each entry within 50 m")]
    public nint LightListHead;

    /// <summary>Number of effect lights in the list</summary>
    [FieldOffset(0x5C0)]
    [Source("count of the list at +5B0")]
    public long LightCount;
}
