using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::GameMan points to at 0xD50. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::GameMan+D50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GameMan_D50
{
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
