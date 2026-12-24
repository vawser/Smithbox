using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmeldRepositoryImp. Holds the loaded event name files (EMELD)</summary>
[GameClass("CS::CSEmeldRepositoryImp", Vtable = 0x2CA6B38, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmeldRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E29400 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
