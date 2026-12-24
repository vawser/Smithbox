using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::TexRepositoryImp</summary>
[GameClass("CS::TexRepositoryImp", Vtable = 0x2B7BC50, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct TexRepository
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)] public nint DLPlainLightMutex;
}
