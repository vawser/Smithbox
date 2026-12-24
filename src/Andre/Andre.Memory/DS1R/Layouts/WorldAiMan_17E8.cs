using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::WorldAiManImpl points to at 0x17E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::WorldAiManImpl+17E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct WorldAiMan_17E8
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
