using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FeMapPinViewModel</summary>
[GameClass("CS::FeMapPinViewModel", Vtable = 0x2C47620, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FeMapPinViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;
}
