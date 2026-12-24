using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What MapItemMan points to at 0x30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("MapItemMan+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C)]
public unsafe struct MapItemMan_30
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x38)]
    public uint Unk_38;
}
