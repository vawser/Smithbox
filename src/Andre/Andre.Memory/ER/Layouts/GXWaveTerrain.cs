using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXWaveTerrain</summary>
[GameClass("GXSR::GXWaveTerrain", Vtable = 0x303F5A0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXWaveTerrain
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
