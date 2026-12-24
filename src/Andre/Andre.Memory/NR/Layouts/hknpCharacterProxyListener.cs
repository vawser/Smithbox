using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hknpCharacterProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpCharacterProxyListener", Vtable = 0x2C9E708)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct hknpCharacterProxyListener
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
