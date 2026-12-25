using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ServerRequestJob</summary>
[GameClass("CS::ServerRequestJob", Vtable = 0x3A132A0, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct ServerRequestJob
{
    [FieldOffset(0x0)]
    public FixOrderJobSequence Base;
}
