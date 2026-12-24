using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgFgImageARGB. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::FrpgFgImageARGB", Vtable = 0x13E0968)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FrpgFgImageARGB
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
