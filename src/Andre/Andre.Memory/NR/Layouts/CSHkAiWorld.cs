using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiWorld. Its size isn't known: the struct ends at the last field found. The Havok AI world: navmesh, path search and silhouettes.</summary>
[GameClass("CS::CSHkAiWorld")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D0)]
public unsafe struct CSHkAiWorld
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x28)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x50)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x78)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_78;

    [FieldOffset(0xA0)]
    [Source("map allocator, D1E940 hands the map to D1E4D0 when it ends")]
    public nint SectionsAllocator;

    /// <summary>Head of the map from section ID to the loaded navmesh section.</summary>
    [FieldOffset(0xA8)]
    [Source("D1F4E0 looks the ID of a loaded section up before it adds it, D1F680 finds a section by its ID")]
    public nint SectionsHead;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Points to a hkaiWorld</summary>
    [FieldOffset(0xD8)]
    [Source("D22180 makes it")]
    public nint HavokWorld;

    [FieldOffset(0xE0)]
    [Source("D22180 makes it when there is a physics world")]
    public CSHkAiPhysicsProxyListener* PhysicsListener;

    [FieldOffset(0xE8)]
    [Source("D22180 makes it")]
    public CSHkAiCharacterListener* CharacterListener;

    /// <summary>Not named yet. Seen: passed as rcx to 181B9E0; passed as rcx to 158AAC0; passed as rcx to 5CF5B4.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x118)]
    [Source("D22180 takes it from the settings and gives it to the physics listener")]
    public nint PhysicsWorld;

    /// <summary>Array of path requests of 0x68 bytes.</summary>
    [FieldOffset(0x120)]
    [Source("same use as in ER, function D1FA60")]
    public CSHkAiPathFindingInfo* PathRequests;

    [FieldOffset(0x128)]
    [Source("size of the array")]
    public int PathRequestCount;

    [FieldOffset(0x12C)]
    [Source("D24880 looks for a free request from the one after it")]
    public int LastPathRequestIndex;

    /// <summary>Working memory for path searches that do not wait in the queue.</summary>
    [FieldOffset(0x130)]
    [Source("D242A0 uses it for a search that it runs at once")]
    public CSHkAiPathFindingInfo* ImmediatePathRequest;

    [FieldOffset(0x140)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint PathRequestLock;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x170)]
    public nint DLNonCopyable;

    /// <summary>Lower corner of the box around all changed areas.</summary>
    [FieldOffset(0x180)]
    [Source("D22F10 takes it from the area it is given, same use as in ER")]
    public Vector4 ChangedAreaMin;

    /// <summary>Upper corner of the box around all changed areas.</summary>
    [FieldOffset(0x190)]
    [Source("D22F10 takes it from the area it is given, same use as in ER")]
    public Vector4 ChangedAreaMax;

    [FieldOffset(0x1A0)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint SilhouetteLock;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1D1)]
    public byte Unk_1D1;

    [FieldOffset(0x1D2)]
    [Source("D22F10: the first area sets the box, later ones grow it")]
    public bool HasChangedArea;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to D254B0.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Not named yet. Seen: inc.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x208)]
    public ulong Unk_208;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>vtable of an embedded CS::CSChrCostModifier, whose own fields aren't traced</summary>
    [FieldOffset(0x220)]
    public nint ChrCostModifier;

    [FieldOffset(0x268)]
    public CSHkAiNaviMeshCostModifierBase HkAiNaviMeshCostModifierBase;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>Not named yet. Seen: passed as rcx to 181B9E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;
}
