using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSoundImp points to at 0x250. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSoundImp+250")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7124)]
public unsafe struct CSSound_250
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x1)] public byte Unk_1;
    [FieldOffset(0x2)] public byte Unk_2;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0x7120)] public uint Unk_7120;
}
