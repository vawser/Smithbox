using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockMap. The map pieces of one map block</summary>
[GameClass("NS_SPRJ::WorldBlockMap", Vtable = 0x29E38A8, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct WorldBlockMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map block the pieces belong to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 85D3F0 stores it")]
    public WorldBlockInfo* Info;

    /// <summary>Map area the block is in.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 85D3F0 stores it")]
    public WorldAreaMap* Area;

    /// <summary>Number of map pieces in the block.</summary>
    [FieldOffset(0xC0)]
    [Source("860510 takes it from the map file, 860980 sets 0")]
    public int MapPieceCount;

    /// <summary>Array of the block's map pieces.</summary>
    [FieldOffset(0xC8)]
    [Source("860510 makes MapIns entries of 190h bytes")]
    public nint MapPieces;

    /// <summary>Update list of the map pieces.</summary>
    [FieldOffset(0xD0)]
    [Source("assertion m_mapInsUpdateHelper in 860510")]
    public nint UpdateHelper;

    /// <summary>Number of map pieces that are shown.</summary>
    [FieldOffset(0xD8)]
    [Source("85DCC0 sets 0 and counts the pieces that share a group with the set at 38 and whose layer is in use; it counts anew when a group set or the layers changed; debug text 85F7F0")]
    public int ActiveMapInsCount;

    /// <summary>Number of map pieces that are kept loaded without being shown.</summary>
    [FieldOffset(0xDC)]
    [Source("85DCC0 counts the pieces that are not in ActiveMapInsCount but share a group with the set at 78; debug text 85F7F0")]
    public int BackreadMapInsCount;

    /// <summary>Number of map pieces that are not ready, by its debug text; nothing was found that counts them.</summary>
    [FieldOffset(0xE0)]
    [Source("debug text 85F7F0 prints it as NotReadyMapInsNum; apart from that only constructor 85D3F0 was found, which sets 0")]
    public int NotReadyMapInsCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to F0AF90.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::WorldBlockMap+F8; points to an object: reads its +0 (UInt32); returned by 861A60.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Number of map pieces with an entity ID.</summary>
    [FieldOffset(0x108)]
    [Source("860510 counts the pairs after it")]
    public int EntityIdCount;

    /// <summary>Array of pairs: entity ID and number of the map piece.</summary>
    [FieldOffset(0x110)]
    [Source("860510 fills it with pairs of 8 bytes")]
    public nint EntityIds;

    /// <summary>The map pieces are made.</summary>
    [FieldOffset(0x120)]
    [Source("860510 sets it, 860980 clears it")]
    public bool IsLoaded;
}
