using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MenuRefSpecialEffect</summary>
[GameClass("CS::MenuRefSpecialEffect", Vtable = 0x386D608, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct MenuRefSpecialEffect
{
    [FieldOffset(0x0)]
    public SpecialEffect Base;
}
