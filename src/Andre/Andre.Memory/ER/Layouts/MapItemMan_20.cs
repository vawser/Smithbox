using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MapItemManImpl points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MapItemManImpl+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x122)]
public unsafe struct MapItemMan_20
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x50)] public byte Unk_50;
    [FieldOffset(0x121)] public byte Unk_121;
}
