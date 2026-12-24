using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXDrawSceneManager</summary>
[GameClass("GXBS::GXDrawSceneManager", Vtable = 0x3D512F0, Size = 0x1C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C8)]
public unsafe struct GXDrawSceneManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXLinearAllocator GXLinearAllocator;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public GXLinearAllocator* GXLinearAllocator_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Points to a global4929E28</summary>
    [FieldOffset(0x148)]
    public nint Global_4929E28;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;
}
