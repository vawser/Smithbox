using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNpcBotManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSNpcBotManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSNpcBotMan
{
    [FieldOffset(0x4)] public byte Unk_4;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public float Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
}
