using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::PlayerNetworkSession. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::PlayerNetworkSession")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct PlayerNetworkSession
{
    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
