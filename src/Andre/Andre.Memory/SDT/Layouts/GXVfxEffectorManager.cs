using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXVFX::GXVfxEffectorManager</summary>
[GameClass("GXVFX::GXVfxEffectorManager", Vtable = 0x326A1D8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXVfxEffectorManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    [FieldOffset(0x70)]
    public Vector4 Unk_70;

    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0xAC)]
    public uint Unk_AC;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xE8)]
    public nint DLPlainLightMutex;

    [FieldOffset(0x118)]
    public byte Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
