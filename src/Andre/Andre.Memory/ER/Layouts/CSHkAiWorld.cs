using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiWorld. The Havok AI world: navmesh, path search and silhouettes.</summary>
[GameClass("CS::CSHkAiWorld", Vtable = 0x2B87D28, Size = 0x290)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct CSHkAiWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x38)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_38;

    [FieldOffset(0x60)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x88)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_88;

    [FieldOffset(0xB0)]
    [Source("map allocator, constructor BDDD60")]
    public nint SectionsAllocator;

    /// <summary>Head of the map from section ID to the loaded navmesh section.</summary>
    [FieldOffset(0xB8)]
    [Source("BDF080 adds a loaded CSHkAiSection under its ID, BE1FF0 removes it")]
    public nint SectionsHead;

    [FieldOffset(0xC0)]
    [Source("map size beside its head")]
    public long SectionCount;

    /// <summary>Points to a hkaiWorld</summary>
    [FieldOffset(0xE8)]
    [Source("BE16B0 makes it")]
    public nint HavokWorld;

    [FieldOffset(0xF0)]
    [Source("BE16B0 makes it when there is a physics world")]
    public CSHkAiPhysicsProxyListener* PhysicsListener;

    [FieldOffset(0xF8)]
    [Source("BE16B0 makes it")]
    public CSHkAiCharacterListener* CharacterListener;

    /// <summary>Not named yet. Seen: passed as rcx to 1684500; passed as rcx to 1401CA0; tested for 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to C58B90; address passed as rcx to C58AA0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x128)]
    [Source("BE16B0 takes it from the settings and gives it to the physics listener")]
    public nint PhysicsWorld;

    /// <summary>Array of path requests of 0x68 bytes.</summary>
    [FieldOffset(0x130)]
    [Source("BE3E70 allocates PathRequestCount of them")]
    public CSHkAiPathFindingInfo* PathRequests;

    [FieldOffset(0x138)]
    [Source("size of the array")]
    public int PathRequestCount;

    [FieldOffset(0x13C)]
    [Source("BE37B0 looks for a free request from the one after it")]
    public int LastPathRequestIndex;

    /// <summary>Working memory for path searches that do not wait in the queue.</summary>
    [FieldOffset(0x140)]
    [Source("BE30C0 uses it for a search that it runs at once")]
    public CSHkAiPathFindingInfo* ImmediatePathRequest;

    [FieldOffset(0x150)]
    [Source("held while the requests are read or changed")]
    public DLPlainLightMutex PathRequestLock;

    /// <summary>Lock of HasChangedArea, ChangedAreaMin and ChangedAreaMax.</summary>
    [FieldOffset(0x180)]
    [Source("BE2080 takes it through 1F0C800 before it reads or grows the box")]
    public DLPlainSpinLock ChangedAreaLock;

    /// <summary>Lower corner of the box around all changed areas.</summary>
    [FieldOffset(0x190)]
    [Source("BE2080 grows the box by each area it is given")]
    public Vector4 ChangedAreaMin;

    /// <summary>Upper corner of the box around all changed areas.</summary>
    [FieldOffset(0x1A0)]
    [Source("BE2080 grows the box by each area it is given")]
    public Vector4 ChangedAreaMax;

    [FieldOffset(0x1B0)]
    [Source("held while BE1C00 and BE1C50 add or remove a silhouette generator")]
    public DLPlainLightMutex SilhouetteLock;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1E1)]
    public byte Unk_1E1;

    [FieldOffset(0x1E2)]
    [Source("the first area sets the box, later ones grow it")]
    public bool HasChangedArea;

    /// <summary>vtable of an embedded CS::CSChrCostModifier, whose own fields aren't traced</summary>
    [FieldOffset(0x200)]
    public nint ChrCostModifier;

    /// <summary>vtable of an embedded CS::CSChrCostModifier_STPLosSpecial, whose own fields aren't traced</summary>
    [FieldOffset(0x248)]
    public nint ChrCostModifier_STPLosSpecial;
}
