using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MtdRepositoryImp. Holds the loaded materials</summary>
[GameClass("CS::MtdRepositoryImp", Vtable = 0x2B78868, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct MtdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded materials by name; the first one of a name wins</summary>
    [FieldOffset(0x78)]
    [Source("constructed here as a resource table; the material reader adds to it")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
