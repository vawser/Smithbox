using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMsbPartsEne</summary>
[GameClass("CS::CSMsbPartsEne", Vtable = 0x2C15DE8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbPartsEne
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;
}
