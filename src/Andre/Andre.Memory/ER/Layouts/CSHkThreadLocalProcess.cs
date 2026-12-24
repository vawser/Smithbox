using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkThreadLocalProcess</summary>
[GameClass("CS::CSHkThreadLocalProcess", Vtable = 0x2B95D30, Size = 0x308)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x308)]
public unsafe struct CSHkThreadLocalProcess
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x8)] public nint DLPlainLightMutex;
}
