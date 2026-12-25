using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationMtxEntity</summary>
[GameClass("CS::CSFD4LocationMtxEntity", Vtable = 0x2B70F88, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSFD4LocationMtxEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationEntity Base;
}
