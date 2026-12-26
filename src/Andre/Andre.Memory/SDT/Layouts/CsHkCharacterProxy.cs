using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsHkCharacterProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CsHkCharacterProxy", Vtable = 0x2B82FA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x155)]
public unsafe struct CsHkCharacterProxy
{
    [FieldOffset(0x0)]
    public hknpCharacterProxy Base;
}
