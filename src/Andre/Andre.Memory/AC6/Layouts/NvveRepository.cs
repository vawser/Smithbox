using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::NvveRepository. Holds the loaded NVVE files</summary>
[GameClass("CS::NvveRepository", Vtable = 0x3AD2E40, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct NvveRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 14DA160 virtual CS::NvveRepository[28]; returned by 14DA170 virtual CS::NvveRepository[88].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 14DA1F0 virtual CS::NvveRepository[90].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 14D9D60 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
