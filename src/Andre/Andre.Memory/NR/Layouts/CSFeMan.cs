using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFeManImp</summary>
[GameClass("CS::CSFeManImp", Vtable = 0x2C3B3C0, Size = 0x10070)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10070)]
public unsafe struct CSFeMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public byte Unk_78;
    [FieldOffset(0x11BC)] public float Unk_11BC;
    [FieldOffset(0x1258)] public ulong Unk_1258;
    [FieldOffset(0x1260)] public ulong Unk_1260;
    [FieldOffset(0x1268)] public ulong Unk_1268;
    [FieldOffset(0x1278)] public ulong Unk_1278;
    [FieldOffset(0x1280)] public ulong Unk_1280;
    [FieldOffset(0x1298)] public ulong Unk_1298;
    [FieldOffset(0x12A0)] public ulong Unk_12A0;
    [FieldOffset(0x1340)] public byte Unk_1340;
    [FieldOffset(0x43A0)] public ulong Unk_43A0;
    [FieldOffset(0xC988)] public MenuResistGauge MenuResistGauge;
    [FieldOffset(0xC9E8)] public ulong Unk_C9E8;
    [FieldOffset(0xC9F0)] public ulong Unk_C9F0;
    [FieldOffset(0xC9F8)] public ulong Unk_C9F8;
    [FieldOffset(0xCA40)] public byte Unk_CA40;
    [FieldOffset(0xCA48)] public ulong Unk_CA48;
    [FieldOffset(0xCA50)] public ulong Unk_CA50;
    [FieldOffset(0xCDE0)] public uint Unk_CDE0;
    [FieldOffset(0xCDE4)] public uint Unk_CDE4;
    [FieldOffset(0xCDF0)] public ulong Unk_CDF0;
    [FieldOffset(0xCDF8)] public ulong Unk_CDF8;
    [FieldOffset(0xCE28)] public ulong Unk_CE28;
    [FieldOffset(0xCE30)] public ulong Unk_CE30;
    [FieldOffset(0xD5F0)] public uint Unk_D5F0;
    [FieldOffset(0xD8B4)] public uint Unk_D8B4;
    [FieldOffset(0xD908)] public TextLogViewModel TextLogViewModel;
    [FieldOffset(0xEBD0)] public TextEffectViewModel TextEffectViewModel;
    [FieldOffset(0xEDA8)] public ItemSummaryViewModel ItemSummaryViewModel;
    [FieldOffset(0xEF38)] public ulong Unk_EF38;
    [FieldOffset(0xFE50)] public ulong Unk_FE50;

    /// <summary>vtable of an embedded CS::FeMapPinViewModel, whose own fields aren't traced</summary>
    [FieldOffset(0xFE58)] public nint FeMapPinViewModel;
    [FieldOffset(0xFE80)] public ClockViewModel* ClockViewModel;

    /// <summary>vtable of an embedded CS::OperationGuideViewModel, whose own fields aren't traced</summary>
    [FieldOffset(0xFE90)] public nint OperationGuideViewModel;
    [FieldOffset(0xFEB1)] public byte Unk_FEB1;
    [FieldOffset(0xFEC8)] public float Unk_FEC8;
    [FieldOffset(0xFED8)] public ulong Unk_FED8;
    [FieldOffset(0xFEE0)] public uint Unk_FEE0;
    [FieldOffset(0xFEE8)] public uint Unk_FEE8;
    [FieldOffset(0xFEF0)] public ulong Unk_FEF0;
    [FieldOffset(0xFF40)] public ulong Unk_FF40;
    [FieldOffset(0xFF49)] public byte Unk_FF49;
    [FieldOffset(0x10004)] public uint Unk_10004;
}
