using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CsHkCharacterProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CsHkCharacterProxy", Vtable = 0x2B97350)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x155)]
public unsafe struct CsHkCharacterProxy
{
    [FieldOffset(0x0)]
    public hknpCharacterProxy Base;
}
