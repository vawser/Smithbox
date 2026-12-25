using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMapbndRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded map binders</summary>
[GameClass("CS::CSMapbndRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSMapbndRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::CSMapbndRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The binders by name</summary>
    [FieldOffset(0x78)]
    [Source("153FCB0 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
