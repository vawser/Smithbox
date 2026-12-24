using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLCR2D::LoadManagerImpl</summary>
[GameClass("DLCR2D::LoadManagerImpl", Vtable = 0x32A3608, Size = 0xE40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE40)]
public unsafe struct LoadManager
{
    [FieldOffset(0x0)] public DLRunnable Base;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x80)] public uint Unk_80;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xD0)] public uint Unk_D0;
    [FieldOffset(0xD4)] public uint Unk_D4;
    [FieldOffset(0xD8)] public ulong Unk_D8;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)] public nint DLPlainLightMutex;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x1A0)] public ulong Unk_1A0;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1C0)] public ulong Unk_1C0;
    [FieldOffset(0x1C8)] public ulong Unk_1C8;
    [FieldOffset(0x248)] public ulong Unk_248;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x270)] public ulong Unk_270;
    [FieldOffset(0x280)] public ulong Unk_280;
    [FieldOffset(0x288)] public ulong Unk_288;
    [FieldOffset(0x2A8)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x588)] public ulong Unk_588;
    [FieldOffset(0x640)] public FileDevice FileDevice;
    [FieldOffset(0x8F0)] public ulong Unk_8F0;
    [FieldOffset(0x9A8)] public FileDevice FileDevice_9A8;
    [FieldOffset(0xC58)] public ulong Unk_C58;
    [FieldOffset(0xD2F)] public byte Unk_D2F;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xD30)] public nint DLPlainLightMutex_D30;
    [FieldOffset(0xD60)] public ulong Unk_D60;
    [FieldOffset(0xD68)] public uint Unk_D68;
    [FieldOffset(0xD70)] public ulong Unk_D70;
    [FieldOffset(0xD78)] public ulong Unk_D78;
    [FieldOffset(0xD80)] public DLThread DLThread;
    [FieldOffset(0xE38)] public byte Unk_E38;
}
