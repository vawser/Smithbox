using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::PadMan</summary>
[GameClass("NS_FRPG::PadMan", Vtable = 0x12DE4D0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct PadMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public PadDevice* PadDevice;

    [FieldOffset(0x20)]
    public PadDevice* PadDevice_20;

    [FieldOffset(0x28)]
    public PadDevice* PadDevice_28;

    [FieldOffset(0x30)]
    public PadProf* PadProf;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public FrpgSixaxis* Sixaxis;

    /// <summary>Points to a NS_FRPG::PadConfig</summary>
    [FieldOffset(0x58)]
    public nint PadConfig;

    [FieldOffset(0x63)]
    public byte Unk_63;

    [FieldOffset(0x64)]
    public float Unk_64;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public DefaultPad* DefaultPad;

    [FieldOffset(0x80)]
    public DbgCamPad* DbgCamPad;

    [FieldOffset(0x88)]
    public DbgMenuPad* DbgMenuPad;

    [FieldOffset(0x90)]
    public DbgMapWalkPad* DbgMapWalkPad;

    [FieldOffset(0x98)]
    public nint Unk_98;

    [FieldOffset(0xA0)]
    public DLUserInputTraitsImpl_DLMultiThreadingPolicy* DLUserInputTraitsImpl_DLMultiThreadingPolicy;
}
