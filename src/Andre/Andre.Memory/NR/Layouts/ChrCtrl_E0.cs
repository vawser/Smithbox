using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrCtrl points to at 0xE0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrCtrl+E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x61)]
public unsafe struct ChrCtrl_E0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public Vector4 Unk_20;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x40)] public float Unk_40;
    [FieldOffset(0x60)] public byte Unk_60;
}
