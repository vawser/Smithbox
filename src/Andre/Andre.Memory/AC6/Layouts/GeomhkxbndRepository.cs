using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::GeomhkxbndRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::GeomhkxbndRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GeomhkxbndRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::GeomhkxbndRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
