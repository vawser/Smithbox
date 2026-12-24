using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmkEventIns</summary>
[GameClass("CS::CSEmkEventIns", Vtable = 0x2C24DF8, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSEmkEventIns
{
    [FieldOffset(0x0)] public CSEventIns Base;
    [FieldOffset(0x7C)] public uint Unk_7C;
    [FieldOffset(0x80)] public uint Unk_80;
    [FieldOffset(0x8C)] public byte Unk_8C;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xB0)] public uint Unk_B0;
    [FieldOffset(0xD9)] public byte Unk_D9;
    [FieldOffset(0xDA)] public byte Unk_DA;
    [FieldOffset(0xDB)] public byte Unk_DB;
    [FieldOffset(0x168)] public ulong Unk_168;
}
