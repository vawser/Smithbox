using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::NvcRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NvcRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct NvcRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::NvcRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
