using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuRefSpecialEffect</summary>
[GameClass("CS::MenuRefSpecialEffect", Vtable = 0x2A5F738, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct MenuRefSpecialEffect
{
    [FieldOffset(0x0)]
    public SpecialEffect Base;
}
