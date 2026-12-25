using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiWorld. The Havok AI world: navmesh, path search and moving obstacles.</summary>
[GameClass("CS::CSHkAiWorld", Vtable = 0x3AAC1F8, Size = 0x460)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x460)]
public unsafe struct CSHkAiWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x38)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x68)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_68;

    [FieldOffset(0x98)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_98;

    [FieldOffset(0xC8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_C8;

    [FieldOffset(0xF8)]
    [Source("map allocator, constructor 13E8B20")]
    public nint SectionsAllocator;

    /// <summary>Head of the map from section ID to the loaded navmesh section.</summary>
    [FieldOffset(0x100)]
    [Source("13F0A20 and 13EA4E0 look a navmesh section up in it")]
    public nint SectionsHead;

    [FieldOffset(0x108)]
    [Source("map size beside its head")]
    public long SectionCount;

    [FieldOffset(0x110)]
    [Source("map allocator, constructor 13E8B20")]
    public nint VolumeSectionsAllocator;

    /// <summary>Head of the map from section ID to the loaded navigation volume section, for flying.</summary>
    [FieldOffset(0x118)]
    [Source("13F0B60 and 13EA3F0 look up CSHkAiNaviVolumeSection objects in it")]
    public nint VolumeSectionsHead;

    [FieldOffset(0x120)]
    [Source("map size beside its head")]
    public long VolumeSectionCount;

    /// <summary>Points to a hkaiWorld</summary>
    [FieldOffset(0x160)]
    [Source("13F11F0 makes it")]
    public nint HavokWorld;

    /// <summary>
    /// The navmesh sections that Havok has loaded.<br/>
    /// Points to a hkaiStreamingCollection<br/>
    /// </summary>
    [FieldOffset(0x168)]
    [Source("13F11F0 makes it for the world")]
    public nint StreamingCollection;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 13E9840.</summary>
    [FieldOffset(0x178)]
    public ulong Unk_178;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Not named yet. Seen: set to a new object of 90h bytes; compared with 0; passed as rcx to 1E031B0.</summary>
    [FieldOffset(0x190)]
    public nint Unk_190;

    [FieldOffset(0x198)]
    [Source("13F11F0 makes it when there is a physics world")]
    public CSHkAiPhysicsProxyListener* PhysicsListener;

    [FieldOffset(0x1A0)]
    [Source("13F11F0 makes it")]
    public CSHkAiCharacterListener* CharacterListener;

    /// <summary>Not named yet. Seen: passed as rcx to 1E031B0; passed as rcx to 1D6E460; passed as rcx to 5A3FA6D.</summary>
    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 6412FAC; address passed as rcx to 146A790.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1D0)]
    [Source("13F11F0 takes it from the settings and gives it to the physics listener")]
    public nint PhysicsWorld;

    /// <summary>Array of path requests.</summary>
    [FieldOffset(0x1D8)]
    [Source("13F6500 allocates PathRequestCount of them")]
    public CSHkAiPathFindingInfo* PathRequests;

    [FieldOffset(0x1E0)]
    [Source("13F6500; size of the array")]
    public int PathRequestCount;

    /// <summary>Index of the request used last.</summary>
    [FieldOffset(0x1E4)]
    [Source("13F61B0 starts its search for a free request behind it")]
    public int LastPathRequest;

    /// <summary>Second array of path search requests.</summary>
    [FieldOffset(0x1E8)]
    [Source("13F6500 allocates a second array the same way, whose IDs start at 2001")]
    public nint ExtraRequests;

    [FieldOffset(0x1F0)]
    [Source("13F6500; size of ExtraRequests")]
    public int ExtraRequestCount;

    /// <summary>Third array of path search requests.</summary>
    [FieldOffset(0x1F8)]
    [Source("13F6500 allocates a third array the same way, whose IDs start at 1001")]
    public nint MoreRequests;

    [FieldOffset(0x200)]
    [Source("13F6500; size of MoreRequests")]
    public int MoreRequestCount;

    /// <summary>Not named yet. Seen: set to a calculation with CS::CSHkAiWorld+200; set to 0.</summary>
    [FieldOffset(0x204)]
    public uint Unk_204;

    /// <summary>Working memory for path searches that do not wait in the queue.</summary>
    [FieldOffset(0x208)]
    [Source("13F3830 uses it for a search that it runs at once")]
    public CSHkAiPathFindingInfo* ImmediatePathRequest;

    [FieldOffset(0x218)]
    [Source("held while the requests are read or changed")]
    public DLPlainLightMutex PathRequestLock;

    /// <summary>Lower corner of the box around all changed areas.</summary>
    [FieldOffset(0x260)]
    [Source("13F1F00 grows the box by each area it is given")]
    public Vector4 ChangedAreaMin;

    /// <summary>Upper corner of the box around all changed areas.</summary>
    [FieldOffset(0x270)]
    [Source("13F1F00 grows the box by each area it is given")]
    public Vector4 ChangedAreaMax;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 13F8350.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    /// <summary>Not named yet. Seen: copied to CS::CSHkAiWorld+2B0; tested for 0; set to 0.</summary>
    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x320)]
    public nint DLNonCopyable;

    /// <summary>The box of changed areas holds something.</summary>
    [FieldOffset(0x332)]
    [Source("13F1F00: the first area sets the box, later ones grow it")]
    public bool HasChangedArea;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x338)]
    public nint DLNonCopyable_338;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x368)]
    public nint DLNonCopyable_368;

    /// <summary>Not named yet. Seen: set to the result of 1CC46C0; compared with 0.</summary>
    [FieldOffset(0x37D)]
    public byte Unk_37D;

    /// <summary>Not named yet. Seen: divss 1000f.</summary>
    [FieldOffset(0x380)]
    public float Unk_380;

    /// <summary>vtable of an embedded CS::CSChrCostModifier, whose own fields aren't traced</summary>
    [FieldOffset(0x398)]
    public nint ChrCostModifier;

    /// <summary>Not named yet. Seen: passed as rcx to 175C130; tested for 0; set to 0.</summary>
    [FieldOffset(0x420)]
    public ulong Unk_420;

    /// <summary>Not named yet. Seen: passed as rcx to 175C130; tested for 0; set to 0.</summary>
    [FieldOffset(0x428)]
    public ulong Unk_428;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x430)]
    public nint DLNonCopyable_430;
}
