using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::HgManImp</summary>
[GameClass("NS_FRPG::HgManImp", Vtable = 0x12CD2B8, Size = 0x858)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x858)]
public unsafe struct HgMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x6E0)]
    public ulong Unk_6E0;

    [FieldOffset(0x6E8)]
    public ulong Unk_6E8;

    [FieldOffset(0x6F0)]
    public ulong Unk_6F0;

    [FieldOffset(0x6F8)]
    public int Unk_6F8;

    [FieldOffset(0x700)]
    public HgMan_700* Unk_700;

    [FieldOffset(0x728)]
    public byte Unk_728;

    [FieldOffset(0x744)]
    public byte Unk_744;

    [FieldOffset(0x775)]
    public byte Unk_775;

    [FieldOffset(0x778)]
    public int Unk_778;

    /// <summary>Points to a NS_FRPG::FrpgHgInfo</summary>
    [FieldOffset(0x780)]
    public nint HgInfo;

    [FieldOffset(0x828)]
    public ulong Unk_828;

    [FieldOffset(0x840)]
    public ulong Unk_840;

    [FieldOffset(0x850)]
    public uint Unk_850;
}
