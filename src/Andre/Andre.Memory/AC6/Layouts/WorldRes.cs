using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldRes. Loads and keeps the files of the maps</summary>
[GameClass("CS::WorldRes", Vtable = 0x38AC968, Size = 0x29800)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29800)]
public unsafe struct WorldRes
{
    [FieldOffset(0x0)]
    public WorldInfo Base;

    /// <summary>Number of map areas with files.</summary>
    [FieldOffset(0x4390)]
    [Source("B80680 sets it to the number of WorldAreaRes it made")]
    public int AreaResCount;

    /// <summary>Array of the files of map areas.</summary>
    [FieldOffset(0x4398)]
    [Source("B80680 makes entries of 0x1E0 bytes here")]
    public WorldAreaRes* AreaRes;

    /// <summary>Number of map areas made of tiles, with files.</summary>
    [FieldOffset(0x43A8)]
    [Source("B80910 sets it to the number of WorldGridAreaRes it made")]
    public int GridAreaResCount;

    /// <summary>Array of the files of map areas made of tiles.</summary>
    [FieldOffset(0x43B0)]
    [Source("B80910 makes entries of 0x4A0 bytes here")]
    public nint GridAreaRes;

    /// <summary>Number of map blocks with files.</summary>
    [FieldOffset(0x43C8)]
    [Source("B801C0 goes through this many entries of the array after it to remove them, B823D0 checks an index against it")]
    public int BlockResCount;

    /// <summary>Array of the files of the map blocks.</summary>
    [FieldOffset(0x43D0)]
    [Source("B80680 makes entries of 0x740 bytes here, B823D0 returns one by its index")]
    public WorldBlockRes* BlockRes;

    /// <summary>Map the loading is centred on; -1 for none.</summary>
    [FieldOffset(0x43D8)]
    [Source("B35D80 stores the map it is given here when the player is moved; -1 from the constructor B81310")]
    public int MapId;

    /// <summary>A FieldArea uses this object.</summary>
    [FieldOffset(0x43E8)]
    [Source("the constructor of FieldArea sets it through B81F90, its destructor clears it through B823B0")]
    public bool IsInUse;

    /// <summary>Position the loading is centred on.</summary>
    [FieldOffset(0x43F0)]
    [Source("B824BF stores the given position here and sets the flag after it, B827EA loads around it")]
    public Vector4 LoadPosition;

    /// <summary>LoadPosition holds a position to load around in place of the usual one.</summary>
    [FieldOffset(0x4400)]
    [Source("B827EA takes the position before it only when this is set")]
    public bool HasLoadPosition;

    /// <summary>The common event script should run.</summary>
    [FieldOffset(0x4401)]
    [Source("B84F70 loads the common script while it is set and stops it when it is not")]
    public bool IsCommonEventWanted;

    /// <summary>State of the common event script: 0 none, 1 loading, 2 running, 3 stopping.</summary>
    [FieldOffset(0x4404)]
    [Source("B84F70 sets 1 when it loads event:/common_func.emevd, 2 when it starts common, 3 when it stops it and 0 when it is gone")]
    public int CommonEventState;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x29750)]
    [Source("B7F8C0 counts it up for each pointer")]
    public int AllAreaResCount;
}
