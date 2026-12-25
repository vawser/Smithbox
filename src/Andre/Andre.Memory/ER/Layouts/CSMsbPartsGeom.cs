using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMsbPartsGeom</summary>
[GameClass("CS::CSMsbPartsGeom", Vtable = 0x2BABAD8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbPartsGeom
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;
}
