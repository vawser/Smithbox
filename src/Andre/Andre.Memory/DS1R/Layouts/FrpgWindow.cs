using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgWindow. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::FrpgWindow", Vtable = 0x12E0318)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct FrpgWindow
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x44)]
    public ulong Unk_44;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x6C)]
    public byte Unk_6C;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    public byte Unk_74;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x138)]
    public ulong Unk_138;
}
