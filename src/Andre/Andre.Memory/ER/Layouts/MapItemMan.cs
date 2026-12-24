using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MapItemManImpl</summary>
[GameClass("CS::MapItemManImpl", Vtable = 0x2A5F490, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x14)] public uint Unk_14;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x20)] public MapItemMan_20* Unk_20;
    [FieldOffset(0x28)] public MapItemMan_20* Unk_28;
    [FieldOffset(0x30)] public MapItemMan_30* Unk_30;
    [FieldOffset(0x38)] public MapItemMan_30* Unk_38;
    [FieldOffset(0x40)] public MapItemMan_40* Unk_40;
    [FieldOffset(0x48)] public MapItemMan_40* Unk_48;
    [FieldOffset(0x50)] public MapItemMan_50* Unk_50;
    [FieldOffset(0x58)] public MapItemMan_50* Unk_58;
    [FieldOffset(0x60)] public MapItemMan_60* Unk_60;
    [FieldOffset(0x68)] public MapItemMan_60* Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x168)] public byte Unk_168;
    [FieldOffset(0x16C)] public uint Unk_16C;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x198)] public ulong Unk_198;
    [FieldOffset(0x1A0)] public ulong Unk_1A0;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
}
