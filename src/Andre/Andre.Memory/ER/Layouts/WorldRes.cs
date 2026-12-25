using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldRes. Loads and keeps the files of the maps</summary>
[GameClass("CS::WorldRes", Vtable = 0x2A831A0, Size = 0xB33A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB33A0)]
public unsafe struct WorldRes
{
    [FieldOffset(0x0)]
    public WorldInfo Base;

    /// <summary>Number of legacy map areas with files.</summary>
    [FieldOffset(0xB760)]
    [Source("66CE10 sets it to the number of WorldAreaRes it made")]
    public int AreaResCount;

    /// <summary>Array of the files of legacy map areas.</summary>
    [FieldOffset(0xB768)]
    [Source("66CE10 makes the WorldAreaRes here")]
    public nint AreaRes;

    /// <summary>Number of open world areas with files.</summary>
    [FieldOffset(0xB778)]
    [Source("66D0A0 sets it to the number of WorldGridAreaRes it made")]
    public int GridAreaResCount;

    /// <summary>Array of the files of open world areas.</summary>
    [FieldOffset(0xB780)]
    [Source("66D0A0 makes the WorldGridAreaRes here")]
    public nint GridAreaRes;

    /// <summary>Number of map blocks with files.</summary>
    [FieldOffset(0xB788)]
    [Source("66C9D0 goes through this many entries of the array after it to remove them")]
    public int BlockResCount;

    /// <summary>Array of the files of the map blocks.</summary>
    [FieldOffset(0xB790)]
    [Source("66CE10 makes the WorldBlockRes here")]
    public nint BlockRes;

    /// <summary>Map the loading is centred on; -1 for none.</summary>
    [FieldOffset(0xB798)]
    [Source("66EC40 stores the new map here when it differs, 670130 draws it as the active one")]
    public int MapId;

    /// <summary>Map the loading was centred on before.</summary>
    [FieldOffset(0xB79C)]
    [Source("66EC40 stores the old MapId here")]
    public int PreviousMapId;

    /// <summary>Map the player is sent to.</summary>
    [FieldOffset(0xB7A0)]
    [Source("622500 stores the map of a warp here, -1 at the start")]
    public int WarpMapId;

    /// <summary>A FieldArea uses this object.</summary>
    [FieldOffset(0xB7A4)]
    [Source("66E8C0 sets it when FieldArea takes the object and reports an error when it is already set, 66EBDA clears it")]
    public bool IsInUse;

    /// <summary>Position the loading is centred on.</summary>
    [FieldOffset(0xB7B0)]
    [Source("66EC60 stores it, 66EC80 moves it with the world")]
    public Vector4 LoadPosition;

    /// <summary>LoadPosition is valid.</summary>
    [FieldOffset(0xB7C0)]
    [Source("66EC60 sets it with the position, 66E220 clears it")]
    public bool HasLoadPosition;

    /// <summary>The common event script should be loaded.</summary>
    [FieldOffset(0xB7C1)]
    [Source("66F5F0 sets it, 671CE0 loads the common event file while it is set and unloads it when it is not")]
    public bool WantsCommonEvents;

    /// <summary>State of the common event script: 0 none, 1 loading, 2 running, 3 stopping.</summary>
    [FieldOffset(0xB7C4)]
    [Source("671CE0 goes through it: 0 loads event:/common_func.emevd, 1 waits and starts common, 2 runs, 3 unloads")]
    public int CommonEventState;

    /// <summary>First of the pointers to the area files of both kinds; the others follow it.</summary>
    [FieldOffset(0xB3030)]
    [Source("66C0F0 stores a pointer to every area of both kinds from here on")]
    public nint AllAreaRes;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0xB3140)]
    [Source("66C0F0 counts it up for each pointer")]
    public int AllAreaResCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 58B5D0.</summary>
    [FieldOffset(0xB3380)]
    public ulong Unk_B3380;

    /// <summary>Not named yet. Seen: set to the result of 588C10; points to an object: reads its +0 (UInt64); passed as r9 to 58B5D0.</summary>
    [FieldOffset(0xB3388)]
    public ulong Unk_B3388;
}
