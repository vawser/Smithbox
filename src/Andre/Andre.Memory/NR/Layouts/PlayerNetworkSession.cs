using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerNetworkSession</summary>
[GameClass("CS::PlayerNetworkSession", Vtable = 0x2CA4A10, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct PlayerNetworkSession
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
