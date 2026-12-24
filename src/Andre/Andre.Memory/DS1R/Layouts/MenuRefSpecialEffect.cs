using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::MenuRefSpecialEffect</summary>
[GameClass("NS_FRPG::MenuRefSpecialEffect", Vtable = 0x133EF98, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MenuRefSpecialEffect
{
    [FieldOffset(0x0)]
    public SpecialEffect Base;
}
