using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomManImp points to at 0x200. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomManImp+200")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSWorldGeomMan_200
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x1)] public byte Unk_1;
    [FieldOffset(0x2)] public byte Unk_2;
    [FieldOffset(0x4)] public uint Unk_4;
    [FieldOffset(0x8)] public float Unk_8;
    [FieldOffset(0xC)] public float Unk_C;
    [FieldOffset(0x10)] public float Unk_10;
    [FieldOffset(0x1C)] public float Unk_1C;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
}
