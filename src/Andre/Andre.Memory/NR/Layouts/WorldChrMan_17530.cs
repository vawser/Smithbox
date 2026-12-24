using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17530. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+17530")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF30)]
public unsafe struct WorldChrMan_17530
{
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x438)] public uint Unk_438;
    [FieldOffset(0x440)] public Vector4 Unk_440;
    [FieldOffset(0xC90)] public ulong Unk_C90;
    [FieldOffset(0xC98)] public uint Unk_C98;
    [FieldOffset(0xCA8)] public ulong Unk_CA8;
    [FieldOffset(0xCB8)] public ulong Unk_CB8;
    [FieldOffset(0xCC0)] public ulong Unk_CC0;
    [FieldOffset(0xCC8)] public ulong Unk_CC8;
    [FieldOffset(0xCE0)] public ulong Unk_CE0;
    [FieldOffset(0xCF0)] public ulong Unk_CF0;
    [FieldOffset(0xCF8)] public ulong Unk_CF8;
    [FieldOffset(0xD00)] public ulong Unk_D00;
    [FieldOffset(0xD10)] public ulong Unk_D10;
    [FieldOffset(0xD18)] public ulong Unk_D18;
    [FieldOffset(0xD38)] public ulong Unk_D38;
    [FieldOffset(0xD40)] public ulong Unk_D40;
    [FieldOffset(0xD50)] public ulong Unk_D50;
    [FieldOffset(0xD68)] public ulong Unk_D68;
    [FieldOffset(0xD70)] public ulong Unk_D70;
    [FieldOffset(0xD78)] public ulong Unk_D78;
    [FieldOffset(0xDF8)] public DLNonCopyable DLNonCopyable;
}
