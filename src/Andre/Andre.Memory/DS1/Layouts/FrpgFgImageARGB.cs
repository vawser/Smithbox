using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgFgImageARGB. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::FrpgFgImageARGB", Vtable = 0xDD66C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrpgFgImageARGB
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;
}
