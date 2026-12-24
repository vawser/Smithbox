using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct MapItemMan_30
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x2C)]
    public uint Unk_2C;
}
