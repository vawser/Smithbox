using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXOutlineFilter</summary>
[GameClass("GXBS::GXOutlineFilter", Vtable = 0x304B568, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXOutlineFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 1C8D860; passed as rcx to 1C8D9A0; passed as rcx to 1C8DEA0.</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;
}
