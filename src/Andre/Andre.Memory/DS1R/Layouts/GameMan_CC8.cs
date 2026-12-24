using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::GameMan points to at 0xCC8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::GameMan+CC8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GameMan_CC8
{
    [FieldOffset(0x0)] public ulong Unk_0;
}
