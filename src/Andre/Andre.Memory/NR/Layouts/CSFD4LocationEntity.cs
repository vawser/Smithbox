using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationEntity. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4LocationEntity", Vtable = 0x2C8F900)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSFD4LocationEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationPose Base;
}
