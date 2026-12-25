using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSgCullingStrategy</summary>
[GameClass("CS::CSSgCullingStrategy", Vtable = 0x3AE0898, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSSgCullingStrategy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 1517F30 virtual CS::CSSgCullingStrategy[10]; set to 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;
}
