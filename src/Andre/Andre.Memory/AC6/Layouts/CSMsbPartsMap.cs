using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMsbPartsMap</summary>
[GameClass("CS::CSMsbPartsMap", Vtable = 0x3AEA800, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbPartsMap
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;
}
