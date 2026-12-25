using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MsbResCap</summary>
[GameClass("CS::MsbResCap", Vtable = 0x2CA8738, Size = 0x12A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12A0)]
public unsafe struct MsbResCap
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
