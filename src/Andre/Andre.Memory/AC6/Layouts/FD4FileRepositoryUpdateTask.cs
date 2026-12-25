using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4FileRepositoryUpdateTask</summary>
[GameClass("FD4::FD4FileRepositoryUpdateTask", Vtable = 0x423CB00, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FD4FileRepositoryUpdateTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FD4FileRepository* FD4FileRepository;
}
