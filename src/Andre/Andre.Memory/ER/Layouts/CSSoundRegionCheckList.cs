using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSoundRegionCheckList. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSSoundRegionCheckList", Vtable = 0x2B5D460)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSSoundRegionCheckList
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public float Unk_48;
    [FieldOffset(0x4C)] public float Unk_4C;
    [FieldOffset(0x50)] public float Unk_50;
    [FieldOffset(0x5C)] public byte Unk_5C;
    [FieldOffset(0x5D)] public byte Unk_5D;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
}
