using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetManImp</summary>
[GameClass("CS::CSNetManImp", Vtable = 0x2BDA5D8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSNetMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x9)] public byte Unk_9;
    [FieldOffset(0xA)] public byte Unk_A;
    [FieldOffset(0xB)] public byte Unk_B;
    [FieldOffset(0xC)] public byte Unk_C;
    [FieldOffset(0xD)] public byte Unk_D;
    [FieldOffset(0xE)] public byte Unk_E;
    [FieldOffset(0xF)] public byte Unk_F;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x11)] public byte Unk_11;
    [FieldOffset(0x12)] public byte Unk_12;
    [FieldOffset(0x13)] public byte Unk_13;
    [FieldOffset(0x14)] public byte Unk_14;
    [FieldOffset(0x15)] public byte Unk_15;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x38)] public CSNetWanderingGhostDb* NetWanderingGhostDb;
    [FieldOffset(0x40)] public CSNetBonfireDb* NetBonfireDb;
    [FieldOffset(0x48)] public CSNetMan_48* Unk_48;
    [FieldOffset(0x50)] public CSNetMan_50* Unk_50;
    [FieldOffset(0x58)] public CSNetMan_58* Unk_58;
    [FieldOffset(0x60)] public CSNetMan_60* Unk_60;
    [FieldOffset(0x68)] public CSNetMan_68* Unk_68;

    /// <summary>Points to a CS::CSNetPenaltyManager</summary>
    [FieldOffset(0x70)] public nint NetPenaltyManager;
    [FieldOffset(0x78)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0xA3)] public byte Unk_A3;
}
