using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>MainApp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MainApp", Vtable = 0x11D55A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct MainApp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0x134)]
    public byte Unk_134;

    [FieldOffset(0x136)]
    public byte Unk_136;

    [FieldOffset(0x137)]
    public byte Unk_137;

    [FieldOffset(0x139)]
    public byte Unk_139;

    [FieldOffset(0x13B)]
    public byte Unk_13B;

    [FieldOffset(0x13C)]
    public byte Unk_13C;

    [FieldOffset(0x140)]
    public uint Unk_140;

    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1A1)]
    public byte Unk_1A1;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1B0)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x1EC)]
    public uint Unk_1EC;

    [FieldOffset(0x200)]
    public uint Unk_200;

    [FieldOffset(0x209)]
    public byte Unk_209;

    [FieldOffset(0x298)]
    public ulong Unk_298;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x328)]
    public ulong Unk_328;
}
