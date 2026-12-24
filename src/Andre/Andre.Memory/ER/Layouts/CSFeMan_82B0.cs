using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFeManImp points to at 0x82B0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFeManImp+82B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x69)]
public unsafe struct CSFeMan_82B0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x3C)] public float Unk_3C;
    [FieldOffset(0x4C)] public float Unk_4C;
    [FieldOffset(0x50)] public float Unk_50;
    [FieldOffset(0x54)] public float Unk_54;
    [FieldOffset(0x58)] public float Unk_58;
    [FieldOffset(0x60)] public float Unk_60;
    [FieldOffset(0x68)] public byte Unk_68;
}
