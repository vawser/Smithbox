using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>MsldRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MsldRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct MsldRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of MsldRepository.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
