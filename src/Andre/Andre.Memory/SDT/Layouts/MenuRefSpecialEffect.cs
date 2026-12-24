using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MenuRefSpecialEffect</summary>
[GameClass("NS_SPRJ::MenuRefSpecialEffect", Vtable = 0x2A01030, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct MenuRefSpecialEffect
{
    [FieldOffset(0x0)]
    public SpecialEffect Base;
}
