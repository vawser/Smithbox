using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldNvmManagerImp. Its size isn't known: the struct ends at the last field found. Holds the navmeshes of the loaded maps and what the AI's path search needs around them.</summary>
[GameClass("CS::CSWorldNvmManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9C00)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x9690)]
    [Source("constructor argument, its counts size the three arrays below")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x9698)]
    [Source("constructor builds that many CSWorldAreaNvm")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries of 0x30 bytes, one for each legacy map area.</summary>
    [FieldOffset(0x96A0)]
    [Source("constructor builds CSWorldAreaNvm here")]
    public CSWorldAreaNvm* Areas;

    [FieldOffset(0x96A8)]
    [Source("constructor and destructor loops")]
    public int BlockCount;

    /// <summary>
    /// Array of BlockCount entries of 0xC0 bytes, one for each map block.<br/>
    /// Points to a CS::CSWorldBlockNvm<br/>
    /// </summary>
    [FieldOffset(0x96B0)]
    [Source("constructor builds 0xC0 byte entries here")]
    public nint Blocks;

    [FieldOffset(0x96B8)]
    [Source("constructor builds that many CSWorldGridAreaNvm")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x38 bytes, one for each open world area.</summary>
    [FieldOffset(0x96C0)]
    [Source("constructor builds CSWorldGridAreaNvm here")]
    public CSWorldGridAreaNvm* GridAreas;

    /// <summary>How many entries of the pointer list after it (areas first, then grid areas) are used.</summary>
    [FieldOffset(0x96C8)]
    [Source("constructor adds 1 for every area and grid area it lists at 96D0")]
    public int AllAreaCount;

    /// <summary>Pointers to all areas, the legacy ones first; AllAreaCount says how many are used.</summary>
    [FieldOffset(0x96D0)]
    [Source("constructor C39830 adds every area and grid area, C3CEC0 and C3D1B0 call each of them")]
    public fixed long AllAreas[34];

    /// <summary>Array of 512 navmesh instances of 0x860 bytes; no more can be loaded at once.</summary>
    [FieldOffset(0x97E0)]
    [Source("C41440 allocates 512 entries of 0x860 bytes, C412B0 takes the next free one")]
    public nint NavimeshPool;

    [FieldOffset(0x97E8)]
    [Source("constructor makes a CSObjActCtrl")]
    public CSObjActCtrl* ObjActCtrl;

    [FieldOffset(0x97F0)]
    [Source("constructor makes a CSNvmPhysicsListener and registers it with CSHkAiWorld")]
    public CSNvmPhysicsListener* PhysicsListener;

    [FieldOffset(0x97F8)]
    [Source("constructor makes a CSCollectNearNaviMeshParts")]
    public CSCollectNearNaviMeshParts* NearNavimeshCollector;

    /// <summary>Index of the navmesh instance that was handed out last, 0 to 511.</summary>
    [FieldOffset(0x9800)]
    [Source("C412B0 searches the pool from the entry after it")]
    public int LastPoolIndex;

    /// <summary>How many times longer a path through a huge enemy area counts for characters whose NpcThinkParam has no isNoAvoidHugeEnemy; 8 by default.</summary>
    [FieldOffset(0x9804)]
    [Source("2E1C70 multiplies the length of a face by it when the face has flag 40000 hex (huge enemy area) and the NpcThinkParam doesn't have isNoAvoidHugeEnemy")]
    public float HugeEnemyAreaCostMultiplier;

    /// <summary>How many times longer a path over lava counts for characters that enter it only for now; 8 by default.</summary>
    [FieldOffset(0x9808)]
    [Source("2E1C70 multiplies by it when the face has flag 1000 hex (lava) and the NpcThinkParam doesn't have enableNaviFlg_Lava")]
    public float LavaCostMultiplier;

    /// <summary>Weight of the estimated remaining distance in path searches; 1 by default.</summary>
    [FieldOffset(0x980C)]
    [Source("BF51A0 copies it to m_heuristicWeight of Havok's search parameters for each path search; 1 in the constructor")]
    public float PathHeuristicWeight;

    /// <summary>Debug path search between two chosen points, null in the released game.</summary>
    [FieldOffset(0x9810)]
    [Source("C3D1B0 searches a path with it from TestPathStart to TestPathGoal, C3CEC0 shifts it with the functions of CSRouteManager.RouteNavigator; only the constructor's null is ever stored")]
    public nint TestRouteNavigator;

    [FieldOffset(0x9818)]
    [Source("vtable of an embedded CS::CSWorldNvmManagerImp::CSRouteNavigatorInterfaceImpl, whose own fields aren't traced")]
    public nint TestNavigatorInterface;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x9820)]
    public ulong Unk_9820;

    /// <summary>Object with a list of positions that move with the world origin, null in the released game.</summary>
    [FieldOffset(0x9838)]
    [Source("C3CEC0 adds the shift to a position in each node of its list, C3A680 deletes it")]
    public nint ShiftedPointsList;

    [FieldOffset(0x9840)]
    [Source("C3D1B0 hands it to the search of TestRouteNavigator as its start, C3CEC0 shifts it")]
    public Vector4 TestPathStart;

    [FieldOffset(0x9850)]
    [Source("C3D1B0 hands it to the search of TestRouteNavigator as its goal, C3CEC0 shifts it")]
    public Vector4 TestPathGoal;

    [FieldOffset(0x9860)]
    public float Unk_9860;

    [FieldOffset(0x9864)]
    public float Unk_9864;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSWorldNvmManager&lt;CS::CSWorldNvmManagerImp&gt;+9868).</summary>
    [FieldOffset(0x9868)]
    public float Unk_9868;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSWorldNvmManager&lt;CS::CSWorldNvmManagerImp&gt;+986C).</summary>
    [FieldOffset(0x986C)]
    public float Unk_986C;

    [FieldOffset(0x9888)]
    public byte Unk_9888;

    [FieldOffset(0x98A0)]
    [Source("set allocator")]
    public nint NearNavimeshCopyAllocator;

    /// <summary>Head of the set that keeps a copy of the near navmesh parts, for debugging.</summary>
    [FieldOffset(0x98A8)]
    [Source("C3C3D0 copies the navmesh parts near the player here while CopiesNearNavimeshes is set")]
    public nint NearNavimeshCopyHead;

    [FieldOffset(0x98B0)]
    [Source("set size beside its head")]
    public long NearNavimeshCopyCount;

    /// <summary>Debug switch, off by default.</summary>
    [FieldOffset(0x98C4)]
    [Source("C3C3D0 fills NearNavimeshCopy only when it is set")]
    public bool CopiesNearNavimeshes;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x98CE)]
    public byte Unk_98CE;

    [FieldOffset(0x9B48)]
    [Source("map allocator")]
    public nint UserEdgesAllocator;

    /// <summary>Head of the map from name to navmesh link between two maps.</summary>
    [FieldOffset(0x9B50)]
    [Source("C3B800 adds a CSHkAiUserEdgeInterSections under the name of a path between two maps, C3CB50 takes it out")]
    public nint UserEdgesHead;

    [FieldOffset(0x9B58)]
    [Source("map size beside its head")]
    public long UserEdgeCount;

    /// <summary>Not named yet. Seen: passed as rcx to C2CCF0; tested for 0; set to 0.</summary>
    [FieldOffset(0x9B60)]
    public ulong Unk_9B60;

    /// <summary>Debug switch for the search of a point to retreat to, used by the goal LeaveTarget_DeerMary.</summary>
    [FieldOffset(0x9B68)]
    [Source("C3D3E0 stores its inputs and results in the members after it only when set")]
    public bool RecordsLeaveSearch;

    /// <summary>Whose search was recorded last.</summary>
    [FieldOffset(0x9B70)]
    [Source("C3D3E0 stores the handle of its character while RecordsLeaveSearch is set")]
    public long LeaveCharacterHandle;

    /// <summary>Start of the straight way back, away from the target.</summary>
    [FieldOffset(0x9B80)]
    [Source("C3D3E0 stores where its navmesh ray starts")]
    public Vector4 LeaveRayStart;

    /// <summary>How far the character can walk straight away from the target.</summary>
    [FieldOffset(0x9B90)]
    [Source("C3D3E0 stores where its navmesh ray was stopped; 8 metres or more is taken as the result")]
    public Vector4 LeaveRayEnd;

    /// <summary>Radius of the search around LeaveRayEnd, in metres.</summary>
    [FieldOffset(0x9BA0)]
    [Source("C3D3E0 sets the 6 metres within which it then collects navmesh faces")]
    public float LeaveSearchRadius;

    [FieldOffset(0x9BA8)]
    [Source("list allocator")]
    public nint LeaveBackPointsAllocator;

    /// <summary>Head of the list of tested points that lead further away from the target.</summary>
    [FieldOffset(0x9BB0)]
    [Source("C3D3E0 adds a face position that lies further along the way back")]
    public nint LeaveBackPointsHead;

    [FieldOffset(0x9BB8)]
    [Source("list size beside its head")]
    public long LeaveBackPointCount;

    /// <summary>The point chosen among them.</summary>
    [FieldOffset(0x9BC0)]
    [Source("C3D3E0 stores the best of LeaveBackPoints, which it returns first")]
    public Vector4 LeaveBackPoint;

    [FieldOffset(0x9BD0)]
    [Source("list allocator")]
    public nint LeaveOtherPointsAllocator;

    /// <summary>Head of the list of the other tested points.</summary>
    [FieldOffset(0x9BD8)]
    [Source("C3D3E0 adds the face positions that don't lie further along the way back")]
    public nint LeaveOtherPointsHead;

    [FieldOffset(0x9BE0)]
    [Source("list size beside its head")]
    public long LeaveOtherPointCount;

    /// <summary>The point chosen among them.</summary>
    [FieldOffset(0x9BF0)]
    [Source("C3D3E0 stores the best of LeaveOtherPoints, returned when there is no LeaveBackPoint")]
    public Vector4 LeaveOtherPoint;
}
