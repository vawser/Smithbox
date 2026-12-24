using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSActionButtonRegionSystemImp</summary>
[GameClass("CS::CSActionButtonRegionSystemImp", Vtable = 0x2B4A5A0, Size = 0x490)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x490)]
public unsafe struct CSActionButtonRegionSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public ulong Unk_20;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x460)] public nint DLPlainLightMutex;
}
