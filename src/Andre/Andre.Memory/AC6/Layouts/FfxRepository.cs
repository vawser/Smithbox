using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FfxRepositoryImp. Holds the loaded visual effects (FXR)</summary>
[GameClass("CS::FfxRepositoryImp", Vtable = 0x3AE7680, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FfxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The effects by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 1538C40 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
