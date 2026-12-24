using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldAiManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldAiManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C415)]
public unsafe struct CSWorldAiManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x3700)]
    public ulong Unk_3700;

    [FieldOffset(0x3850)]
    public int Unk_3850;

    [FieldOffset(0x3854)]
    public uint Unk_3854;

    [FieldOffset(0x3868)]
    public ulong Unk_3868;

    [FieldOffset(0x3870)]
    public ulong Unk_3870;

    [FieldOffset(0x3878)]
    public ulong Unk_3878;

    [FieldOffset(0x3880)]
    public ulong Unk_3880;

    [FieldOffset(0x38F0)]
    public ulong Unk_38F0;

    [FieldOffset(0x38F8)]
    public float Unk_38F8;

    [FieldOffset(0x3900)]
    public ulong Unk_3900;

    [FieldOffset(0x3918)]
    public ulong Unk_3918;

    [FieldOffset(0x3920)]
    public byte Unk_3920;

    [FieldOffset(0x3924)]
    public uint Unk_3924;

    [FieldOffset(0x3928)]
    public byte Unk_3928;

    [FieldOffset(0x3930)]
    public ulong Unk_3930;

    [FieldOffset(0x3948)]
    public ulong Unk_3948;

    [FieldOffset(0x3950)]
    public ulong Unk_3950;

    [FieldOffset(0x3960)]
    public ulong Unk_3960;

    [FieldOffset(0x3978)]
    public ulong Unk_3978;

    [FieldOffset(0x3980)]
    public ulong Unk_3980;

    [FieldOffset(0x3990)]
    public ulong Unk_3990;

    [FieldOffset(0x42208)]
    public uint Unk_42208;

    [FieldOffset(0x42C18)]
    public ulong Unk_42C18;

    [FieldOffset(0x42C28)]
    public ulong Unk_42C28;

    [FieldOffset(0x42C30)]
    public ulong Unk_42C30;

    [FieldOffset(0x42CA0)]
    public ulong Unk_42CA0;

    [FieldOffset(0x42CA8)]
    public sbyte Unk_42CA8;

    [FieldOffset(0x42CB8)]
    public sbyte Unk_42CB8;

    [FieldOffset(0x42CC0)]
    public uint Unk_42CC0;

    [FieldOffset(0x42CC8)]
    public sbyte Unk_42CC8;

    [FieldOffset(0x42D48)]
    public byte Unk_42D48;

    [FieldOffset(0x42D49)]
    public byte Unk_42D49;

    [FieldOffset(0x4B9F8)]
    public uint Unk_4B9F8;

    [FieldOffset(0x4C3C8)]
    public ulong Unk_4C3C8;

    [FieldOffset(0x4C3D0)]
    public ulong Unk_4C3D0;

    [FieldOffset(0x4C3E8)]
    public byte Unk_4C3E8;

    [FieldOffset(0x4C3EA)]
    public byte Unk_4C3EA;

    [FieldOffset(0x4C408)]
    public uint Unk_4C408;

    [FieldOffset(0x4C410)]
    public float Unk_4C410;

    [FieldOffset(0x4C414)]
    public byte Unk_4C414;
}
