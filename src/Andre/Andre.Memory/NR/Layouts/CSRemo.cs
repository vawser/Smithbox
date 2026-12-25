using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRemoImp. Access to the cutscene manager.</summary>
[GameClass("CS::CSRemoImp", Vtable = 0x2C7F248, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSRemo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor makes a CSRemoMan")]
    public CSRemoMan* RemoMan;

    [FieldOffset(0x24)]
    [Source("730E076 writes the area number of a map ID, at most 99")]
    public int MapArea;

    [FieldOffset(0x28)]
    [Source("inferred: 730E076 reads the block number of the map ID next to the area; the constructor sets 24 and 28 as a pair, same use as in ER")]
    public int MapBlock;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x35)]
    public byte Unk_35;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x36)]
    public byte Unk_36;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x37)]
    public byte Unk_37;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x3B)]
    public byte Unk_3B;

    /// <summary>Not named yet. Seen: compared with 0; set to 10000h.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x48)]
    public DLHybridStr_1_7_DLCodedStr_1 DLHybridStr_1_7_DLCodedStr_1;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;
}
