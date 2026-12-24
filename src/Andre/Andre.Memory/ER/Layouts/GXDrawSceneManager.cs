using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXDrawSceneManager</summary>
[GameClass("GXBS::GXDrawSceneManager", Vtable = 0x3037F60, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct GXDrawSceneManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public GXLinearAllocator GXLinearAllocator;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public GXLinearAllocator* GXLinearAllocator_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public GXLinearAllocator* GXLinearAllocator_70;
    [FieldOffset(0x78)] public GXLinearAllocator* GXLinearAllocator_78;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1D8)] public nint Unk_1D8;
    [FieldOffset(0x1F0)] public ulong Unk_1F0;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
}
