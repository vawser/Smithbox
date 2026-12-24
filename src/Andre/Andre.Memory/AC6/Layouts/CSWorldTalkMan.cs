using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldTalkMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldTalkMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5360)]
public unsafe struct CSWorldTalkMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x5050)]
    public ulong Unk_5050;

    [FieldOffset(0x51A8)]
    public int Unk_51A8;

    [FieldOffset(0x51B0)]
    public ulong Unk_51B0;

    [FieldOffset(0x51B8)]
    public ulong Unk_51B8;

    [FieldOffset(0x51C0)]
    public ulong Unk_51C0;

    [FieldOffset(0x51C8)]
    public ulong Unk_51C8;

    [FieldOffset(0x51D0)]
    public byte Unk_51D0;

    [FieldOffset(0x51D4)]
    public uint Unk_51D4;

    [FieldOffset(0x51D8)]
    public byte Unk_51D8;

    [FieldOffset(0x51D9)]
    public byte Unk_51D9;

    [FieldOffset(0x51DB)]
    public byte Unk_51DB;

    [FieldOffset(0x51E8)]
    public ulong Unk_51E8;

    [FieldOffset(0x51F0)]
    public uint Unk_51F0;

    [FieldOffset(0x5200)]
    public ulong Unk_5200;

    [FieldOffset(0x5208)]
    public uint Unk_5208;

    [FieldOffset(0x5210)]
    public float Unk_5210;

    [FieldOffset(0x5218)]
    public float Unk_5218;

    [FieldOffset(0x521C)]
    public float Unk_521C;

    [FieldOffset(0x5220)]
    public float Unk_5220;

    [FieldOffset(0x5224)]
    public float Unk_5224;

    [FieldOffset(0x5228)]
    public float Unk_5228;

    [FieldOffset(0x522C)]
    public byte Unk_522C;

    [FieldOffset(0x5230)]
    public float Unk_5230;

    [FieldOffset(0x5234)]
    public float Unk_5234;

    [FieldOffset(0x5238)]
    public float Unk_5238;

    [FieldOffset(0x5250)]
    public ulong Unk_5250;

    [FieldOffset(0x525D)]
    public byte Unk_525D;

    [FieldOffset(0x525E)]
    public byte Unk_525E;

    [FieldOffset(0x5268)]
    public ulong Unk_5268;

    [FieldOffset(0x5270)]
    public ulong Unk_5270;

    [FieldOffset(0x5342)]
    public byte Unk_5342;

    [FieldOffset(0x534C)]
    public uint Unk_534C;

    [FieldOffset(0x5350)]
    public ulong Unk_5350;

    [FieldOffset(0x5358)]
    public ulong Unk_5358;
}
