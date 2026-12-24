using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEventSosSignCtrl</summary>
[GameClass("NS_SPRJ::SprjEventSosSignCtrl", Vtable = 0x278E7D8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SprjEventSosSignCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public ushort Unk_28;

    [FieldOffset(0x2C)]
    public ulong Unk_2C;

    [FieldOffset(0x38)]
    public FXHGSfxCtrl* FXHGSfxCtrl;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
