using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12598. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+12598")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11338)]
public unsafe struct GXRenderingSystem_12598
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0xA8)]
    public int Unk_A8;

    [FieldOffset(0x298)]
    public ulong Unk_298;

    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    [FieldOffset(0x10FE1)]
    public byte Unk_10FE1;

    [FieldOffset(0x112E0)]
    public GXTextureBase* GXTextureBase;

    [FieldOffset(0x112E8)]
    public uint Unk_112E8;

    [FieldOffset(0x112EC)]
    public uint Unk_112EC;

    [FieldOffset(0x112F0)]
    public ulong Unk_112F0;

    [FieldOffset(0x112F8)]
    public ulong Unk_112F8;

    [FieldOffset(0x11310)]
    public ulong Unk_11310;

    [FieldOffset(0x11320)]
    public byte Unk_11320;

    [FieldOffset(0x11321)]
    public byte Unk_11321;

    [FieldOffset(0x11328)]
    public ulong Unk_11328;

    [FieldOffset(0x11330)]
    public byte Unk_11330;

    [FieldOffset(0x11334)]
    public uint Unk_11334;
}
