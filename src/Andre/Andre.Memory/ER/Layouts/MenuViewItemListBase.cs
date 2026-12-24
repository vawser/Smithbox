using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuViewItemListBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuViewItemListBase", Vtable = 0x2AA3708)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x918)]
public unsafe struct MenuViewItemListBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x910)]
    public ulong Unk_910;
}
