using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FeMapPinViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::FeMapPinViewModel", Vtable = 0x2C47620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FeMapPinViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;
}
