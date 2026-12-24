using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrWheelRotModule. Turns the wheels of carriages by the distance moved</summary>
[GameClass("CS::CSChrWheelRotModule", Vtable = 0x2C153E0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSChrWheelRotModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Turns the wheel bones of the model.</summary>
    [FieldOffset(0x10)]
    [Source("same use as in ER, function 4A4940")]
    public CSFD4LocationWheelModifier* WheelModifier;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    [FieldOffset(0x70)]
    public Vector4 Unk_70;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x81)]
    public byte Unk_81;

    [FieldOffset(0x82)]
    public byte Unk_82;

    [FieldOffset(0x83)]
    public byte Unk_83;

    [FieldOffset(0x90)]
    public ushort Unk_90;

    [FieldOffset(0x92)]
    public byte Unk_92;
}
