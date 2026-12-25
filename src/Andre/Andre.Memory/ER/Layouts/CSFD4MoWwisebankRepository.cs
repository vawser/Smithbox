using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4MoWwisebankRepositoryImp</summary>
[GameClass("CS::CSFD4MoWwisebankRepositoryImp", Vtable = 0x2BCBFE0, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSFD4MoWwisebankRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Allocator of the map of loaded sound banks</summary>
    [FieldOffset(0xA0)]
    [Source("DCCC20 frees the map at +A8 with it")]
    public nint LoadedBanksAllocator;

    /// <summary>Head node of the map of loaded sound banks, by bank ID</summary>
    [FieldOffset(0xA8)]
    [Source("DCD2B0 adds a bank by its ID, with its name; DCD460 removes it")]
    public nint LoadedBanksHead;

    /// <summary>Number of loaded sound banks</summary>
    [FieldOffset(0xB0)]
    [Source("DCCC20 clears it with the map")]
    public long LoadedBankCount;

    /// <summary>Allocator of the map of banks to unload</summary>
    [FieldOffset(0xB8)]
    [Source("DCCC20 frees the map at +C0 with it")]
    public nint UnloadBanksAllocator;

    /// <summary>Head node of the map of sound banks waiting to be unloaded</summary>
    [FieldOffset(0xC0)]
    [Source("inferred: DCD6A0 looks up a released bank in the loaded ones and copies its ID and name there")]
    public nint UnloadBanksHead;

    /// <summary>Number of sound banks waiting to be unloaded</summary>
    [FieldOffset(0xC8)]
    [Source("count of the map at +C0 (DCCC20 clears the map)")]
    public long UnloadBankCount;

    [FieldOffset(0xD0)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;
}
