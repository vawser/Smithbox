using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>MenuHandle</summary>
[GameClass("MenuHandle", Vtable = 0x276C4B0, Size = 0x28)]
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
