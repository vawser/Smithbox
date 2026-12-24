using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXTestVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXTestVolume", Vtable = 0x3242CC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXTestVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint GXTestVolume_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
