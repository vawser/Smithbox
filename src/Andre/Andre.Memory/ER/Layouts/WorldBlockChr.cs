using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockChr. Characters of one map block</summary>
[GameClass("CS::WorldBlockChr", Vtable = 0x2A51538, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct WorldBlockChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block</summary>
    [FieldOffset(0x8)]
    [Source("constructor 516D60 stores its argument; the map ID is read from it")]
    public nint BlockInfo;

    /// <summary>Map ID of the block</summary>
    [FieldOffset(0x10)]
    [Source("constructor 516D60 copies it from BlockInfo")]
    public int MapId;

    /// <summary>The characters of the block</summary>
    [FieldOffset(0x78)]
    [Source("constructor 516D60 builds it with 4927F0")]
    public ChrSet ChrSet;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD0)]
    public uint Unk_D0;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to E1D770; tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Number of entries of RemovedChrs that are already destroyed</summary>
    [FieldOffset(0xF0)]
    [Source("518290 destroys up to 30 characters each time and goes on from here")]
    public int DestroyedChrCount;

    /// <summary>Number of entries in RemovedChrs</summary>
    [FieldOffset(0xF4)]
    [Source("518290 stops when DestroyedChrCount reaches it")]
    public int RemovedChrCount;

    /// <summary>Characters taken over from the set, to be destroyed a few at a time</summary>
    [FieldOffset(0xF8)]
    [Source("518290 walks it in steps of 10h and destroys the characters")]
    public nint RemovedChrs;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public byte Unk_100;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 116780.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;
}
