using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFlverResourceFactory</summary>
[GameClass("CS::CSFlverResourceFactory", Vtable = 0x2C91A20, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct CSFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXFlverResourceFactory Base;
}
