using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FfxRepositoryImp. Holds the loaded effects (FFX)</summary>
[GameClass("CS::FfxRepositoryImp", Vtable = 0x2CA7010, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FfxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded effects by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E2BA30 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
