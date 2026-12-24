using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXCloudShadow</summary>
[GameClass("GXSR::GXCloudShadow", Vtable = 0x324B9B8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXCloudShadow
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x1C)]
    public ulong Unk_1C;

    [FieldOffset(0x24)]
    public ulong Unk_24;

    [FieldOffset(0x2C)]
    public ulong Unk_2C;

    [FieldOffset(0x34)]
    public ulong Unk_34;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public float Unk_5C;

    [FieldOffset(0x60)]
    public float Unk_60;

    [FieldOffset(0x64)]
    public float Unk_64;
}
