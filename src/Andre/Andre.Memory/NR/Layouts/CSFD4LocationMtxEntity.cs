using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationMtxEntity. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4LocationMtxEntity", Vtable = 0x2C8FB00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSFD4LocationMtxEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationEntity Base;
}
