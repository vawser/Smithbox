using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>MenuHandle</summary>
[GameClass("MenuHandle", Vtable = 0x2971A00, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct MenuHandle
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
