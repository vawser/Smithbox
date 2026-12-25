using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::PartsbndRepositoryImp. Holds the loaded parts binders of characters</summary>
[GameClass("CS::PartsbndRepositoryImp", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct PartsbndRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The binders by name</summary>
    [FieldOffset(0x78)]
    [Source("1540DD0 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
