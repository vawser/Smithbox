using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FaceGenManImp</summary>
[GameClass("NS_FRPG::FaceGenManImp", Vtable = 0x13DF1C8, Size = 0x1C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C8)]
public unsafe struct FaceGenMan
{
    [FieldOffset(0x0)]
    public DLRunnable Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    /// <summary>Points to a DLKR::DLThread</summary>
    [FieldOffset(0xF8)]
    public nint DLThread;

    [FieldOffset(0x100)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x138)]
    public DLPlainLightMutex DLPlainLightMutex_138;

    [FieldOffset(0x170)]
    public DLPlainLightMutex DLPlainLightMutex_170;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;
}
