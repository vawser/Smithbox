using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockObj. The objects of one map block</summary>
[GameClass("NS_SPRJ::WorldBlockObj", Vtable = 0x29EB238, Size = 0x40410)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40410)]
public unsafe struct WorldBlockObj
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map block the objects belong to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 88CD20 stores it")]
    public WorldBlockInfo* Info;

    /// <summary>Memory of the block's objects.</summary>
    [FieldOffset(0xC0)]
    [Source("891AF0 makes it (CSObjInsBuffer.cpp)")]
    public nint ObjInsBuffer;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::WorldBlockObj+D8; points to a table of 8-byte steps (UInt64); used in sub with NS_SPRJ::WorldBlockObj+D8.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::WorldBlockObj+D0; set to NS_SPRJ::WorldBlockObj+D0; set to 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Number of objects in the block now.</summary>
    [FieldOffset(0x200E8)]
    [Source("891AF0 raises it with every object it adds; its loops over the objects end there")]
    public int ObjectCount;

    /// <summary>Number of objects from the map file.</summary>
    [FieldOffset(0x200F0)]
    [Source("891AF0 counts the objects of the map file and makes room for that many")]
    public int MapObjectCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x40100)]
    public ulong Unk_40100;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::WorldBlockObj+40110; tested for 0; set to 0.</summary>
    [FieldOffset(0x40108)]
    public ulong Unk_40108;

    /// <summary>Not named yet. Seen: set to NS_SPRJ::WorldBlockObj+40108; set to 0.</summary>
    [FieldOffset(0x40110)]
    public ulong Unk_40110;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x40118)]
    public ulong Unk_40118;

    /// <summary>Update list of the block's objects.</summary>
    [FieldOffset(0x40128)]
    [Source("891AF0 makes it with the entries the objects get")]
    public nint UpdateHelper;

    /// <summary>Number of objects with an entity ID.</summary>
    [FieldOffset(0x40134)]
    [Source("891AF0 counts the pairs after it")]
    public int EntityIdCount;

    /// <summary>Array of pairs: entity ID and handle of the object.</summary>
    [FieldOffset(0x40138)]
    [Source("891AF0 fills it with pairs of 8 bytes")]
    public nint EntityIds;

    /// <summary>Number of ladders in the block.</summary>
    [FieldOffset(0x40140)]
    [Source("891AF0 counts the entries after it; assertion text LadderLocateCollection")]
    public int LadderCount;

    /// <summary>Array of ladders: X, Y, Z and the handle of the object.</summary>
    [FieldOffset(0x40148)]
    [Source("891AF0 fills it with entries of 16 bytes")]
    public nint Ladders;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 894300.</summary>
    [FieldOffset(0x40158)]
    public ulong Unk_40158;

    /// <summary>Not named yet. Seen: set to the result of 894300; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x40160)]
    public ulong Unk_40160;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 894300.</summary>
    [FieldOffset(0x40170)]
    public ulong Unk_40170;

    /// <summary>Not named yet. Seen: set to the result of 894300; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x40178)]
    public ulong Unk_40178;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x40188)]
    public ulong Unk_40188;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x401A8)]
    public ulong Unk_401A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x401B8)]
    public ulong Unk_401B8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x401C0)]
    public ulong Unk_401C0;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x401D8)]
    public ulong Unk_401D8;

    /// <summary>The block's objects are made.</summary>
    [FieldOffset(0x40408)]
    [Source("891AF0 sets it at the end")]
    public bool IsLoaded;
}
