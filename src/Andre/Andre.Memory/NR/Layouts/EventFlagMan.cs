using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventFlagManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct EventFlagMan
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] [Source("event flag viewer trace: 7 digits of a flag ID say its block")] public int BlockDigits;
    [FieldOffset(0x14)] [Source("event flag viewer trace: 10 to the power of BlockDigits")] public int BlockModulo;
    [FieldOffset(0x18)] [Source("event flag viewer trace: the last 3 digits say the flag in the block")] public int FlagDigits;
    [FieldOffset(0x1C)] [Source("event flag viewer trace: 1000")] public int FlagsPerBlock;
    [FieldOffset(0x20)] [Source("event flag viewer trace: 125")] public int BytesPerBlock;
    [FieldOffset(0x24)] [Source("event flag viewer trace")] public int SlotCount;
    [FieldOffset(0x28)] [Source("event flag viewer trace: the flags, BytesPerBlock for each slot, fixed while the game runs")] public nint Buffer;
    [FieldOffset(0x38)] [Source("event flag viewer trace: head of the map from block to slot")] public nint BlockTreeHead;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x78)] public uint Unk_78;
    [FieldOffset(0x7C)] public byte Unk_7C;
    [FieldOffset(0x7D)] public byte Unk_7D;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public uint Unk_158;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public ulong Unk_188;
}
