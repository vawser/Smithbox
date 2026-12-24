using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::SpecialEffect. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::SpecialEffect", Vtable = 0x133F238)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SpecialEffect
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
