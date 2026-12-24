using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuViewModel", Vtable = 0x2C46BA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MenuViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
