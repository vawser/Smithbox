using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventSosSignCtrl</summary>
[GameClass("NS_SPRJ::SprjEventSosSignCtrl", Vtable = 0x2992900, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjEventSosSignCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public ushort Unk_2C;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public FXHGSfxCtrl* FXHGSfxCtrl;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public uint Unk_50;
}
