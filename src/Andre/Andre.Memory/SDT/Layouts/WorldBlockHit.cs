using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockHit. The collisions of one map block</summary>
[GameClass("NS_SPRJ::WorldBlockHit", Vtable = 0x2A1C600, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct WorldBlockHit
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map block the collisions belong to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 9BDD50 stores it")]
    public WorldBlockInfo* Info;

    /// <summary>Groups whose collisions are kept loaded, one bit each.</summary>
    [FieldOffset(0x38)]
    [Source("AFFB20 writes it for every block, two sets joined by 822EE0; 9BDF00 keeps a collision loaded when one of its groups is set here")]
    public fixed uint BackreadGroups[8];

    /// <summary>Layers of the map that are in use, one bit each.</summary>
    [FieldOffset(0x58)]
    [Source("C44AA0 writes it, and the same value to the block's map pieces, objects, characters, effects and sounds, when C44A00 finds the layers of the block changed; 9BDF00 and 9B9A90 test the layer value of each collision against it")]
    public uint MapStudioLayers;

    /// <summary>Number of collisions in the block.</summary>
    [FieldOffset(0x5C)]
    [Source("9BF920 takes it from the map file")]
    public int CollisionCount;

    /// <summary>Array of the block's collisions.</summary>
    [FieldOffset(0x60)]
    [Source("9BF920 makes HitIns entries of 1C0h bytes")]
    public nint Collisions;

    /// <summary>Number of collisions with an entity ID.</summary>
    [FieldOffset(0x68)]
    [Source("9BF920 counts the pairs after it")]
    public int EntityIdCount;

    /// <summary>Array of pairs: entity ID and number of the collision.</summary>
    [FieldOffset(0x70)]
    [Source("9BF920 fills it with pairs of 8 bytes")]
    public nint EntityIds;
}
