using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FaceGenManImp</summary>
[GameClass("CS::FaceGenManImp", Vtable = 0x29D40F8, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct FaceGenMan
{
    [FieldOffset(0x0)] public DLRunnable Base;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public DLThread* DLThread;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xC0)] public nint DLPlainLightMutex;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)] public nint DLPlainLightMutex_F0;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x120)] public nint DLPlainLightMutex_120;
    [FieldOffset(0x178)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
}
