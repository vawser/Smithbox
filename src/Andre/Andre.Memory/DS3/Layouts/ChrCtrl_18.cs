using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::ChrCtrl points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrCtrl+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1340)]
public unsafe struct ChrCtrl_18
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x28)]
    public float Unk_28;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public byte Unk_A0;

    [FieldOffset(0x1308)]
    public ulong Unk_1308;

    [FieldOffset(0x1310)]
    public ulong Unk_1310;

    [FieldOffset(0x1318)]
    public uint Unk_1318;

    [FieldOffset(0x1328)]
    public uint Unk_1328;

    [FieldOffset(0x132C)]
    public uint Unk_132C;

    [FieldOffset(0x1330)]
    public uint Unk_1330;

    [FieldOffset(0x1334)]
    public byte Unk_1334;

    [FieldOffset(0x1335)]
    public byte Unk_1335;

    [FieldOffset(0x1338)]
    public ulong Unk_1338;
}
