using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hknpCharacterProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpCharacterProxyListener", Vtable = 0x2B96CE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hknpCharacterProxyListener
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
