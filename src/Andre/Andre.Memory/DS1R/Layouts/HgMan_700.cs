using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::HgManImp points to at 0x700. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::HgManImp+700")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct HgMan_700
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
