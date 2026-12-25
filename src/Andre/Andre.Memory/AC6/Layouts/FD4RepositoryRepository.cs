using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4RepositoryRepository. Holds the resource repositories of the game</summary>
[GameClass("FD4::FD4RepositoryRepository", Vtable = 0x423F218, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4RepositoryRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The repositories by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 329D000 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
