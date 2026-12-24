using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgTrophyMan_forWIN32</summary>
[GameClass("NS_FRPG::FrpgTrophyMan_forWIN32", Vtable = 0x12DBDF8, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct FrpgTrophyMan_forWIN32
{
    [FieldOffset(0x0)]
    public DLRunnable Base;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public byte Unk_60;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
