using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x760. It has no vtable, so the game doesn't tell its name. Map blocks with lights that depend on regions.</summary>
[GameClass("CS::StageRend+760", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSRegionLightManager
{
    [FieldOffset(0x0)]
    [Source("function C79E80 frees the search tree through it")]
    public nint BlocksAllocator;

    /// <summary>Map blocks that have region lights, by map id.</summary>
    [FieldOffset(0x8)]
    [Source("function C7A350 calls the light update C7CBB0 of every CS::WorldBlockMap in it")]
    public nint Blocks;

    [FieldOffset(0x10)]
    [Source("counted down by function C7A890 when an entry is removed")]
    public long BlockCount;

    [FieldOffset(0x20)]
    [Source("function C7A350 stores the main player's position each frame")]
    public Vector4 PlayerPosition;

    [FieldOffset(0x30)]
    [Source("function C7A350 stores the position of the camera, or the player's without one")]
    public Vector4 CameraPosition;
}
