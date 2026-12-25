using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomManImp points to at 0x200. It has no vtable, so the game doesn't tell its name. Creates rolling objects (RollingObjLotParam) and environment objects (EnvObjLotParam) around the player</summary>
[GameClass("CS::CSWorldGeomManImp+200")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9D)]
public unsafe struct RuntimeAssetSpawner
{
    /// <summary>Creation is stopped for a cutscene.</summary>
    [FieldOffset(0x0)]
    [Source("set while a cutscene plays, no asset is created then")]
    public bool IsPaused;

    /// <summary>Rolling objects may be created.</summary>
    [FieldOffset(0x1)]
    [Source("gates the rolling object update, on by default")]
    public bool EnableRollingObj;

    /// <summary>Set it to remove every rolling object.</summary>
    [FieldOffset(0x2)]
    [Source("update removes all rolling objects and clears it, set when a cutscene starts")]
    public bool ClearRollingObj;

    /// <summary>Most rolling objects alive at once.</summary>
    [FieldOffset(0x4)]
    [Source("compared with the count, 30 by default")]
    public int RollingObjMax;

    /// <summary>Seconds since the last rolling object.</summary>
    [FieldOffset(0x8)]
    [Source("delta time is added and compared with the interval")]
    public float RollingObjTimer;

    /// <summary>Seconds since rolling objects were last cleaned up.</summary>
    [FieldOffset(0xC)]
    [Source("delta time is added, at 1 the far and finished objects are removed")]
    public float RollingObjCleanupTimer;

    /// <summary>Seconds until the next rolling object.</summary>
    [FieldOffset(0x10)]
    [Source("rolled between the smallest and largest interval")]
    public float RollingObjInterval;

    /// <summary>Shortest distance in metres from the player a rolling object is created at.</summary>
    [FieldOffset(0x14)]
    [Source("lower bound of the random distance")]
    public float RollingObjDistanceMin;

    /// <summary>Longest distance in metres from the player a rolling object is created at.</summary>
    [FieldOffset(0x18)]
    [Source("upper bound of the random distance")]
    public float RollingObjDistanceMax;

    /// <summary>Shortest time in seconds between rolling objects.</summary>
    [FieldOffset(0x1C)]
    [Source("lower bound of the interval roll, function 6DC670")]
    public float RollingObjIntervalMin;

    /// <summary>Longest time in seconds between rolling objects.</summary>
    [FieldOffset(0x20)]
    [Source("upper bound of the interval roll, function 6DC670")]
    public float RollingObjIntervalMax;

    /// <summary>Largest angle in degrees to either side of the way the camera looks; 180 is all around.</summary>
    [FieldOffset(0x24)]
    [Source("6DAF90 rolls between minus and plus this and adds the camera's yaw, 180 by default")]
    public float RollingObjAngleRange;

    /// <summary>Height in metres searched for ground.</summary>
    [FieldOffset(0x28)]
    [Source("the ground ray is this long, centred on the player's height, 60 by default")]
    public float RollingObjRayHeight;

    /// <summary>RollingObjLotParam row in use at the player's position.</summary>
    [FieldOffset(0x2C)]
    [Source("the lot the last creation used, -1 before it")]
    public int RollingObjLotId;

    /// <summary>Allocator of the rolling object list.</summary>
    [FieldOffset(0x30)]
    [Source("6DAB80 frees the entries of the list after it with it")]
    public nint RollingObjAllocator;

    /// <summary>List of the rolling objects alive.</summary>
    [FieldOffset(0x38)]
    [Source("created rolling objects are added to it")]
    public nint RollingObjList;

    /// <summary>Number of rolling objects alive.</summary>
    [FieldOffset(0x40)]
    [Source("count beside the list")]
    public long RollingObjCount;

    /// <summary>Environment objects may be created.</summary>
    [FieldOffset(0x48)]
    [Source("gates the environment object update, off by default")]
    public bool EnableEnvObj;

    /// <summary>Set it to remove every environment object.</summary>
    [FieldOffset(0x49)]
    [Source("6DAD30 sets it when a cutscene starts, 6DBF60 then removes every environment object and clears it")]
    public bool ClearEnvObj;

