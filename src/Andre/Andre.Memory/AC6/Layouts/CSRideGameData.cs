using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRideGameData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRideGameData")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSRideGameData
{
    /// <summary>Not named yet. Seen: set to a pointer to DLUT::DLReferenceCountObject+0 (on CS::CSWordCheckedStringInternal); compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
