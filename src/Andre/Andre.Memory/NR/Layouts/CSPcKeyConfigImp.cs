using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPcKeyConfigImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPcKeyConfigImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x69)]
public unsafe struct CSPcKeyConfigImp
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public byte Unk_4;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Mouse speed, 10 is normal.</summary>
    [FieldOffset(0x40)]
    [Source("F66C50 multiplies the mouse movement by it and 0.1")]
    public sbyte MouseSensitivity;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x43)]
    public sbyte Unk_43;

    [FieldOffset(0x44)]
    public sbyte Unk_44;

    [FieldOffset(0x45)]
    public sbyte Unk_45;

    /// <summary>Kind of keyboard, used to show the right key names.</summary>
    [FieldOffset(0x49)]
    [Source("79D100 and four more pick the key name table by it")]
    public byte KeyboardLayout;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public byte Unk_68;
}
