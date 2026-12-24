using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationMtxEntity. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4LocationMtxEntity", Vtable = 0x2B70F88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSFD4LocationMtxEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationEntity Base;
}
