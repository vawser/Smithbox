using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRemoFactory</summary>
[GameClass("CS::CSRemoFactory", Vtable = 0x2C81908, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSRemoFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
