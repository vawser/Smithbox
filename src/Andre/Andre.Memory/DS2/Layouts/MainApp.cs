using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>MainApp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MainApp", Vtable = 0xF512A4)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1BC)]
public unsafe struct MainApp
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x24)]
    public byte Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0xC0)]
    public float Unk_C0;

    [FieldOffset(0xC4)]
    public float Unk_C4;

    [FieldOffset(0xD8)]
    public byte Unk_D8;

    [FieldOffset(0xD9)]
    public byte Unk_D9;

    [FieldOffset(0xDA)]
    public byte Unk_DA;

    [FieldOffset(0xDB)]
    public byte Unk_DB;

    [FieldOffset(0xDC)]
    public byte Unk_DC;

    [FieldOffset(0xDD)]
    public byte Unk_DD;

    [FieldOffset(0xE1)]
    public byte Unk_E1;

    [FieldOffset(0xE2)]
    public byte Unk_E2;

    [FieldOffset(0xE3)]
    public byte Unk_E3;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xEC)]
    public uint Unk_EC;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0x100)]
    public byte Unk_100;

    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x150)]
    public byte Unk_150;

    [FieldOffset(0x151)]
    public byte Unk_151;

    [FieldOffset(0x158)]
    public uint Unk_158;

    [FieldOffset(0x15C)]
    public uint Unk_15C;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x160)]
    public uint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x180)]
    public byte Unk_180;

    [FieldOffset(0x184)]
    public uint Unk_184;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x18C)]
    public uint Unk_18C;

    [FieldOffset(0x190)]
    public uint Unk_190;

    [FieldOffset(0x199)]
    public byte Unk_199;

    [FieldOffset(0x1A0)]
    public uint Unk_1A0;

    [FieldOffset(0x1A8)]
    public uint Unk_1A8;

    [FieldOffset(0x1AC)]
    public uint Unk_1AC;

    [FieldOffset(0x1B0)]
    public uint Unk_1B0;

    [FieldOffset(0x1B8)]
    public uint Unk_1B8;
}
