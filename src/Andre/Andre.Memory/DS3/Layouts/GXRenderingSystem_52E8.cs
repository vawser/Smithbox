using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What GXSR::GXRenderingSystem points to at 0x52E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+52E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x41C8)]
public unsafe struct GXRenderingSystem_52E8
{
    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x80)]
    public int Unk_80;

    [FieldOffset(0x270)]
    public ulong Unk_270;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x4170)]
    public GXTextureBase* GXTextureBase;

    [FieldOffset(0x4178)]
    public uint Unk_4178;

    [FieldOffset(0x417C)]
    public uint Unk_417C;

    [FieldOffset(0x4180)]
    public ulong Unk_4180;

    [FieldOffset(0x4198)]
    public ulong Unk_4198;

    [FieldOffset(0x41A0)]
    public ulong Unk_41A0;

    [FieldOffset(0x41B0)]
    public byte Unk_41B0;

    [FieldOffset(0x41B1)]
    public byte Unk_41B1;

    [FieldOffset(0x41B8)]
    public ulong Unk_41B8;

    [FieldOffset(0x41C0)]
    public byte Unk_41C0;

    [FieldOffset(0x41C4)]
    public uint Unk_41C4;
}
