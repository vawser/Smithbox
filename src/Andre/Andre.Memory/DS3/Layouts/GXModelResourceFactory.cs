using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXModelResourceFactory. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXModelResourceFactory", Vtable = 0x3D43898)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXModelResourceFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
