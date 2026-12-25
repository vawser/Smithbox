using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockChr. Characters of one map block</summary>
[GameClass("CS::WorldBlockChr", Vtable = 0x2C1C090, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct WorldBlockChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block.</summary>
    [FieldOffset(0x8)]
    [Source("529090 reads the map ID from it")]
    public nint BlockInfo;

    /// <summary>Map ID of the block.</summary>
    [FieldOffset(0x10)]
    [Source("529090 passes it on to find the characters of the block")]
    public int MapId;

    /// <summary>The characters of the block.</summary>
    [FieldOffset(0x78)]
    [Source("528000 destroys it with 4AB5B0")]
    public ChrSet ChrSet;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD0)]
    public uint Unk_D0;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt64); is an index into a table; tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Number of entries of RemovedChrs that are already destroyed.</summary>
    [FieldOffset(0xF0)]
    [Source("529720 destroys up to 30 characters each time and goes on from here")]
    public int DestroyedChrCount;

    /// <summary>Number of entries in RemovedChrs.</summary>
    [FieldOffset(0xF4)]
    [Source("529720 stops when DestroyedChrCount reaches it")]
    public int RemovedChrCount;

    /// <summary>Characters taken over from the set, to be destroyed a few at a time.</summary>
    [FieldOffset(0xF8)]
    [Source("529720 walks it in steps of 10h and destroys the characters")]
    public nint RemovedChrs;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public byte Unk_100;
}
