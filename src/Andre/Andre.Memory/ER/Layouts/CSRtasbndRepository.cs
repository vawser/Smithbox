using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRtasbndRepositoryImp</summary>
[GameClass("CS::CSRtasbndRepositoryImp", Vtable = 0x2BBBF90, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSRtasbndRepository
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)] public nint DLPlainAdaptiveMutex_1;
}
