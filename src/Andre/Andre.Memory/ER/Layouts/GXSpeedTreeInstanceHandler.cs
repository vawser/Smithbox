using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSPT::GXSpeedTreeInstanceHandler</summary>
[GameClass("GXSPT::GXSpeedTreeInstanceHandler", Vtable = 0x307FFE8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXSpeedTreeInstanceHandler
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXSpeedTreeRenderer* Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public nint Unk_20;

    [FieldOffset(0x28)]
    public float Unk_28;

    [FieldOffset(0x2C)]
    public float Unk_2C;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x48)]
    public ushort Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x54)]
    public float Unk_54;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public float Unk_5C;
}
