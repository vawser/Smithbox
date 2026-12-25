using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldNvmManager. Its size isn't known: the struct ends at the last field found. Holds the navmeshes of the loaded maps and what the AI's path search needs around them.</summary>
[GameClass("CSWorldNvmManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x89A0)]
public unsafe struct CSWorldNvmManager
{
    /// <summary>Not named yet. Seen: copied to CSWorldNvmManager+3.</summary>
    [FieldOffset(0x0)]
    public uint Unk_0;

    /// <summary>Not named yet. Seen: copied to CSWorldNvmManager+7.</summary>
    [FieldOffset(0x4)]
    public uint Unk_4;

    /// <summary>Not named yet. Seen: copied to CSWorldNvmManager+B.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: copied to CSWorldNvmManager+13; address passed as rdx to 2923280.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: copied to CSWorldNvmManager+17.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: copied to CSWorldNvmManager+1B.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>The list of all maps with their areas and blocks.</summary>
    [FieldOffset(0x8480)]
    [Source("constructor 1438DF0 stores its argument")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of entries in Areas.</summary>
    [FieldOffset(0x8488)]
    [Source("1438DF0 copies WorldInfo+8")]
    public int AreaCount;

    /// <summary>Navmeshes of the legacy map areas, one after the other, room for 20.</summary>
    [FieldOffset(0x8490)]
    [Source("1438DF0 points it at the start of the object and fills it in steps of 30h")]
    public CSWorldAreaNvm* Areas;

    /// <summary>Number of entries in Blocks.</summary>
    [FieldOffset(0x8498)]
    [Source("1438DF0 copies WorldInfo+190")]
    public int BlockCount;

    /// <summary>Navmeshes of the map blocks, one after the other, room for 64.</summary>
    [FieldOffset(0x84A0)]
    [Source("1438DF0 fills it in steps of F0h with 142ED50; 143BF80 checks that all of them are ready")]
    public nint Blocks;

    /// <summary>Number of entries in GridAreas.</summary>
    [FieldOffset(0x84A8)]
    [Source("1438DF0 copies WorldInfo+18")]
    public int GridAreaCount;

    /// <summary>Navmeshes of the open-world style map areas, one after the other, room for 20.</summary>
    [FieldOffset(0x84B0)]
    [Source("1438DF0 fills it in steps of 370h with 14378E0")]
    public nint GridAreas;

    /// <summary>Number of entries in AllAreas.</summary>
    [FieldOffset(0x84B8)]
    [Source("1438DF0 counts it up for each area; 143C620 walks that many")]
    public int AllAreaCount;

    /// <summary>Addresses of all map areas of both kinds.</summary>
    [FieldOffset(0x84C0)]
    [Source("1438DF0 adds a pointer for each area; 143C620 and 143B430 walk it")]
    public fixed ulong AllAreas[40];

    /// <summary>The 1024 navmeshes that the maps can use, one after the other.</summary>
    [FieldOffset(0x8600)]
    [Source("143F110 takes the next free one in steps of 860h, 142B490 tells whether it is in use")]
    public nint NavimeshPool;

    /// <summary>Lets the AI use object actions, such as doors, on its way.</summary>
    [FieldOffset(0x8608)]
    [Source("constructor 1438DF0 makes it")]
    public CSObjActCtrl* ObjActCtrl;

    /// <summary>Is told by the AI world about changes that obstacles make to the navmesh.</summary>
    [FieldOffset(0x8610)]
    [Source("constructor 1438DF0 makes it and gives it to the AI world with 13F1BA0")]
    public CSNvmPhysicsListener* PhysicsListener;

    /// <summary>Looks for the navmeshes near the player.</summary>
    [FieldOffset(0x8618)]
    [Source("constructor 1438DF0 makes it; 143B550 copies its result")]
    public CSCollectNearNaviMeshParts* NearNavimeshCollector;

    /// <summary>Index in NavimeshPool that was given out last.</summary>
    [FieldOffset(0x8620)]
    [Source("constructor sets 3FFh; 143F110 goes on from it, wrapping at 1024")]
    public int LastPoolIndex;

    /// <summary>Debug: searches the test path. Null in the retail game.</summary>
    [FieldOffset(0x8628)]
    [Source("143C950 gives it TestPathStart and TestPathGoal in each update")]
    public nint TestRouteNavigator;

    /// <summary>Not named yet. Seen: passed as rcx to 576ED0; tested for 0.</summary>
    [FieldOffset(0x8638)]
    public ulong Unk_8638;

    /// <summary>Debug: start of the test path.</summary>
    [FieldOffset(0x8660)]
    [Source("143C950 gives it to TestRouteNavigator; 143C620 moves it with the world")]
    public Vector4 TestPathStart;

    /// <summary>Debug: goal of the test path.</summary>
    [FieldOffset(0x8670)]
    [Source("143C950 gives it to TestRouteNavigator; 143C620 moves it with the world")]
    public Vector4 TestPathGoal;

    [FieldOffset(0x8680)]
    public float Unk_8680;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSWorldNvmManager+8684).</summary>
    [FieldOffset(0x8684)]
    public float Unk_8684;

    [FieldOffset(0x8688)]
    public float Unk_8688;

    [FieldOffset(0x868C)]
    public float Unk_868C;

    [FieldOffset(0x86A0)]
    public float Unk_86A0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSWorldNvmManager+86A4).</summary>
    [FieldOffset(0x86A4)]
    public float Unk_86A4;

    [FieldOffset(0x86A8)]
    public float Unk_86A8;

    [FieldOffset(0x86AC)]
    public float Unk_86AC;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x86B0)]
    public ulong Unk_86B0;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; compared with CSWorldNvmManager+86C0.</summary>
    [FieldOffset(0x86B8)]
    public ulong Unk_86B8;

    /// <summary>Not named yet. Seen: compared with CSWorldNvmManager+86B8; passed as rcx to 5C3C6C1; set to 0.</summary>
    [FieldOffset(0x86C0)]
    public ulong Unk_86C0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x86D0)]
    public byte Unk_86D0;

    [FieldOffset(0x86DC)]
    public byte Unk_86DC;

    [FieldOffset(0x8700)]
    [Source("allocator of the std::set, filled by 143B550")]
    public nint NearNavimeshCopyAllocator;

    /// <summary>Head of the set of navmeshes near the player, a copy for drawing.</summary>
    [FieldOffset(0x8708)]
    [Source("143B550 copies the result of NearNavimeshCollector into it")]
    public nint NearNavimeshCopyHead;

    /// <summary>Number of entries in the copy.</summary>
    [FieldOffset(0x8710)]
    [Source("count of the std::set")]
    public long NearNavimeshCopyCount;

    /// <summary>Debug: whether the navmeshes near the player are copied for drawing.</summary>
    [FieldOffset(0x871C)]
    [Source("143B550 copies the set only when it is on")]
    public bool CopiesNearNavimeshes;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8723)]
    public byte Unk_8723;

    /// <summary>Debug: shows the names of the navmeshes.</summary>
    [FieldOffset(0x8724)]
    [Source("142BE50 then writes the number and name of each navmesh into the world")]
    public bool DrawNavimeshNames;

    [FieldOffset(0x8978)]
    [Source("allocator of the std::map searched by 143C150")]
    public nint UserEdgesAllocator;

    /// <summary>inferred: Head of the map from map name to the extra navmesh links that are added at runtime.</summary>
    [FieldOffset(0x8980)]
    [Source("143C150 looks up a map name in it and removes the entry; 143C620 moves every entry with the world")]
    public nint UserEdgesHead;

    /// <summary>Number of entries of the map.</summary>
    [FieldOffset(0x8988)]
    [Source("count of the std::map")]
    public long UserEdgeCount;

    /// <summary>Not named yet. Seen: passed as rcx to 1428350; tested for 0; set to 0.</summary>
    [FieldOffset(0x8990)]
    public ulong Unk_8990;

    /// <summary>Not named yet. Seen: passed as rcx to 1424760; passed as rcx to 1424740; tested for 0.</summary>
    [FieldOffset(0x8998)]
    public ulong Unk_8998;
}
