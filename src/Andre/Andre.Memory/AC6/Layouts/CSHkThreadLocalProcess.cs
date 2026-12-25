using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkThreadLocalProcess</summary>
[GameClass("CS::CSHkThreadLocalProcess", Vtable = 0x3AC3510, Size = 0x308)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x308)]
public unsafe struct CSHkThreadLocalProcess
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public DLPlainLightMutex DLPlainLightMutex;
}
