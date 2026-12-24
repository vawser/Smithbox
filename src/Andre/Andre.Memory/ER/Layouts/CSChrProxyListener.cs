using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrProxyListener", Vtable = 0x2B96D40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6B)]
public unsafe struct CSChrProxyListener
{
    [FieldOffset(0x0)]
    public hknpCharacterProxyListener Base;
}