    /// <summary>Most environment objects alive at once.</summary>
    [FieldOffset(0x4C)]
    [Source("6DB770 compares it with the count")]
    public int EnvObjMax;

    /// <summary>Seconds until the next environment object.</summary>
    [FieldOffset(0x50)]
    [Source("6DBF60 rolls it between the smallest and largest interval after each try")]
    public float EnvObjInterval;

    /// <summary>Seconds since the last environment object.</summary>
    [FieldOffset(0x54)]
    [Source("6DBF60 adds delta time, compares it with the interval and starts again at 0")]
    public float EnvObjTimer;

    /// <summary>Shortest distance in metres from the player.</summary>
    [FieldOffset(0x58)]
    [Source("lower bound of the random distance")]
    public float EnvObjDistanceMin;

    /// <summary>Longest distance in metres from the player.</summary>
    [FieldOffset(0x5C)]
    [Source("upper bound of the random distance")]
    public float EnvObjDistanceMax;

    /// <summary>Largest angle in degrees to either side of the world's +Z axis, not of the way the player faces; 180 is all around.</summary>
    [FieldOffset(0x60)]
    [Source("6DB770 rolls between minus and plus this, adds the sine to X and the cosine to Z of the player's position, 180 by default")]
    public float EnvObjAngleRange;

    /// <summary>Shortest time in seconds between environment objects.</summary>
    [FieldOffset(0x64)]
    [Source("6DBF60 uses it as lower bound of the interval roll")]
    public float EnvObjIntervalMin;

    /// <summary>Longest time in seconds between environment objects.</summary>
    [FieldOffset(0x68)]
    [Source("6DBF60 uses it as upper bound of the interval roll")]
    public float EnvObjIntervalMax;

    /// <summary>Lowest height in metres above the ground.</summary>
    [FieldOffset(0x6C)]
    [Source("6DB770 rolls the height added to the ground point between it and the next value")]
    public float EnvObjHeightMin;

    /// <summary>Highest height in metres above the ground.</summary>
    [FieldOffset(0x70)]
    [Source("upper bound of the same roll, function 6DB770")]
    public float EnvObjHeightMax;

    /// <summary>Height in metres searched for ground.</summary>
    [FieldOffset(0x74)]
    [Source("the ground ray is this long, centred on the player's height, 512 by default")]
    public float EnvObjRayHeight;

    /// <summary>Allocator of the environment object list.</summary>
    [FieldOffset(0x78)]
    [Source("6DAB80 frees the entries of the list after it with it")]
    public nint EnvObjAllocator;

    /// <summary>List of the environment objects alive.</summary>
    [FieldOffset(0x80)]
    [Source("created environment objects are added to it")]
    public nint EnvObjList;

    /// <summary>Number of environment objects alive.</summary>
    [FieldOffset(0x88)]
    [Source("count beside the list")]
    public long EnvObjCount;

    /// <summary>Stops new rolling objects.</summary>
    [FieldOffset(0x90)]
    [Source("6DAF90 checks it last before a rolling object is created")]
    public bool DisableRollingObjCreate;

    /// <summary>Stops new environment objects.</summary>
    [FieldOffset(0x91)]
    [Source("checked last before an environment object is created")]
    public bool DisableEnvObjCreate;

    /// <summary>Height in metres above the ground for all rolling objects; -1 for the asset's own.</summary>
    [FieldOffset(0x94)]
    [Source("above 0 it replaces AssetEnvironmentGeometryParam.autoCreateOffsetHeight")]
    public float RollingObjHeightOverride;

    /// <summary>Height in metres above the ground for all environment objects; -1 for the rolled one.</summary>
    [FieldOffset(0x98)]
    [Source("above 0 it replaces the rolled height")]
    public float EnvObjHeightOverride;

    /// <summary>Shows the environment objects on screen.</summary>
    [FieldOffset(0x9C)]
    [Source("6DBF60 draws each environment object's name and height while it is set")]
    public bool ShowEnvObjDebug;
}
