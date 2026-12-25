using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ParamRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ParamRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct ParamRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::ParamRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
