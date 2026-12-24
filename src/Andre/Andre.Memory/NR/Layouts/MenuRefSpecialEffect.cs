using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuRefSpecialEffect</summary>
[GameClass("CS::MenuRefSpecialEffect", Vtable = 0x2C237E0, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct MenuRefSpecialEffect
{
    [FieldOffset(0x0)]
    public SpecialEffect Base;
}
