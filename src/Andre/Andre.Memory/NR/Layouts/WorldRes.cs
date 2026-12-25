using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldRes. Loads and keeps the files of the maps</summary>
[GameClass("CS::WorldRes", Vtable = 0x2C32080, Size = 0x3CCB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3CCB0)]
public unsafe struct WorldRes
{
    [FieldOffset(0x0)]
    public WorldInfo Base;

    /// <summary>Number of legacy map areas with files.</summary>
    [FieldOffset(0x8840)]
    [Source("6841C0 sets it to the number of WorldAreaRes it made")]
    public int AreaResCount;

    /// <summary>Array of the files of legacy map areas.</summary>
    [FieldOffset(0x8848)]
    [Source("6841C0 makes the WorldAreaRes here")]
    public nint AreaRes;

    /// <summary>Number of open world areas with files.</summary>
    [FieldOffset(0x8858)]
    [Source("6834F0 sets it to the number of WorldGridAreaRes it made")]
    public int GridAreaResCount;

    /// <summary>Array of the files of open world areas.</summary>
    [FieldOffset(0x8860)]
    [Source("6834F0 takes the areas of 0x7F0 bytes each from it")]
    public nint GridAreaRes;

    /// <summary>Number of map blocks with files.</summary>
    [FieldOffset(0x8868)]
    [Source("683D30 goes through this many entries of the array after it to remove them")]
    public int BlockResCount;

    /// <summary>Array of the files of the map blocks.</summary>
    [FieldOffset(0x8870)]
    [Source("6841C0 makes the WorldBlockRes here")]
    public nint BlockRes;

    /// <summary>Map the loading is centred on; -1 for none.</summary>
    [FieldOffset(0x8878)]
    [Source("69AC70 stores the new map here when it differs")]
    public int MapId;

    /// <summary>Map the loading was centred on before.</summary>
    [FieldOffset(0x887C)]
    [Source("69AC70 stores the old MapId here")]
    public int PreviousMapId;

    /// <summary>Map the player is sent to.</summary>
    [FieldOffset(0x8880)]
    [Source("639230, which sends the player to a map and position, stores the map here")]
    public int WarpMapId;

    /// <summary>A FieldArea uses this object.</summary>
    [FieldOffset(0x8884)]
    [Source("69A7E0 sets it when FieldArea takes the object, unless it is already set")]
    public bool IsInUse;

    /// <summary>Position the loading is centred on.</summary>
    [FieldOffset(0x8890)]
    [Source("69ACA0 stores it, 69ACC0 moves it with the world")]
    public Vector4 LoadPosition;

    /// <summary>LoadPosition is valid.</summary>
    [FieldOffset(0x88A0)]
    [Source("69ACA0 sets it with the position")]
    public bool HasLoadPosition;

    /// <summary>The common event script should be loaded.</summary>
    [FieldOffset(0x88A1)]
    [Source("69E340 loads the common event file while it is set and unloads it when it is not")]
    public bool WantsCommonEvents;

    /// <summary>State of the common event script: 0 none, 1 loading, 2 running, 3 stopping.</summary>
    [FieldOffset(0x88A4)]
    [Source("69E340 goes through it: 0 loads the file, 1 waits and starts common, 2 runs, 3 unloads")]
    public int CommonEventState;

    /// <summary>First of the pointers to the area files of both kinds; the others follow it.</summary>
    [FieldOffset(0x3CAF0)]
    [Source("6834F0 stores a pointer to every area of both kinds from here on")]
    public nint AllAreaRes;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x3CBE0)]
    [Source("6834F0 counts it up for each pointer")]
    public int AllAreaResCount;
}
