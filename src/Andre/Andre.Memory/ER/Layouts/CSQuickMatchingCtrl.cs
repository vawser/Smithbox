using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSQuickMatchingCtrl</summary>
[GameClass("CS::CSQuickMatchingCtrl", Vtable = 0x2B46630, Size = 0x1B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B0)]
public unsafe struct CSQuickMatchingCtrl
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSQuickMatchingCtrl Base;

    [FieldOffset(0xB8)]
    public FD4Time FD4Time;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x120)]
    public FD4Time FD4Time_120;

    [FieldOffset(0x130)]
    public FD4Time FD4Time_130;

    [FieldOffset(0x140)]
    public FD4Time FD4Time_140;

    [FieldOffset(0x150)]
    public FD4Time FD4Time_150;

    [FieldOffset(0x160)]
    public FD4Time FD4Time_160;

    [FieldOffset(0x170)]
    public FD4Time FD4Time_170;

    [FieldOffset(0x188)]
    public byte Unk_188;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;
}
