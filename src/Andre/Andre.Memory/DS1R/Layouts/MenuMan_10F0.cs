using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::MenuMan points to at 0x10F0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::MenuMan+10F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x39)]
public unsafe struct MenuMan_10F0
{
    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x38)]
    public byte Unk_38;
}
