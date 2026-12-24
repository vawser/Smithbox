using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuData</summary>
[GameClass("CS::CSMenuData", Vtable = 0x2AA15F8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSMenuData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x50)] public byte Unk_50;
    [FieldOffset(0x52)] public byte Unk_52;
    [FieldOffset(0x53)] public byte Unk_53;
    [FieldOffset(0x54)] public byte Unk_54;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x5C)] public byte Unk_5C;
    [FieldOffset(0x5D)] public byte Unk_5D;
    [FieldOffset(0x5E)] public byte Unk_5E;
    [FieldOffset(0x60)] public ushort Unk_60;
    [FieldOffset(0x68)] public uint Unk_68;

    /// <summary>vtable of an embedded CS::CSMenuGaitemUseState, whose own fields aren't traced</summary>
    [FieldOffset(0x70)] public nint MenuGaitemUseState;
    [FieldOffset(0x78)] public byte Unk_78;
    [FieldOffset(0x84)] public uint Unk_84;
    [FieldOffset(0x88)] public byte Unk_88;
    [FieldOffset(0x90)] public byte Unk_90;
    [FieldOffset(0x91)] public byte Unk_91;
    [FieldOffset(0x92)] public byte Unk_92;
    [FieldOffset(0x93)] public byte Unk_93;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
}
