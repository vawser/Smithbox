using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEddRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEddRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSEddRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::CSEddRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
