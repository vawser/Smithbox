using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzDraw</summary>
[GameClass("CS::CSEzDraw", Vtable = 0x2B835B0, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEzDraw
{
    [FieldOffset(0x0)]
    public FD4HkEzDraw Base;

    [FieldOffset(0x28)]
    public DLPlainLightMutex DLPlainLightMutex;
}
