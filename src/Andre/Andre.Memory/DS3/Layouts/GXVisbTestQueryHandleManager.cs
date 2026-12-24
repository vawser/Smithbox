using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSG::GXVisbTestQueryHandleManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXVisbTestQueryHandleManager", Vtable = 0x3D610A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXVisbTestQueryHandleManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
