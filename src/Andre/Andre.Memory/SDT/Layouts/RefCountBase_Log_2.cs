using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>Scaleform::RefCountBase&lt;Scaleform::Log,2&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("Scaleform::RefCountBase<Scaleform::Log,2>", Vtable = 0x2B9FC28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct RefCountBase_Log_2
{
    [FieldOffset(0x0)]
    public RefCountBaseStatImpl_RefCountImpl_2 Base;
}
