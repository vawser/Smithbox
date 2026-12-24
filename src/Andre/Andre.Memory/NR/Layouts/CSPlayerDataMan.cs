using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayerDataMan</summary>
[GameClass("CS::CSPlayerDataMan", Vtable = 0x2CA1298, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSPlayerDataMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
