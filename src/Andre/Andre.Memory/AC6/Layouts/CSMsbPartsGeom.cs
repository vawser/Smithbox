using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMsbPartsGeom</summary>
[GameClass("CS::CSMsbPartsGeom", Vtable = 0x3AEA590, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbPartsGeom
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;
}
