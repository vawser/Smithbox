using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::HitInsBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::HitInsBase", Vtable = 0x38D2158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct HitInsBase
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;
}
