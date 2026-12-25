using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Scaleform::RefCountImpl</summary>
[GameClass("Scaleform::RefCountImpl", Vtable = 0x2BA9F48, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct RefCountImpl
{
    [FieldOffset(0x0)]
    public RefCountImplCore Base;
}
