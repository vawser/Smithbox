using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSfxImp</summary>
[GameClass("NS_SPRJ::SprjSfxImp", Vtable = 0x2BA6728, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct SprjSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list at UpdatedSfxListHead</summary>
    [FieldOffset(0x10)]
    [Source("constructor 110F440 gives it the heap; 1111720 frees nodes with it")]
    public nint UpdatedSfxListAllocator;

    /// <summary>Sentinel node of the list of effect instances that are updated each frame</summary>
    [FieldOffset(0x18)]
    [Source("1111720 walks it each frame, updates the effect in each node (+10) and removes the ones that ended")]
    public nint UpdatedSfxListHead;

    /// <summary>Number of effect instances in the update list</summary>
    [FieldOffset(0x20)]
    [Source("1111720 lowers it for each effect that ended")]
    public long UpdatedSfxCount;

    /// <summary>Allocator of the list at NewSfxListHead</summary>
    [FieldOffset(0x28)]
    [Source("1111E70 allocates a node with it for each new effect")]
    public nint NewSfxListAllocator;

    /// <summary>Sentinel node of the list of effect instances created since the last update</summary>
    [FieldOffset(0x30)]
    [Source("1111E70 adds a node for each new effect; 1111720 moves them to the list at +18")]
    public nint NewSfxListHead;

    /// <summary>Number of effect instances waiting to join the update list</summary>
    [FieldOffset(0x38)]
    [Source("1111E70 raises it for each new effect")]
    public long NewSfxCount;

    /// <summary>Holds the shaders of the effects</summary>
    [FieldOffset(0x40)]
    [Source("constructor 110F440 creates it and gives it to the scene control")]
    public SprjFfxShaderContainer* ShaderContainer;

    /// <summary>
    /// Finds the textures of the effects<br/>
    /// Points to a NS_SPRJ::SprjFfxGxTextureRepository<br/>
    /// </summary>
    [FieldOffset(0x48)]
    [Source("constructor 110F440 creates it and gives it to the scene control")]
    public nint TextureRepository;

    /// <summary>Holds the models used in effects</summary>
    [FieldOffset(0x50)]
    [Source("constructor 110F440 creates it and gives it to the scene control")]
    public SprjFfxFlverContainer* ModelContainer;

    /// <summary>
    /// Plays the sounds that effects ask for<br/>
    /// Points to a NS_SPRJ::SprjFfxSoundManager<br/>
    /// </summary>
    [FieldOffset(0x58)]
    [Source("constructor 110F440 creates it and gives it to the scene control")]
    public nint SoundManager;

    /// <summary>Runs the effects and holds their settings</summary>
    [FieldOffset(0x60)]
    [Source("constructor 110F440 creates it with 3EC070")]
    public GXFfxSceneCtrl* SceneControl;

    /// <summary>Render layer that holds the effects</summary>
    [FieldOffset(0x68)]
    [Source("constructor 110F440 creates it; 1111C30 links the scene control's entity to it")]
    public GXSgLayerFlat* SceneLayer;

    /// <summary>External values for effects that end: value 0 (terminate) set to 1</summary>
    [FieldOffset(0x70)]
    [Source("110DCC0 passes it to an effect that should end")]
    public nint EndSfxParameters;

    /// <summary>Not named yet. Seen: set to 0; set to 3Ch.</summary>
    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>Whether effects should pause in this frame</summary>
    [FieldOffset(0x7D)]
    [Source("FC9130 and FC93D0 set it; 1111720 then moves the effects by no time and clears it")]
    public bool IsPauseRequested;

    /// <summary>Whether the running effects are updated</summary>
    [FieldOffset(0x7E)]
    [Source("1111690 stores it; 1111720 copies it to the scene control's IsUpdateEnabled each frame")]
    public bool IsUpdateEnabled;

    /// <summary>Debug: whether display groups hide effects. Not used in this game.</summary>
    [FieldOffset(0x7F)]
    [Source("only the menu switch Disp Group Enable in 1112650 uses it; nothing reads it")]
    public bool IsDisplayGroupEnabled;

    /// <summary>Debug: whether a previewed effect is put where the camera looks</summary>
    [FieldOffset(0x80)]
    [Source("setting PreviewSfx:MoveToLookAtPos; 1 from constructor 110F440")]
    public bool PreviewMovesToLookAt;

    /// <summary>Debug: whether a test effect takes only its place from the camera and not the direction</summary>
    [FieldOffset(0x81)]
    [Source("setting CreateSfx:UseCameraDistOnly; 1 from constructor 110F440; 11121D0 then keeps only the position and drops the camera's rotation")]
    public bool DebugUseCameraDistance;

    /// <summary>Debug: whether a test effect is lit like the player. Not used in this game.</summary>
    [FieldOffset(0x82)]
    [Source("only the setting CreateSfx:ReplaceShByPlayer in 1110CE0 and 1112650 uses it; 1112B20 doesn't read it")]
    public bool DebugUsePlayerLight;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x83)]
    public byte Unk_83;

    /// <summary>Debug: ID of the effect the menu creates</summary>
    [FieldOffset(0x84)]
    [Source("the menu in 1112650 creates an effect with it")]
    public int DebugCreateSfxId;

    /// <summary>Debug: distance from the camera at which the menu creates an effect</summary>
    [FieldOffset(0x88)]
    [Source("10 from constructor 110F440; 11121D0 multiplies it with the camera direction")]
    public float DebugCreateDistance;

    /// <summary>Position and direction of the camera</summary>
    [FieldOffset(0x90)]
    [Source("1111C80 stores it each frame; 11121D0 takes the position and direction from it")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Debug: first handle of the light data on the player, given to test effects, -1 = none</summary>
    [FieldOffset(0xD0)]
    [Source("11116A0 stores the player's handle (A2C2B0, 9F5D50); 1112B20 gives it to each test effect")]
    public ulong PlayerLightHandle1;

    /// <summary>Debug: second handle of the light data on the player, given to test effects, -1 = none</summary>
    [FieldOffset(0xD8)]
    [Source("11116A0 stores the player's handle (A2C2B0, 9F5D50); 1112B20 gives it to each test effect")]
    public ulong PlayerLightHandle2;

    /// <summary>Debug: text shown for each effect: 0 none, 1 its ID, 2 details</summary>
    [FieldOffset(0xE0)]
    [Source("setting Game.Sfx.Debug.DefaultInfoLv; the menu in 1112650 lists the levels")]
    public int DebugInfoLevel;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0xE8)]
    [Source("constructor 110F440 creates it; 1111720 draws it")]
    public SprjFfxDebugDrawer* DebugDrawer;

    /// <summary>Debug: moves an effect along a line or circle</summary>
    [FieldOffset(0xF0)]
    [Source("constructor 110F440 creates it; 1111720 updates it with 110AEF0")]
    public TestEffectMover* TestEffectMover;

    /// <summary>Debug: window with the effect settings</summary>
    [FieldOffset(0xF8)]
    [Source("1111D40 opens the window Sfx, 1112540 closes it")]
    public nint DebugWindow;
}
