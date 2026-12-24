using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXSceneBokehFilter</summary>
[GameClass("GXBS::GXSceneBokehFilter", Vtable = 0x32505C0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXSceneBokehFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xC)]
    public ulong Unk_C;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x8C)]
    public ushort Unk_8C;
}
