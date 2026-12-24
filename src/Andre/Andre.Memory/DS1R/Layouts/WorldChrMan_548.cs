using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::WorldChrManImp points to at 0x548. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::WorldChrManImp+548")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct WorldChrMan_548
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
