using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::detail::SLSessionResultInfo</summary>
[GameClass("SaveLoad2::detail::SLSessionResultInfo", Vtable = 0x419B1B0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SLSessionResultInfo
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
