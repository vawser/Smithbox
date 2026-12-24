using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEzDraw. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzDraw", Vtable = 0x2C96FE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEzDraw
{
    [FieldOffset(0x0)]
    public FD4HkEzDraw Base;
}
