using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmkSystemImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEmkSystemImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x119)]
public unsafe struct CSEmkSystem
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public CSEmkEventIns* EmkEventIns;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x118)] public byte Unk_118;
}
