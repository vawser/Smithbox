using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::CSEventListDialogViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AppMenu::CSEventListDialogViewModel", Vtable = 0x2AF36A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSEventListDialogViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
