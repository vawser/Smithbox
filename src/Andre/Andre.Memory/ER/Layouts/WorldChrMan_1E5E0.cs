using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E5E0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+1E5E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1570)]
public unsafe struct WorldChrMan_1E5E0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x638)] public uint Unk_638;
    [FieldOffset(0x640)] public Vector4 Unk_640;
    [FieldOffset(0x1290)] public ulong Unk_1290;
    [FieldOffset(0x1298)] public uint Unk_1298;
    [FieldOffset(0x12A0)] public ulong Unk_12A0;
    [FieldOffset(0x12A8)] public ulong Unk_12A8;
    [FieldOffset(0x12B8)] public ulong Unk_12B8;
    [FieldOffset(0x12C0)] public ulong Unk_12C0;
    [FieldOffset(0x12C8)] public ulong Unk_12C8;
    [FieldOffset(0x12D8)] public ulong Unk_12D8;
    [FieldOffset(0x12E0)] public ulong Unk_12E0;
    [FieldOffset(0x12F0)] public ulong Unk_12F0;
    [FieldOffset(0x12F8)] public ulong Unk_12F8;
    [FieldOffset(0x1300)] public ulong Unk_1300;
    [FieldOffset(0x1310)] public ulong Unk_1310;
    [FieldOffset(0x1318)] public ulong Unk_1318;
    [FieldOffset(0x1328)] public ulong Unk_1328;
    [FieldOffset(0x1330)] public ulong Unk_1330;
    [FieldOffset(0x1338)] public ulong Unk_1338;
    [FieldOffset(0x1340)] public ulong Unk_1340;
    [FieldOffset(0x1348)] public ulong Unk_1348;
    [FieldOffset(0x1350)] public ulong Unk_1350;
    [FieldOffset(0x1368)] public ulong Unk_1368;
    [FieldOffset(0x1370)] public ulong Unk_1370;
    [FieldOffset(0x1390)] public ulong Unk_1390;
    [FieldOffset(0x1398)] public ulong Unk_1398;
    [FieldOffset(0x13A0)] public ulong Unk_13A0;
    [FieldOffset(0x13B8)] public ulong Unk_13B8;
    [FieldOffset(0x13C0)] public ulong Unk_13C0;
    [FieldOffset(0x13E8)] public ulong Unk_13E8;
    [FieldOffset(0x13F0)] public ulong Unk_13F0;
    [FieldOffset(0x1400)] public ulong Unk_1400;
    [FieldOffset(0x1408)] public ulong Unk_1408;
    [FieldOffset(0x1418)] public uint Unk_1418;
    [FieldOffset(0x141C)] public uint Unk_141C;
    [FieldOffset(0x1420)] public byte Unk_1420;
    [FieldOffset(0x1430)] public uint Unk_1430;
    [FieldOffset(0x1438)] public DLNonCopyable DLNonCopyable;
}
