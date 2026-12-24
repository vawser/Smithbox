using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>EzMenu::detail::MenuShapeHost. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EzMenu::detail::MenuShapeHost", Vtable = 0xD0631C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct MenuShapeHost
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;
}
