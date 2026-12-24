using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4HkEzDraw</summary>
[GameClass("FD4::FD4HkEzDraw", Vtable = 0x2C96FA8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4HkEzDraw
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public int Unk_20;
}
