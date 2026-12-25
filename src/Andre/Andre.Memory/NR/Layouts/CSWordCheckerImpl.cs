using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWordCheckerImpl. Checks names and messages for blocked words</summary>
[GameClass("CS::CSWordCheckerImpl", Vtable = 0x2CA2A58, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWordCheckerImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Word filter built from the blocked word list</summary>
    [FieldOffset(0x8)]
    [Source("0xC8 byte object made in the constructor (E02D6D)")]
    public BlockedWordFilter* Filter;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
