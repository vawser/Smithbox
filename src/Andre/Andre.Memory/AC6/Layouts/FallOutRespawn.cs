using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerIns points to at 0x4B30. It has no vtable, so the game doesn't tell its name. Puts the player back after a fall out of the map.</summary>
[GameClass("CS::PlayerIns+4B30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FallOutRespawn
{
    /// <summary>Player it belongs to.</summary>
    [FieldOffset(0x0)]
    [Source("constructor B61FF0; B6C3A0")]
    public PlayerIns* Owner;

    /// <summary>Position the player is put back to.</summary>
    [FieldOffset(0x10)]
    [Source("B6A3B0 sends the player to it (virtual 7A8, 742D80)")]
    public Vector4 Position;

    /// <summary>Rotation the player is put back with.</summary>
    [FieldOffset(0x20)]
    [Source("B6A3B0 gives it to the same call")]
    public Vector4 Rotation;
}
