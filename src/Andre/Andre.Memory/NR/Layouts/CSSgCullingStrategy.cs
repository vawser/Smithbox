using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSgCullingStrategy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSSgCullingStrategy", Vtable = 0x2CA4B20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA)]
public unsafe struct CSSgCullingStrategy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x9)]
    public byte Unk_9;
}
