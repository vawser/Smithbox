using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GameDataMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::GameDataMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x931)]
public unsafe struct GameDataMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] [Source("every read of the player's own data goes through it")] public PlayerGameData* PlayerGameData;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public byte Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public uint Unk_88;
    [FieldOffset(0x8C)] public byte Unk_8C;
    [FieldOffset(0x8D)] public byte Unk_8D;
    [FieldOffset(0x8E)] public byte Unk_8E;
    [FieldOffset(0x8F)] public byte Unk_8F;
    [FieldOffset(0x90)] public byte Unk_90;
    [FieldOffset(0x94)] public uint Unk_94;
    [FieldOffset(0x98)] public uint Unk_98;
    [FieldOffset(0xA0)] public uint Unk_A0;
    [FieldOffset(0xA4)] public uint Unk_A4;
    [FieldOffset(0xA8)] public float Unk_A8;
    [FieldOffset(0xB8)] public float Unk_B8;
    [FieldOffset(0xBF)] public byte Unk_BF;
    [FieldOffset(0xC0)] public byte Unk_C0;
    [FieldOffset(0xC1)] public byte Unk_C1;
    [FieldOffset(0xC2)] public byte Unk_C2;
    [FieldOffset(0xC3)] public byte Unk_C3;
    [FieldOffset(0xC4)] public uint Unk_C4;
    [FieldOffset(0xC8)] public uint Unk_C8;
    [FieldOffset(0xCC)] public uint Unk_CC;
    [FieldOffset(0xD4)] public uint Unk_D4;
    [FieldOffset(0xD8)] public byte Unk_D8;
    [FieldOffset(0xD9)] public byte Unk_D9;
    [FieldOffset(0xE0)] public Vector4 Unk_E0;
    [FieldOffset(0xF0)] public byte Unk_F0;
    [FieldOffset(0xF1)] public byte Unk_F1;
    [FieldOffset(0xFF)] public byte Unk_FF;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public uint Unk_120;
    [FieldOffset(0x128)] public uint Unk_128;
    [FieldOffset(0x130)] public uint Unk_130;
    [FieldOffset(0x138)] public byte Unk_138;
    [FieldOffset(0x139)] public byte Unk_139;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x150)] public uint Unk_150;
    [FieldOffset(0x8D0)] public ulong Unk_8D0;
    [FieldOffset(0x924)] public float Unk_924;
    [FieldOffset(0x928)] public byte Unk_928;
    [FieldOffset(0x92C)] public float Unk_92C;
    [FieldOffset(0x930)] public byte Unk_930;
}
