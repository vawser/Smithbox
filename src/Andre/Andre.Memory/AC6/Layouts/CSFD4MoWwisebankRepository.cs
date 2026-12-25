using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4MoWwisebankRepositoryImp. Loads and unloads the Wwise sound banks</summary>
[GameClass("CS::CSFD4MoWwisebankRepositoryImp", Vtable = 0x3B1DE80, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSFD4MoWwisebankRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The banks by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 16621D0 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Allocator of the map of loaded sound banks</summary>
    [FieldOffset(0xA0)]
    [Source("1662510 frees the map at +A8 with it")]
    public nint LoadedBanksAllocator;

    /// <summary>Head node of the map of loaded sound banks, by bank ID</summary>
    [FieldOffset(0xA8)]
    [Source("1662D80 adds a bank by its ID, with its name; 1662F30 removes it")]
    public nint LoadedBanksHead;

    /// <summary>Number of loaded sound banks</summary>
    [FieldOffset(0xB0)]
    [Source("1662AD0 compares it with the number of banks asked for")]
    public long LoadedBankCount;

    /// <summary>Allocator of the map of banks to unload</summary>
    [FieldOffset(0xB8)]
    [Source("1662510 frees the map at +C0 with it")]
    public nint UnloadBanksAllocator;
}
