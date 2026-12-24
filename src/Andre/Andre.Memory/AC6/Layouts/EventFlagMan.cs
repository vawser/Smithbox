using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEventFlagMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEventFlagMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFC)]
public unsafe struct EventFlagMan
{
    [FieldOffset(0x10)] [Source("event flag viewer trace: 7 digits of a flag ID say its block")] public int BlockDigits;
    [FieldOffset(0x14)] [Source("event flag viewer trace: 10 to the power of BlockDigits")] public int BlockModulo;
    [FieldOffset(0x18)] [Source("event flag viewer trace: the last 3 digits say the flag in the block")] public int FlagDigits;
    [FieldOffset(0x1C)] [Source("event flag viewer trace: 1000")] public int FlagsPerBlock;
    [FieldOffset(0x20)] [Source("event flag viewer trace: 125")] public int BytesPerBlock;
    [FieldOffset(0x24)] [Source("event flag viewer trace")] public int SlotCount;
    [FieldOffset(0x28)] [Source("event flag viewer trace: the flags, BytesPerBlock for each slot, fixed while the game runs")] public nint Buffer;
    [FieldOffset(0x38)] [Source("event flag viewer trace: head of the map from block to slot")] public nint BlockTreeHead;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x74)] public byte Unk_74;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xF8)] public uint Unk_F8;
}
