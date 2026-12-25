using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRemoImp. Access to the cutscene manager.</summary>
[GameClass("CS::CSRemoImp", Vtable = 0x2B550F8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSRemo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor makes a CSRemoMan")]
    public CSRemoMan* RemoMan;

    [FieldOffset(0x24)]
    [Source("59258B7 writes the area number of a map ID, at most 99")]
    public int MapArea;

    [FieldOffset(0x28)]
    [Source("59258B7 writes the block number of a map ID, at most 99")]
    public int MapBlock;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2C)]
    public byte Unk_2C;

    [FieldOffset(0x2D)]
    public byte Unk_2D;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2E)]
    public byte Unk_2E;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2F)]
    public byte Unk_2F;
}
