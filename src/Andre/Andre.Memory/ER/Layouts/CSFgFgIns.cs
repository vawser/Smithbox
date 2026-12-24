using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFgFgIns</summary>
[GameClass("CS::CSFgFgIns", Vtable = 0x29D33C0, Size = 0x3D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D8)]
public unsafe struct CSFgFgIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public nint Unk_18;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public float Unk_130;

    [FieldOffset(0x134)]
    public float Unk_134;

    [FieldOffset(0x138)]
    public float Unk_138;

    [FieldOffset(0x2C4)]
    public float Unk_2C4;

    [FieldOffset(0x330)]
    public uint Unk_330;

    [FieldOffset(0x338)]
    public ulong Unk_338;

    [FieldOffset(0x340)]
    public uint Unk_340;

    [FieldOffset(0x348)]
    public ulong Unk_348;

    [FieldOffset(0x3D4)]
    public byte Unk_3D4;
}
