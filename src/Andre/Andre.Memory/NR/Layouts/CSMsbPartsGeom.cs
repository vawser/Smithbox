using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMsbPartsGeom. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMsbPartsGeom", Vtable = 0x2CA81B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbPartsGeom
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;
}
