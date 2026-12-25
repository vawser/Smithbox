using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldBlockChr. Its size isn't known: the struct ends at the last field found. Characters of one map block</summary>
[GameClass("CS::WorldBlockChr")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct WorldBlockChr
{
    /// <summary>World information of the map block</summary>
    [FieldOffset(0x8)]
    [Source("constructor 971910 stores its argument; the map ID is read from it")]
    public nint BlockInfo;

    /// <summary>Map ID of the block</summary>
    [FieldOffset(0x10)]
    [Source("constructor 971910 copies it from BlockInfo")]
    public int MapId;

    /// <summary>The characters of the block</summary>
    [FieldOffset(0x78)]
    [Source("constructor 971910 builds it with 917EA0")]
    public ChrSet ChrSet;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD0)]
    public uint Unk_D0;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 29233D0; tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Number of entries of RemovedChrs that are already destroyed</summary>
    [FieldOffset(0x100)]
    [Source("972EA0 destroys up to 30 characters each time and goes on from here")]
    public int DestroyedChrCount;

    /// <summary>Number of entries in RemovedChrs</summary>
    [FieldOffset(0x104)]
    [Source("972EA0 stops when DestroyedChrCount reaches it")]
    public int RemovedChrCount;

    /// <summary>Characters taken over from the set, to be destroyed a few at a time</summary>
    [FieldOffset(0x108)]
    [Source("972EA0 walks it in steps of 10h and destroys the characters")]
    public nint RemovedChrs;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public byte Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;
}
