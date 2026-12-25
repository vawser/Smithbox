using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::HitInsBase</summary>
[GameClass("CS::HitInsBase", Vtable = 0x2C35FE8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct HitInsBase
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;
}
