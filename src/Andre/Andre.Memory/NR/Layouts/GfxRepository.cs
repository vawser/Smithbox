using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GfxRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded menu files (GFX)</summary>
[GameClass("CS::GfxRepositoryImp", Vtable = 0x2CA74D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GfxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E2F180 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
