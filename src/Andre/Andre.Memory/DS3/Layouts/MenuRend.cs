using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::MenuRend</summary>
[GameClass("NS_SPRJ::MenuRend", Vtable = 0x2743058, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct MenuRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a NS_SPRJ::FrpgMenuDc</summary>
    [FieldOffset(0x8)]
    public nint MenuDc;

    [FieldOffset(0x10)]
    public byte Unk_10;
}
