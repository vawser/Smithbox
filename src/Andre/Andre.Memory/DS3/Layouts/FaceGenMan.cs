using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FaceGenManImp</summary>
[GameClass("NS_SPRJ::FaceGenManImp", Vtable = 0x2842198, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct FaceGenMan
{
    [FieldOffset(0x0)]
    public DLRunnable Base;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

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

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Points to a DLKR::DLThread</summary>
    [FieldOffset(0xB8)]
    public nint DLThread;

    [FieldOffset(0xC0)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xF8)]
    public DLPlainLightMutex DLPlainLightMutex_F8;

    [FieldOffset(0x130)]
    public DLPlainLightMutex DLPlainLightMutex_130;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x198)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;
}
