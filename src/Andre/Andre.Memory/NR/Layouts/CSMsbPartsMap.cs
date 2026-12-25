using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMsbPartsMap</summary>
[GameClass("CS::CSMsbPartsMap", Vtable = 0x2CA8218, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSMsbPartsMap
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;
}
