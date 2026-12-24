using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXAOFieldsRenderer</summary>
[GameClass("GXSR::GXAOFieldsRenderer", Vtable = 0x2F21180, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXAOFieldsRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x80)]
    public ulong Unk_80;
}
