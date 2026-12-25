using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSWorldGeomManImp points to at 0x1D0. It has no vtable, so the game doesn't tell its name. Creates rolling objects around the player: assets that are dropped at random while the player is in one of the listed map areas</summary>
[GameClass("CS::CSWorldGeomManImp+1D0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct RuntimeAssetSpawner
{
    /// <summary>Seconds since the last rolling object.</summary>
    [FieldOffset(0x0)]
    [Source("BB6A00 adds delta time and compares it with the interval")]
    public float RollingObjTimer;

    /// <summary>Most rolling objects alive at once.</summary>
    [FieldOffset(0x4)]
    [Source("BB6F30 makes none when RollingObjCount has reached it")]
    public int RollingObjLimit;

    /// <summary>Seconds until the next rolling object.</summary>
    [FieldOffset(0x8)]
    [Source("BB6A00 rolls it between the smallest and largest interval")]
    public float RollingObjInterval;

    /// <summary>Shortest distance in metres from the player a rolling object is created at.</summary>
    [FieldOffset(0xC)]
    [Source("BB6F30 rolls the distance from it")]
    public float RollingObjDistanceMin;

    /// <summary>Longest distance in metres from the player a rolling object is created at.</summary>
    [FieldOffset(0x10)]
    [Source("BB6F30 rolls the distance up to it and lowers the minimum to it")]
    public float RollingObjDistanceMax;

    /// <summary>Shortest time in seconds between rolling objects.</summary>
    [FieldOffset(0x14)]
    [Source("BB6A00 rolls the interval from it")]
    public float RollingObjIntervalMin;

    /// <summary>Longest time in seconds between rolling objects.</summary>
    [FieldOffset(0x18)]
    [Source("BB6A00 rolls the interval up to it")]
    public float RollingObjIntervalMax;

    /// <summary>Largest angle in degrees to either side of the way the camera looks; 180 is all around.</summary>
    [FieldOffset(0x1C)]
    [Source("BB6F30 rolls between minus and plus this and adds the camera's yaw in degrees")]
    public float RollingObjAngleRange;

    /// <summary>Height in metres above and below the player that is searched for ground.</summary>
    [FieldOffset(0x20)]
    [Source("BB6F30 looks for ground from this far above to this far below the player")]
    public float RollingObjRayHeight;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Start of the list of asset IDs a rolling object is picked from.</summary>
    [FieldOffset(0x38)]
    [Source("BB6F30 picks a random entry and looks its AssetEnvironmentGeometryParam row up")]
    public nint RollingObjAssetIds;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x40)]
    [Source("BB6F30 works the number of entries out with it")]
    public nint RollingObjAssetIdsEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Start of the list of map areas with rolling objects.</summary>
    [FieldOffset(0x58)]
    [Source("BB6F30 makes none when the area number (AA of mAA) of the player's map is not in the list")]
    public nint RollingObjAreas;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x60)]
    [Source("BB6F30 stops its search here")]
    public nint RollingObjAreasEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Start of the list of map IDs without rolling objects.</summary>
    [FieldOffset(0x78)]
    [Source("BB6F30 makes none when the player's map ID is in the list")]
    public nint ExcludedMaps;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x80)]
    [Source("BB6F30 stops its search here")]
    public nint ExcludedMapsEnd;

    /// <summary>Allocator of the rolling object list.</summary>
    [FieldOffset(0x90)]
    [Source("BB6B90 frees the entries of the list with it")]
    public nint RollingObjAllocator;

    /// <summary>List of the rolling objects alive.</summary>
    [FieldOffset(0x98)]
    [Source("BB6B90 goes through it and removes the ones that are done")]
    public nint RollingObjList;

    /// <summary>Number of rolling objects alive.</summary>
    [FieldOffset(0xA0)]
    [Source("BB6B90 takes 1 away for each entry it removes")]
    public long RollingObjCount;

    /// <summary>Set it to remove all rolling objects.</summary>
    [FieldOffset(0xA8)]
    [Source("BB6A00 then removes every rolling object, empties the list and clears it")]
    public bool RemoveAllRequested;

    /// <summary>No new rolling objects are created.</summary>
    [FieldOffset(0xA9)]
    [Source("BB6A00 makes no new one while it is set")]
    public bool DisableRollingObjs;

    /// <summary>Height in metres above the ground for all rolling objects; 0 or less for the height of the asset's own row.</summary>
    [FieldOffset(0xB0)]
    [Source("BB6F30 uses it instead of AssetEnvironmentGeometryParam.autoCreateOffsetHeight when it is above 0")]
    public float RollingObjHeightOverride;

    /// <summary>Rolling objects get their own physics values.</summary>
    [FieldOffset(0xB4)]
    [Source("BD6D20 uses the four values after it for rolling objects when it is set")]
    public bool HasRollingObjPhysics;

    /// <summary>Slows the movement of rolling objects.</summary>
    [FieldOffset(0xB8)]
    [Source("inferred: BD6D20 hands it to the physics body where other assets get 0.2")]
    public float RollingObjLinearDamping;

    /// <summary>Slows the spinning of rolling objects.</summary>
    [FieldOffset(0xBC)]
    [Source("inferred: BD6D20 hands it to the physics body where other assets get 0.1")]
    public float RollingObjAngularDamping;

    /// <summary>Highest speed of rolling objects.</summary>
    [FieldOffset(0xC0)]
    [Source("inferred: BD6D20 hands it to the physics body where other assets get 30")]
    public float RollingObjMaxSpeed;

    /// <summary>Highest spin speed of rolling objects, in radians per second.</summary>
    [FieldOffset(0xC4)]
    [Source("inferred: BD6D20 hands it to the physics body where other assets get 12.57, two turns a second")]
    public float RollingObjMaxSpinSpeed;
}
