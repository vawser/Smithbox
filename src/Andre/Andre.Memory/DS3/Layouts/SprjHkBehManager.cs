using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjHkBehManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjHkBehManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct SprjHkBehManager
{
    [FieldOffset(0x8)]
    public SprjHkBehManager_8* Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public byte Unk_50;

    [FieldOffset(0x51)]
    public byte Unk_51;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainConditionSignal&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x100)]
    public nint DLLifecycleAdapter_DLPlainConditionSignal;
}
