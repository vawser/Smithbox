using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldNvvManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldNvvManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8280)]
public unsafe struct CSWorldNvvManager
{
    [FieldOffset(0x80B8)]
    public uint Unk_80B8;

    [FieldOffset(0x80C0)]
    public ulong Unk_80C0;

    [FieldOffset(0x8200)]
    public ulong Unk_8200;

    [FieldOffset(0x8208)]
    public ulong Unk_8208;

    [FieldOffset(0x8210)]
    public ulong Unk_8210;

    [FieldOffset(0x8218)]
    public uint Unk_8218;

    [FieldOffset(0x8220)]
    public ulong Unk_8220;

    [FieldOffset(0x8238)]
    public ulong Unk_8238;

    [FieldOffset(0x8250)]
    public float Unk_8250;

    [FieldOffset(0x8254)]
    public float Unk_8254;

    [FieldOffset(0x8258)]
    public float Unk_8258;

    [FieldOffset(0x825C)]
    public float Unk_825C;

    [FieldOffset(0x8260)]
    public float Unk_8260;

    [FieldOffset(0x8264)]
    public float Unk_8264;

    [FieldOffset(0x8268)]
    public float Unk_8268;

    [FieldOffset(0x826C)]
    public float Unk_826C;

    [FieldOffset(0x8270)]
    public float Unk_8270;

    [FieldOffset(0x8274)]
    public float Unk_8274;

    [FieldOffset(0x8278)]
    public float Unk_8278;

    [FieldOffset(0x827C)]
    public float Unk_827C;
}
