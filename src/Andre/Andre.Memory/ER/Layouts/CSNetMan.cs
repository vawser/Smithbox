using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetManImp</summary>
[GameClass("CS::CSNetManImp", Vtable = 0x29CFEB8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSNetMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x11)] public byte Unk_11;
    [FieldOffset(0x12)] public byte Unk_12;
    [FieldOffset(0x13)] public byte Unk_13;
    [FieldOffset(0x14)] public byte Unk_14;
    [FieldOffset(0x16)] public byte Unk_16;
    [FieldOffset(0x17)] public byte Unk_17;
    [FieldOffset(0x18)] public byte Unk_18;
    [FieldOffset(0x19)] public ushort Unk_19;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x3C)] public uint Unk_3C;
    [FieldOffset(0x68)] public CSNetSosDb* NetSosDb;
    [FieldOffset(0x70)] public CSNetWanderingGhostDb* NetWanderingGhostDb;
    [FieldOffset(0x78)] public CSNetBloodMessageDb* NetBloodMessageDb;
    [FieldOffset(0x80)] public CSNetBloodStainDb* NetBloodStainDb;
    [FieldOffset(0x88)] public CSNetBonfireDb* NetBonfireDb;
    [FieldOffset(0x90)] public CSNetSpiritualStatueDb* NetSpiritualStatueDb;
    [FieldOffset(0xA8)] public CSNetMan_A8* Unk_A8;
    [FieldOffset(0xB0)] public CSNetMan_B0* Unk_B0;
    [FieldOffset(0xB8)] public CSNetMan_B8* Unk_B8;
    [FieldOffset(0xC0)] public nint Unk_C0;
    [FieldOffset(0xC8)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0xF3)] public byte Unk_F3;
    [FieldOffset(0xF8)] public nint Unk_F8;
}
