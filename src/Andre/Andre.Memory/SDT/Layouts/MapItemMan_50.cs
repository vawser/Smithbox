using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x50. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x101)]
public unsafe struct MapItemMan_50
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x100)]
    public byte Unk_100;
}
