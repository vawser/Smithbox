using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MtdRepositoryImp. Holds the loaded materials</summary>
[GameClass("CS::MtdRepositoryImp", Vtable = 0x3A88E28, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct MtdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The materials by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 1344BB0 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
