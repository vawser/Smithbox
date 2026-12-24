using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::DmgManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::DmgManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct DmgMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x10)] public DmgMan_10* Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x24)] public float Unk_24;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x58)] public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public uint Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public byte Unk_A0;
    [FieldOffset(0xA1)] public byte Unk_A1;
    [FieldOffset(0xA2)] public byte Unk_A2;
    [FieldOffset(0xA3)] public byte Unk_A3;
    [FieldOffset(0xA4)] public byte Unk_A4;
    [FieldOffset(0xA7)] public byte Unk_A7;
}
