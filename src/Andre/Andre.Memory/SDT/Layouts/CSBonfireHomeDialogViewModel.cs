using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::CSBonfireHomeDialogViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AppMenu::CSBonfireHomeDialogViewModel", Vtable = 0x2B1F7A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSBonfireHomeDialogViewModel
{
    [FieldOffset(0x0)]
    public CSEventListDialogViewModel Base;
}
