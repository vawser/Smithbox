using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FieldInsBase. Start of everything that is placed in the map: characters, assets and bullets</summary>
[GameClass("CS::FieldInsBase", Vtable = 0x37C2D98, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FieldInsBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of this object: its type in bits 28 to 30 of the low half, map block in the high half.</summary>
    [FieldOffset(0x8)]
    [Source("passed to B3C270 (handle to object lookup), compared with the player's")]
    public ulong FieldInsHandle;
}
