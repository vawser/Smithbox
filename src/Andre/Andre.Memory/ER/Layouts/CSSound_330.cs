using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSoundImp points to at 0x330. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSoundImp+330")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct CSSound_330
{
    [FieldOffset(0x0)] public ushort Unk_0;
    [FieldOffset(0x2)] public byte Unk_2;
    [FieldOffset(0x4)] public uint Unk_4;
    [FieldOffset(0x8)] public float Unk_8;
    [FieldOffset(0xC)] public float Unk_C;
    [FieldOffset(0x10)] public float Unk_10;
    [FieldOffset(0x14)] public float Unk_14;
    [FieldOffset(0x18)] public float Unk_18;
    [FieldOffset(0x1C)] public float Unk_1C;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x24)] public float Unk_24;
    [FieldOffset(0x28)] public float Unk_28;
    [FieldOffset(0x2C)] public uint Unk_2C;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x4C)] public byte Unk_4C;
    [FieldOffset(0x4D)] public byte Unk_4D;
    [FieldOffset(0x4E)] public byte Unk_4E;
    [FieldOffset(0x4F)] public byte Unk_4F;
    [FieldOffset(0x50)] public uint Unk_50;
}
