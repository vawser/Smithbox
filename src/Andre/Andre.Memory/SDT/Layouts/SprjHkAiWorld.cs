using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiWorld. The Havok AI world: navmesh, path search and silhouettes.</summary>
[GameClass("NS_SPRJ::SprjHkAiWorld", Vtable = 0x2B6FCC8, Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct SprjHkAiWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator, constructor FD8510")]
    public nint SectionsAllocator;

    /// <summary>Head of the map from section ID to the loaded navmesh section.</summary>
    [FieldOffset(0x10)]
    [Source("FD9730 adds a loaded navmesh section under its ID, FDB380 removes it")]
    public nint SectionsHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long SectionCount;

    /// <summary>Not named yet. Seen: address passed as rcx to 5A55F0; address passed as rcx to 5A5610; address passed as rcx to 5A5600.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Points to a hkaiWorld</summary>
    [FieldOffset(0x48)]
    [Source("FDAEC0 makes it")]
    public nint HavokWorld;

    [FieldOffset(0x50)]
    [Source("FDAEC0 makes it when there is a physics world")]
    public SprjHkAiPhysicsProxyListener* PhysicsListener;

    [FieldOffset(0x58)]
    [Source("FDAEC0 makes it")]
    public SprjHkAiCharacterListener* CharacterListener;

    /// <summary>Lets the Havok debugger show the navmesh.</summary>
    [FieldOffset(0x60)]
    [Source("FDB400 makes a hkaiViewerContext")]
    public nint ViewerContext;

    [FieldOffset(0x70)]
    [Source("FDAEC0 takes it from the settings and gives it to the physics listener")]
    public nint PhysicsWorld;

    /// <summary>Array of path requests of 0x70 bytes.</summary>
    [FieldOffset(0x78)]
    [Source("FDCFD0 allocates PathRequestCount of them, FDCF10 steps by 0x70")]
    public SprjHkAiPathFindingInfo* PathRequests;

    /// <summary>Number of entries in PathRequests.</summary>
    [FieldOffset(0x80)]
    [Source("FDCFD0 makes that many entries, FDCF10 wraps around at it")]
    public int PathRequestCount;

    [FieldOffset(0x84)]
    [Source("FDCF10 looks for a free request from the one after it")]
    public int LastPathRequestIndex;

    /// <summary>Working memory for path searches that do not wait in the queue.</summary>
    [FieldOffset(0x88)]
    [Source("FDCFD0 makes it, FDBBC0 searches with it")]
    public SprjHkAiPathFindingInfo* ImmediatePathRequest;

    /// <summary>Not named yet. Seen: add a calculation with NS_SPRJ::SprjHkAiWorld+90; and 1Fh; sar 5.</summary>
    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x98)]
    [Source("FDA9C0, FDC6D0, FD9820 and FD98E0 hold it while the requests are read or changed")]
    public DLPlainLightMutex PathRequestLock;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xCA)]
    public byte Unk_CA;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xCB)]
    public byte Unk_CB;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0xCC)]
    public byte Unk_CC;

    [FieldOffset(0xD0)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0xF8)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_F8;

    [FieldOffset(0x120)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    [FieldOffset(0x148)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_148;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x170)]
    public byte Unk_170;
}
