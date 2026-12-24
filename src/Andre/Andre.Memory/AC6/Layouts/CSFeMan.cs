using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSFeMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSFeMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x543C)]
public unsafe struct CSFeMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0x6A0)]
    public uint Unk_6A0;

    [FieldOffset(0x6A4)]
    public uint Unk_6A4;

    [FieldOffset(0x6B8)]
    public ulong Unk_6B8;

    [FieldOffset(0x1060)]
    public byte Unk_1060;

    [FieldOffset(0x1070)]
    public ulong Unk_1070;

    [FieldOffset(0x1078)]
    public ulong Unk_1078;

    [FieldOffset(0x1150)]
    public ulong Unk_1150;

    [FieldOffset(0x1190)]
    public ulong Unk_1190;

    [FieldOffset(0x2118)]
    public long Unk_2118;

    [FieldOffset(0x22F5)]
    public byte Unk_22F5;

    [FieldOffset(0x2310)]
    public ulong Unk_2310;

    [FieldOffset(0x2CD8)]
    public float Unk_2CD8;

    [FieldOffset(0x2E21)]
    public byte Unk_2E21;

    [FieldOffset(0x35F0)]
    public Vector4 Unk_35F0;

    [FieldOffset(0x3608)]
    public ulong Unk_3608;

    [FieldOffset(0x3620)]
    public ulong Unk_3620;

    [FieldOffset(0x36E0)]
    public ulong Unk_36E0;

    [FieldOffset(0x3718)]
    public int Unk_3718;

    [FieldOffset(0x3720)]
    public uint Unk_3720;

    [FieldOffset(0x3728)]
    public uint Unk_3728;

    [FieldOffset(0x3734)]
    public float Unk_3734;

    [FieldOffset(0x3740)]
    public Vector4 Unk_3740;

    [FieldOffset(0x3754)]
    public byte Unk_3754;

    [FieldOffset(0x3757)]
    public byte Unk_3757;

    [FieldOffset(0x3A30)]
    public uint Unk_3A30;

    [FieldOffset(0x3A38)]
    public ulong Unk_3A38;

    [FieldOffset(0x3A90)]
    public float Unk_3A90;

    [FieldOffset(0x3A94)]
    public float Unk_3A94;

    [FieldOffset(0x3AA0)]
    public byte Unk_3AA0;

    [FieldOffset(0x3AA2)]
    public byte Unk_3AA2;

    [FieldOffset(0x3AA3)]
    public byte Unk_3AA3;

    [FieldOffset(0x3AA8)]
    public ulong Unk_3AA8;

    [FieldOffset(0x3AB0)]
    public ulong Unk_3AB0;

    [FieldOffset(0x3AD8)]
    public byte Unk_3AD8;

    [FieldOffset(0x3AE0)]
    public ulong Unk_3AE0;

    [FieldOffset(0x3AE8)]
    public ulong Unk_3AE8;

    [FieldOffset(0x3AF0)]
    public ulong Unk_3AF0;

    [FieldOffset(0x3B18)]
    public byte Unk_3B18;

    [FieldOffset(0x3B20)]
    public ulong Unk_3B20;

    [FieldOffset(0x3B28)]
    public uint Unk_3B28;

    [FieldOffset(0x3B2C)]
    public uint Unk_3B2C;

    [FieldOffset(0x3B30)]
    public uint Unk_3B30;

    [FieldOffset(0x3B34)]
    public float Unk_3B34;

    [FieldOffset(0x3B38)]
    public uint Unk_3B38;

    [FieldOffset(0x3B40)]
    public ulong Unk_3B40;

    [FieldOffset(0x3B60)]
    public byte Unk_3B60;

    [FieldOffset(0x40B0)]
    public float Unk_40B0;

    [FieldOffset(0x40B4)]
    public uint Unk_40B4;

    [FieldOffset(0x53B0)]
    public byte Unk_53B0;

    [FieldOffset(0x53B1)]
    public byte Unk_53B1;

    [FieldOffset(0x53BC)]
    public float Unk_53BC;

    [FieldOffset(0x53C0)]
    public float Unk_53C0;

    [FieldOffset(0x53D8)]
    public ulong Unk_53D8;

    [FieldOffset(0x53E0)]
    public byte Unk_53E0;

    [FieldOffset(0x53E4)]
    public uint Unk_53E4;

    [FieldOffset(0x53F1)]
    public byte Unk_53F1;

    [FieldOffset(0x53F4)]
    public uint Unk_53F4;

    [FieldOffset(0x53F8)]
    public uint Unk_53F8;

    [FieldOffset(0x5400)]
    public ulong Unk_5400;

    [FieldOffset(0x5408)]
    public ulong Unk_5408;

    [FieldOffset(0x5438)]
    public uint Unk_5438;
}
