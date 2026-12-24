using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetingSystemBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x2A20008)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCA)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public CSTargetSearchSys TargetSearchSys;
    [FieldOffset(0xB0)] public float Unk_B0;
    [FieldOffset(0xB8)] public byte Unk_B8;
    [FieldOffset(0xB9)] public byte Unk_B9;
    [FieldOffset(0xBA)] public byte Unk_BA;
    [FieldOffset(0xC4)] public uint Unk_C4;
    [FieldOffset(0xC8)] public ushort Unk_C8;
}
