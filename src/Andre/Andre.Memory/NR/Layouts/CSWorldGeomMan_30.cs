using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomManImp points to at 0x30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomManImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x63E)]
public unsafe struct CSWorldGeomMan_30
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x185)] public byte Unk_185;
    [FieldOffset(0x278)] public ulong Unk_278;
    [FieldOffset(0x280)] public ulong Unk_280;
    [FieldOffset(0x2B8)] public ulong Unk_2B8;
    [FieldOffset(0x2C0)] public ulong Unk_2C0;
    [FieldOffset(0x2F8)] public ulong Unk_2F8;
    [FieldOffset(0x308)] public uint Unk_308;
    [FieldOffset(0x30C)] public byte Unk_30C;
    [FieldOffset(0x4A0)] public ulong Unk_4A0;
    [FieldOffset(0x4A8)] public ulong Unk_4A8;
    [FieldOffset(0x4C0)] public ulong Unk_4C0;
    [FieldOffset(0x4C8)] public ulong Unk_4C8;
    [FieldOffset(0x5F0)] public ulong Unk_5F0;
    [FieldOffset(0x63D)] public byte Unk_63D;
}
