using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4Time</summary>
[GameClass("FD4::FD4Time", Vtable = 0x2BDA590, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FD4Time
{
    [FieldOffset(0x0)]
    public FD4TimeTemplate_float Base;
}
