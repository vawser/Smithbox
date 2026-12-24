using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>EzMenu::detail::MenuShapeHost. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EzMenu::detail::MenuShapeHost", Vtable = 0x14F1C68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MenuShapeHost
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
