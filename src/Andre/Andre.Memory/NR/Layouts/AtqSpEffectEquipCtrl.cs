using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::AtqSpEffectEquipCtrl</summary>
[GameClass("CS::AtqSpEffectEquipCtrl", Vtable = 0x2C1AB28, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct AtqSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
