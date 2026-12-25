using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFileRepository</summary>
[GameClass("CS::CSFileRepository", Vtable = 0x3726098, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSFileRepository
{
    [FieldOffset(0x0)]
    public FD4FileRepository Base;
}
