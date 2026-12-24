using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::DmgManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::DmgManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct DmgMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x24)] public float Unk_24;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;
    [FieldOffset(0x60)] public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask_60;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public uint Unk_98;
    [FieldOffset(0xA8)] public byte Unk_A8;
    [FieldOffset(0xA9)] public byte Unk_A9;
    [FieldOffset(0xAA)] public byte Unk_AA;
    [FieldOffset(0xAB)] public byte Unk_AB;
    [FieldOffset(0xAC)] public byte Unk_AC;
    [FieldOffset(0xAF)] public byte Unk_AF;
}
