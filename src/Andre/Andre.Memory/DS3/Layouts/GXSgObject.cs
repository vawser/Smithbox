using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSG::GXSgObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgObject", Vtable = 0x3D5B7A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSgObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
