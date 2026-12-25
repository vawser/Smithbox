using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzDraw</summary>
[GameClass("CS::CSEzDraw", Vtable = 0x3A9F828, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEzDraw
{
    [FieldOffset(0x0)]
    public FD4HkEzDraw Base;
}
