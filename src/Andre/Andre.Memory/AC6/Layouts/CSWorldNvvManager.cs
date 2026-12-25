using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldNvvManager. Its size isn't known: the struct ends at the last field found. Holds the navigation volumes of the loaded maps, through which flying enemies find their way.</summary>
[GameClass("CSWorldNvvManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8280)]
public unsafe struct CSWorldNvvManager
{
    /// <summary>The list of all maps with their areas and blocks.</summary>
    [FieldOffset(0x8080)]
    [Source("constructor 144F450 walks its areas and blocks")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of entries in Areas.</summary>
    [FieldOffset(0x8088)]
    [Source("144F450 walks Areas up to it")]
    public int AreaCount;

    /// <summary>Navigation volumes of the legacy map areas, one after the other.</summary>
    [FieldOffset(0x8090)]
    [Source("144F450 fills it with 1447200, 3C0h bytes for 20 entries")]
    public nint Areas;

    /// <summary>Number of entries in Blocks.</summary>
    [FieldOffset(0x8098)]
    [Source("144F450 walks Blocks up to it")]
    public int BlockCount;

    /// <summary>Navigation volumes of the map blocks, one after the other, room for 64.</summary>
    [FieldOffset(0x80A0)]
    [Source("144F450 fills it in steps of E0h with 1447BB0")]
    public nint Blocks;

    /// <summary>Number of entries in GridAreas.</summary>
    [FieldOffset(0x80A8)]
    [Source("144F450 walks GridAreas up to it")]
    public int GridAreaCount;

    /// <summary>Navigation volumes of the open-world style map areas, one after the other.</summary>
    [FieldOffset(0x80B0)]
    [Source("144F450 fills it in steps of 370h with 144E640")]
    public nint GridAreas;

    /// <summary>Number of entries in AllAreas.</summary>
    [FieldOffset(0x80B8)]
    [Source("144F450 counts it up; 1451A70 and 1451C60 walk that many")]
    public int AllAreaCount;

    /// <summary>Addresses of all map areas of both kinds.</summary>
    [FieldOffset(0x80C0)]
    [Source("144F450 adds a pointer for each area; 1451A70, 1451C60 and 1451420 walk it")]
    public fixed ulong AllAreas[40];

    /// <summary>The 1024 navigation volumes that the maps can use, one after the other.</summary>
    [FieldOffset(0x8200)]
    [Source("1452F60 takes the next free one in steps of 850h, 1445F60 tells whether it is in use")]
    public nint NaviVolumePool;

    /// <summary>Is told by the AI world about changes that obstacles make to the volumes.</summary>
    [FieldOffset(0x8208)]
    [Source("144F450 makes it with 1447110 and gives it to the AI world with 13F1BA0")]
    public nint PhysicsListener;

    /// <summary>Looks for the navigation volumes near the player.</summary>
    [FieldOffset(0x8210)]
    [Source("144F450 makes it with 1441A90")]
    public CSCollectNearNaviVolumeParts* NearVolumeCollector;

    /// <summary>Index in NaviVolumePool that was given out last.</summary>
    [FieldOffset(0x8218)]
    [Source("1452F60 goes on from it, wrapping at 1024")]
    public int LastPoolIndex;

    /// <summary>inferred: Debug: searches the test path.</summary>
    [FieldOffset(0x8220)]
    [Source("1451A70 moves it with the world by 57F3D0, as the navmesh manager does with its own")]
    public nint TestRouteNavigator;

    /// <summary>Not named yet. Seen: passed as rcx to 211003; tested for 0.</summary>
    [FieldOffset(0x8238)]
    public ulong Unk_8238;

    /// <summary>inferred: Debug: start of the test path.</summary>
    [FieldOffset(0x8250)]
    [Source("1451A70 moves it with the world; same place and use as in CSWorldNvmManager")]
    public Vector4 TestPathStart;

    /// <summary>inferred: Debug: goal of the test path.</summary>
    [FieldOffset(0x8260)]
    [Source("1451A70 moves it with the world; same place and use as in CSWorldNvmManager")]
    public Vector4 TestPathGoal;

    [FieldOffset(0x8270)]
    public float Unk_8270;

    [FieldOffset(0x8274)]
    public float Unk_8274;

    [FieldOffset(0x8278)]
    public float Unk_8278;

    [FieldOffset(0x827C)]
    public float Unk_827C;
}
