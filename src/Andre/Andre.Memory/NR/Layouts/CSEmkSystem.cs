using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmkSystemImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEmkSystemImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB08)]
public unsafe struct CSEmkSystem
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public CSEmkEventIns* EmkEventIns;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;
    [FieldOffset(0x80)] public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask_80;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0xAA8)] public ulong Unk_AA8;
    [FieldOffset(0xAB0)] public byte Unk_AB0;
    [FieldOffset(0xAD8)] public ulong Unk_AD8;
    [FieldOffset(0xAE0)] public ulong Unk_AE0;
    [FieldOffset(0xAF0)] public ulong Unk_AF0;
    [FieldOffset(0xAF8)] public ulong Unk_AF8;
    [FieldOffset(0xB00)] public ulong Unk_B00;
}
