using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::GameMan points to at 0xC10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::GameMan+C10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct GameMan_C10
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x4)] public uint Unk_4;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x14)] public uint Unk_14;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x2A)] public byte Unk_2A;
    [FieldOffset(0x2B)] public byte Unk_2B;
}
