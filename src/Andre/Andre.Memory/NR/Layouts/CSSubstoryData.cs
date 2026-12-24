using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSubstoryData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSSubstoryData", Vtable = 0x2BE48A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSSubstoryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
