using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetingSystemBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x2C04E58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x106)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public CSTargetSearchSys TargetSearchSys;
    [FieldOffset(0xD1)] public byte Unk_D1;
    [FieldOffset(0xD4)] public byte Unk_D4;
    [FieldOffset(0xDC)] public uint Unk_DC;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xF0)] public float Unk_F0;
    [FieldOffset(0xF4)] public float Unk_F4;
    [FieldOffset(0xF8)] public float Unk_F8;
    [FieldOffset(0xFC)] public float Unk_FC;
    [FieldOffset(0x104)] public ushort Unk_104;
}
