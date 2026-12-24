using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FgFlverModel</summary>
[GameClass("NS_FRPG::FgFlverModel", Vtable = 0xD714F4, Size = 0xCC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCC)]
public unsafe struct FgFlverModel
{
    [FieldOffset(0x0)]
    public FlverModel Base;
}
