using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::LockTgtManImp points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::LockTgtManImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x99)]
public unsafe struct LockTgtMan_10
{
    [FieldOffset(0x0)] public Vector4 Unk_0;
    [FieldOffset(0x60)] public float Unk_60;
    [FieldOffset(0x64)] public float Unk_64;
    [FieldOffset(0x70)] public float Unk_70;
    [FieldOffset(0x74)] public float Unk_74;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public LockTgtMan_10* Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public byte Unk_98;
}
