using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ServerRequestJob</summary>
[GameClass("CS::ServerRequestJob", Vtable = 0x2B409C0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ServerRequestJob
{
    [FieldOffset(0x0)] public FixOrderJobSequence Base;
}
