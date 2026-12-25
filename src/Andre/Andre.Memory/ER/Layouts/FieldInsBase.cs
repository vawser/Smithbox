using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FieldInsBase. Start of everything that is placed in the map: characters, assets and bullets</summary>
[GameClass("CS::FieldInsBase", Vtable = 0x2A2AE88, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FieldInsBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of this object: its type in bits 28 to 30 of the low half, map block in the high half.</summary>
    [FieldOffset(0x8)]
    [Source("passed to 62F360 (handle to object lookup), compared with the player's; constructor 6C6C00 stores it for assets, 6C9410 returns it for the event and Lua code")]
    public ulong FieldInsHandle;
}
