using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEmeldRepositoryImp. Holds the loaded EMELD files, the event names for debugging</summary>
[GameClass("CS::CSEmeldRepositoryImp", Vtable = 0x3AE6A40, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmeldRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 15353E0 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
