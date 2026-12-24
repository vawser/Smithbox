using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgMovie</summary>
[GameClass("NS_FRPG::FrpgMovie", Vtable = 0xD6AC58, Size = 0x54)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct FrpgMovie
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x3C)]
    public byte Unk_3C;

    [FieldOffset(0x3D)]
    public byte Unk_3D;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;
}
