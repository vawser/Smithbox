using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::ProfileSummary</summary>
[GameClass("NS_FRPG::ProfileSummary", Vtable = 0xDD5B10, Size = 0xE80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE80)]
public unsafe struct ProfileSummary
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x13)]
    public byte Unk_13;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x15)]
    public byte Unk_15;

    [FieldOffset(0x16)]
    public byte Unk_16;

    [FieldOffset(0x17)]
    public byte Unk_17;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;

    [FieldOffset(0x64)]
    public byte Unk_64;
}
