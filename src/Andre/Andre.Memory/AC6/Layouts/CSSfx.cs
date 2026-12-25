using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSfxImp. Creates and updates the visual effects (SFX) of the game</summary>
[GameClass("CS::CSSfxImp", Vtable = 0x3B13068, Size = 0x330)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct CSSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list at UpdatedSfxListHead</summary>
    [FieldOffset(0x10)]
    [Source("1622F70 frees the nodes of the list with it")]
    public nint UpdatedSfxListAllocator;

    /// <summary>Sentinel node of the list of effect instances that are updated each frame</summary>
    [FieldOffset(0x18)]
    [Source("1622F70 walks it and releases each effect")]
    public nint UpdatedSfxListHead;

    /// <summary>Number of effect instances in the update list</summary>
    [FieldOffset(0x20)]
    [Source("1625A60 copies it to +308 after the update")]
    public long UpdatedSfxCount;

    /// <summary>Allocator of the list at NewSfxListHead</summary>
    [FieldOffset(0x28)]
    [Source("1628630 allocates a node with it for each new effect")]
    public nint NewSfxListAllocator;

    /// <summary>Sentinel node of the list of effect instances created since the last update</summary>
    [FieldOffset(0x30)]
    [Source("1628630 adds each new effect; 1622F70 moves the entries to the list at +10")]
    public nint NewSfxListHead;

    /// <summary>Number of effect instances waiting to join the update list</summary>
    [FieldOffset(0x38)]
    [Source("1628630 raises it for each new effect")]
    public long NewSfxCount;

    /// <summary>Effects that react to their distance from the camera (allocator, head and count)</summary>
    [FieldOffset(0x40)]
    [Source("1627CB0 adds each new effect that uses external value 2000; 1627DB0 fills that value with the distance to the camera")]
    public nint CameraDistanceSfxSet;

    /// <summary>Effects that use external value 3 (allocator, head and count)</summary>
    [FieldOffset(0x58)]
    [Source("1627D30 adds each new effect that uses external value 3")]
    public nint ExternalValue3SfxSet;

    /// <summary>Shaders the effects use</summary>
    [FieldOffset(0x70)]
    [Source("1622F70 frees it, class seen there")]
    public CSFfxShaderContainer* ShaderContainer;

    /// <summary>
    /// Textures the effects use<br/>
    /// Points to a CS::CSFfxGxTextureRepository<br/>
    /// </summary>
    [FieldOffset(0x78)]
    [Source("1622F70 frees it, class seen there")]
    public nint TextureRepository;

    /// <summary>Models the effects use</summary>
    [FieldOffset(0x80)]
    [Source("1622F70 frees it, class seen there")]
    public CSFfxFlverContainer* ModelContainer;

    /// <summary>Plays the sounds that effects start</summary>
    [FieldOffset(0x88)]
    [Source("1622F70 frees it, class seen there")]
    public CSFfxSoundManager* SoundManager;

    /// <summary>Runs the effects and holds their settings</summary>
    [FieldOffset(0x90)]
    [Source("1621E20 creates it with 2697820")]
    public GXFfxSceneCtrl* SceneControl;

    /// <summary>Render layer that holds the effects</summary>
    [FieldOffset(0x98)]
    [Source("1621E20 creates it and adds the scene control's entity; 1625F60 adds it to a render scene, 16278F0 takes it out")]
    public GXSgLayerFlat* SceneLayer;

    /// <summary>External values that an effect gets when it is told to end</summary>
    [FieldOffset(0xA0)]
    [Source("inferred: 1619260 and 161A1E0 give it to an effect just before 2B50360 tells the effect to end")]
    public nint EndingSfxParameters;

    /// <summary>External values that every new effect gets</summary>
    [FieldOffset(0xA8)]
    [Source("16246F0 passes it to 269AF20 for each new effect")]
    public nint SharedSfxParameters;

    /// <summary>Not named yet. Seen: shr 1.</summary>
    [FieldOffset(0xB0)]
    public byte Unk_B0;

    /// <summary>Whether effects stand still in the next update</summary>
    [FieldOffset(0xB1)]
    [Source("126E930 sets it while the game is paused; 1625A60 then uses a frame time of 0 (0.0001 in a cutscene) and clears it")]
    public bool IsPauseRequested;

    /// <summary>Whether new effects get 1 as external value 3</summary>
    [FieldOffset(0xB2)]
    [Source("1628270 gives new effects 1 or 0 as external value 3")]
    public bool ExternalValue3;

    /// <summary>Allocator of the list at FileListHead</summary>
    [FieldOffset(0xB8)]
    [Source("1623C10 allocates a node with it")]
    public nint FileListAllocator;

    /// <summary>Sentinel node of the list of effect files that were asked for</summary>
    [FieldOffset(0xC0)]
    [Source("1623C10 appends each effect file it loads; 1625CC0 drops the ones that are done")]
    public nint FileListHead;

    /// <summary>Number of effect files in the list</summary>
    [FieldOffset(0xC8)]
    [Source("1623C10 raises it, 1625CC0 lowers it")]
    public long FileCount;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSSfxImp.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSSfxImp.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSSfxImp.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Ticket used to wait for the effect update, which runs on other threads</summary>
    [FieldOffset(0x180)]
    [Source("1625A60 starts a work item with 162A9E0 on it; 16280B0 waits for it")]
    public nint UpdateWork;

    /// <summary>Whether the effect update still runs on other threads</summary>
    [FieldOffset(0x188)]
    [Source("1625A60 sets it after the work item was started, 16280B0 clears it after the wait")]
    public bool IsUpdateRunning;

    /// <summary>Debug: moves the previewed effect to the point the camera looks at</summary>
    [FieldOffset(0x1D2)]
    [Source("debug menu \"PreviewSfx\" in 1624BB0, \"move to the point of interest\"")]
    public bool PreviewAtFocusPoint;

    /// <summary>Debug: creates an effect straight ahead of the camera, at DebugCameraDistance</summary>
    [FieldOffset(0x1D3)]
    [Source("debug menu \"CreateSfx\" in 1624BB0, \"use only the distance from the camera\"")]
    public bool CreateByCameraDistanceOnly;

    /// <summary>Debug: the player's shots create the chosen effect</summary>
    [FieldOffset(0x1D4)]
    [Source("debug menu \"CreateSfx\" in 1624BB0, \"replace by the player's shot\"")]
    public bool CreateAtPlayerShot;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1D5)]
    public byte Unk_1D5;

    /// <summary>Debug: effect that the menu creates</summary>
    [FieldOffset(0x1D8)]
    [Source("debug menu \"CreateSfx:SfxId\" in 1624BB0")]
    public int DebugSfxId;

    /// <summary>Debug: distance in metres from the camera at which the menu creates the effect</summary>
    [FieldOffset(0x1DC)]
    [Source("debug menu \"CreateSfx\", \"distance from the camera\", in 1624BB0")]
    public float DebugCameraDistance;

    /// <summary>Position and direction of the camera</summary>
    [FieldOffset(0x1E0)]
    [Source("1627BD0 copies the render camera's matrix each frame; 1627DB0 uses its position")]
    public Matrix4x4 CameraTransform;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x220)]
    public uint Unk_220;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x224)]
    public uint Unk_224;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x238)]
    [Source("1625A60 runs it while it is active")]
    public SfxDebugDrawer* DebugDrawer;

    /// <summary>Debug: moves a previewed effect around</summary>
    [FieldOffset(0x240)]
    [Source("debug menu \"movement\" page in 1624BB0; 162A9E0 updates it")]
    public nint DebugPreview;

    /// <summary>Not named yet. Seen: points to an object: reads its +6F (UInt8); address passed as rcx to 6585D78; passed as rcx to 279DD50.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Value new effects get as external value 30000; 0 or below = 1</summary>
    [FieldOffset(0x25C)]
    [Source("1628270 gives it to new effects as external value 30000, or 1 when it is 0 or below")]
    public float ExternalValue30000;

    /// <summary>Value new effects get as external value 30001; 0 or below = 1</summary>
    [FieldOffset(0x260)]
    [Source("1628270 gives it to new effects as external value 30001, or 1 when it is 0 or below")]
    public float ExternalValue30001;

    /// <summary>Not named yet. Seen: is an index into a table.</summary>
    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    /// <summary>Not named yet. Seen: compared with CS::CSSfxImp+2F8; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    /// <summary>Not named yet. Seen: compared with CS::CSSfxImp+2F0; compared with a calculation with CS::CSSfxImp+2F0; set to 0.</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Number of effect instances after the last update</summary>
    [FieldOffset(0x308)]
    [Source("1625A60 stores the number of effects at the end of the update")]
    public int UpdatedSfxCountCopy;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x310)]
    public ulong Unk_310;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;
}
