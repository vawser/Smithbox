using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MatchingViewModel</summary>
[GameClass("CS::MatchingViewModel", Vtable = 0x2C48C28, Size = 0x1D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D8)]
public unsafe struct MatchingViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x60)]
    public byte Unk_60;

    [FieldOffset(0x61)]
    public byte Unk_61;

    [FieldOffset(0x62)]
    public byte Unk_62;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0xB8)]
    public byte Unk_B8;

    [FieldOffset(0xBA)]
    public byte Unk_BA;

    [FieldOffset(0x150)]
    public byte Unk_150;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x178)]
    public uint Unk_178;

    /// <summary>vtable of an embedded CS::CSMenuInputHistory, whose own fields aren't traced</summary>
    [FieldOffset(0x180)]
    public nint MenuInputHistory;

    /// <summary>vtable of an embedded CS::CSMenuInputHistory, whose own fields aren't traced</summary>
    [FieldOffset(0x1A0)]
    public nint MenuInputHistory_1A0;

    [FieldOffset(0x1C2)]
    public byte Unk_1C2;
}
