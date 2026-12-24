using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MapItemManImpl points to at 0x38. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MapItemManImpl+38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD4)]
public unsafe struct MapItemMan_38
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x78)] public uint Unk_78;
    [FieldOffset(0xCA)] public ushort Unk_CA;
    [FieldOffset(0xD0)] public uint Unk_D0;
}
