using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4MoWwisebankRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4MoWwisebankRepositoryImp", Vtable = 0x2CB93D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSFD4MoWwisebankRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Allocator of the map of loaded sound banks</summary>
    [FieldOffset(0xA0)]
    [Source("inferred: F138A0 empties the map at +A8 with it, under the lock at +D0")]
    public nint LoadedBanksAllocator;

    /// <summary>Head node of the map of loaded sound banks, by bank ID</summary>
    [FieldOffset(0xA8)]
    [Source("inferred: F138A0 empties it, as ER's DCCC20 does with the map where DCD2B0 adds a bank by ID")]
    public nint LoadedBanksHead;

    /// <summary>Number of loaded sound banks</summary>
    [FieldOffset(0xB0)]
    [Source("inferred: F138A0 clears it with the map")]
    public long LoadedBankCount;

    /// <summary>Allocator of the map of banks to unload</summary>
    [FieldOffset(0xB8)]
    [Source("inferred: F138A0 empties the map at +C0 with it, under the lock at +D0")]
    public nint UnloadBanksAllocator;

    /// <summary>Head node of the map of sound banks waiting to be unloaded</summary>
    [FieldOffset(0xC0)]
    [Source("inferred: F138A0 empties it; ER's DCD6A0 moves a released bank there from the loaded ones")]
    public nint UnloadBanksHead;

    /// <summary>Number of sound banks waiting to be unloaded</summary>
    [FieldOffset(0xC8)]
    [Source("inferred: F138A0 clears it with the map")]
    public long UnloadBankCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;
}
