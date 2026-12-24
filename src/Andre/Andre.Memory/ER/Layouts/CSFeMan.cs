using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFeManImp</summary>
[GameClass("CS::CSFeManImp", Vtable = 0x2AA2AF8, Size = 0x8420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8420)]
public unsafe struct CSFeMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public byte Unk_78;
    [FieldOffset(0x1038)] public ulong Unk_1038;
    [FieldOffset(0x1280)] public ulong Unk_1280;
    [FieldOffset(0x12B8)] public ulong Unk_12B8;
    [FieldOffset(0x1BC0)] public ulong Unk_1BC0;
    [FieldOffset(0x1F38)] public ulong Unk_1F38;
    [FieldOffset(0x1F70)] public ulong Unk_1F70;
    [FieldOffset(0x3638)] public long Unk_3638;
    [FieldOffset(0x3728)] public ulong Unk_3728;
    [FieldOffset(0x3758)] public float Unk_3758;
    [FieldOffset(0x4338)] public byte Unk_4338;
    [FieldOffset(0x4D50)] public ulong Unk_4D50;
    [FieldOffset(0x4E68)] public byte Unk_4E68;
    [FieldOffset(0x4E69)] public byte Unk_4E69;
    [FieldOffset(0x4E6A)] public byte Unk_4E6A;
    [FieldOffset(0x4E6D)] public byte Unk_4E6D;

    /// <summary>vtable of an embedded CS::CSFeAutoHideCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x4E70)] public nint FeAutoHideCtrl;
    [FieldOffset(0x5978)] public MenuResistGauge MenuResistGauge;
    [FieldOffset(0x59A0)] public float Unk_59A0;
    [FieldOffset(0x59BC)] public int Unk_59BC;
    [FieldOffset(0x59C0)] public uint Unk_59C0;
    [FieldOffset(0x59D0)] public float Unk_59D0;
    [FieldOffset(0x59D4)] public float Unk_59D4;
    [FieldOffset(0x59E4)] public byte Unk_59E4;
    [FieldOffset(0x59E5)] public byte Unk_59E5;
    [FieldOffset(0x5BF0)] public uint Unk_5BF0;
    [FieldOffset(0x5BF8)] public ulong Unk_5BF8;
    [FieldOffset(0x5C00)] public uint Unk_5C00;
    [FieldOffset(0x5C04)] public uint Unk_5C04;
    [FieldOffset(0x5C60)] public float Unk_5C60;
    [FieldOffset(0x5C64)] public float Unk_5C64;
    [FieldOffset(0x5C70)] public byte Unk_5C70;
    [FieldOffset(0x5C72)] public byte Unk_5C72;
    [FieldOffset(0x5C73)] public byte Unk_5C73;
    [FieldOffset(0x5C80)] public ulong Unk_5C80;
    [FieldOffset(0x5C90)] public ulong Unk_5C90;
    [FieldOffset(0x5C98)] public ulong Unk_5C98;
    [FieldOffset(0x5CA0)] public byte Unk_5CA0;
    [FieldOffset(0x5CB0)] public ulong Unk_5CB0;
    [FieldOffset(0x5CC0)] public ulong Unk_5CC0;
    [FieldOffset(0x5CC8)] public ulong Unk_5CC8;
    [FieldOffset(0x5CD0)] public byte Unk_5CD0;
    [FieldOffset(0x5CD8)] public uint Unk_5CD8;
    [FieldOffset(0x5CDC)] public uint Unk_5CDC;
    [FieldOffset(0x5CE0)] public uint Unk_5CE0;
    [FieldOffset(0x5CE4)] public uint Unk_5CE4;
    [FieldOffset(0x5CE8)] public uint Unk_5CE8;
    [FieldOffset(0x5CEC)] public float Unk_5CEC;
    [FieldOffset(0x5CF0)] public uint Unk_5CF0;
    [FieldOffset(0x5CF8)] public ulong Unk_5CF8;
    [FieldOffset(0x5D03)] public byte Unk_5D03;
    [FieldOffset(0x5D04)] public byte Unk_5D04;
    [FieldOffset(0x5D05)] public byte Unk_5D05;
    [FieldOffset(0x6130)] public float Unk_6130;

    /// <summary>vtable of an embedded CS::FeMenuChrStateData, whose own fields aren't traced</summary>
    [FieldOffset(0x6148)] public nint FeMenuChrStateData;
    [FieldOffset(0x62A8)] public uint Unk_62A8;
    [FieldOffset(0x62B0)] public SummonMsgQueue SummonMsgQueue;
    [FieldOffset(0x6530)] public uint Unk_6530;
    [FieldOffset(0x6534)] public uint Unk_6534;
    [FieldOffset(0x6538)] public uint Unk_6538;
    [FieldOffset(0x653C)] public uint Unk_653C;
    [FieldOffset(0x6540)] public byte Unk_6540;
    [FieldOffset(0x6541)] public byte Unk_6541;
    [FieldOffset(0x6542)] public byte Unk_6542;
    [FieldOffset(0x6548)] public uint Unk_6548;
    [FieldOffset(0x654C)] public byte Unk_654C;
    [FieldOffset(0x6550)] public uint Unk_6550;
    [FieldOffset(0x6554)] public byte Unk_6554;
    [FieldOffset(0x6558)] public ulong Unk_6558;
    [FieldOffset(0x6560)] public GetItemLogViewModel GetItemLogViewModel;
    [FieldOffset(0x82A8)] public byte Unk_82A8;
    [FieldOffset(0x82B0)] public CSFeMan_82B0* Unk_82B0;
    [FieldOffset(0x82C0)] public byte Unk_82C0;
    [FieldOffset(0x82C1)] public byte Unk_82C1;
    [FieldOffset(0x82C8)] public byte Unk_82C8;
    [FieldOffset(0x841C)] public byte Unk_841C;
}
