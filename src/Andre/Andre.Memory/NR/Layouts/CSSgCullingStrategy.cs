using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSgCullingStrategy</summary>
[GameClass("CS::CSSgCullingStrategy", Vtable = 0x2CA4B20, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSSgCullingStrategy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;
}
