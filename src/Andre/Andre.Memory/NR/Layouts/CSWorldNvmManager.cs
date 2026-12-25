using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldNvmManagerImp. Its size isn't known: the struct ends at the last field found. Holds the navmeshes of the loaded maps and what the AI's path search needs around them.</summary>
[GameClass("CS::CSWorldNvmManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7350)]
public unsafe struct CSWorldNvmManager
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rcx to 10C6A5.</summary>
    [FieldOffset(0x6DF0)]
    public ulong Unk_6DF0;

    [FieldOffset(0x6DF8)]
    [Source("constructor builds that many CSWorldAreaNvm")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries of 0x30 bytes, one for each legacy map area.</summary>
    [FieldOffset(0x6E00)]
    [Source("constructor builds CSWorldAreaNvm here")]
    public CSWorldAreaNvm* Areas;

    [FieldOffset(0x6E08)]
    [Source("constructor and destructor loops")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries of 0xD0 bytes, one for each map block.</summary>
    [FieldOffset(0x6E10)]
    [Source("constructor builds 0xD0 byte entries here")]
    public nint Blocks;

    [FieldOffset(0x6E18)]
    [Source("constructor builds that many CSWorldGridAreaNvm")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x38 bytes, one for each open world area.</summary>
    [FieldOffset(0x6E20)]
    [Source("constructor builds CSWorldGridAreaNvm here")]
    public CSWorldGridAreaNvm* GridAreas;

    /// <summary>How many entries of the pointer list after it (areas first, then grid areas) are used.</summary>
    [FieldOffset(0x6E28)]
    [Source("constructor adds 1 for every area and grid area it lists at 6E30")]
    public int AllAreaCount;

    /// <summary>Pointers to all areas, the legacy ones first; AllAreaCount says how many are used.</summary>
    [FieldOffset(0x6E30)]
    [Source("D73660 searches the AllAreaCount pointers for an area number, D74010 updates each of them")]
    public fixed long AllAreas[30];

    /// <summary>The open world area whose navmeshes are in use, null for none.</summary>
    [FieldOffset(0x6F20)]
    [Source("D73F70 stores the area it readies when its number is 60 to 88, D742C0 clears it when the area goes")]
    public nint OpenWorldArea;

    /// <summary>Array of 512 navmesh instances of 0x860 bytes; no more can be loaded at once.</summary>
    [FieldOffset(0x6F28)]
    [Source("same use as in ER, function D79530")]
    public nint NavimeshPool;

    /// <summary>Points to a CS::CSObjActCtrl</summary>
    [FieldOffset(0x6F30)]
    [Source("constructor makes a CSObjActCtrl")]
    public nint ObjActCtrl;

    /// <summary>Points to a CS::CSNvmPhysicsListener</summary>
    [FieldOffset(0x6F38)]
    [Source("constructor makes a CSNvmPhysicsListener and registers it with CSHkAiWorld")]
    public nint PhysicsListener;

    /// <summary>Index of the navmesh instance that was handed out last, 0 to 511.</summary>
    [FieldOffset(0x6F40)]
    [Source("D79530 searches the pool from the entry after it")]
    public int LastPoolIndex;

    /// <summary>How many times longer a path through a huge enemy area counts for characters whose NpcThinkParam has no isNoAvoidHugeEnemy; 8 by default.</summary>
    [FieldOffset(0x6F44)]
    [Source("28F300 multiplies the length of a face by it when the face has flag 40000 hex (huge enemy area) and the NpcThinkParam doesn't have isNoAvoidHugeEnemy")]
    public float HugeEnemyAreaCostMultiplier;

    /// <summary>How many times longer a path over lava counts for characters that enter it only for now; 8 by default.</summary>
    [FieldOffset(0x6F48)]
    [Source("28F300 multiplies by it when the face has flag 1000 hex (lava) and the NpcThinkParam doesn't have enableNaviFlg_Lava")]
    public float LavaCostMultiplier;

    /// <summary>Weight of the estimated remaining distance in path searches; 1 by default.</summary>
    [FieldOffset(0x6F4C)]
    [Source("D34CA0 copies it to m_heuristicWeight of Havok's search parameters for each path search; 1 in the constructor")]
    public float PathHeuristicWeight;

    /// <summary>Not named yet. Seen: passed as rcx to B0BCD2.</summary>
    [FieldOffset(0x6F60)]
    public ulong Unk_6F60;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); passed as rcx to F61390.</summary>
    [FieldOffset(0x6F70)]
    public ulong Unk_6F70;

    [FieldOffset(0x6FC8)]
    public byte Unk_6FC8;

    [FieldOffset(0x7034)]
    public uint Unk_7034;

    [FieldOffset(0x7288)]
    [Source("map allocator, D73A90 frees with it")]
    public nint UserEdgesAllocator;

    /// <summary>Head of the map from name to navmesh link between two maps.</summary>
    [FieldOffset(0x7290)]
    [Source("D72370 looks the name of a link between two maps up here before it adds one, D73A90 takes it out")]
    public nint UserEdgesHead;

    [FieldOffset(0x7298)]
    [Source("map size beside its head")]
    public long UserEdgeCount;

    /// <summary>Not named yet. Seen: passed as rcx to D62B80; tested for 0; set to 0.</summary>
    [FieldOffset(0x72A0)]
    public ulong Unk_72A0;

    /// <summary>Debug switch for the search of a point to retreat to.</summary>
    [FieldOffset(0x72A8)]
    [Source("D744E0 stores its inputs and results in the members after it only when set")]
    public bool RecordsLeaveSearch;

    /// <summary>Whose search was recorded last.</summary>
    [FieldOffset(0x72B0)]
    [Source("D744E0 stores the handle of its character while RecordsLeaveSearch is set")]
    public long LeaveCharacterHandle;

    /// <summary>Start of the straight way back, away from the target.</summary>
    [FieldOffset(0x72C0)]
    [Source("D744E0 stores where its navmesh ray starts")]
    public Vector4 LeaveRayStart;

    /// <summary>How far the character can walk straight away from the target.</summary>
    [FieldOffset(0x72D0)]
    [Source("D744E0 stores where its navmesh ray was stopped; 8 metres or more is taken as the result")]
    public Vector4 LeaveRayEnd;

    /// <summary>Radius of the search around LeaveRayEnd, in metres.</summary>
    [FieldOffset(0x72E0)]
    [Source("D744E0 sets it to 6")]
    public float LeaveSearchRadius;

    [FieldOffset(0x72E8)]
    [Source("list allocator")]
    public nint LeaveBackPointsAllocator;

    /// <summary>Head of the list of tested points that lead further away from the target.</summary>
    [FieldOffset(0x72F0)]
    [Source("D744E0 adds a face position that lies further along the way back")]
    public nint LeaveBackPointsHead;

    [FieldOffset(0x72F8)]
    [Source("list size beside its head")]
    public long LeaveBackPointCount;

    /// <summary>The point chosen among them.</summary>
    [FieldOffset(0x7300)]
    [Source("D744E0 stores the best of LeaveBackPoints")]
    public Vector4 LeaveBackPoint;

    [FieldOffset(0x7310)]
    [Source("list allocator")]
    public nint LeaveOtherPointsAllocator;

    /// <summary>Head of the list of the other tested points.</summary>
    [FieldOffset(0x7318)]
    [Source("D744E0 adds the face positions that don't lie further along the way back")]
    public nint LeaveOtherPointsHead;

    [FieldOffset(0x7320)]
    [Source("list size beside its head")]
    public long LeaveOtherPointCount;

    /// <summary>The point chosen among them.</summary>
    [FieldOffset(0x7330)]
    [Source("D744E0 stores the best of LeaveOtherPoints, returned when there is no LeaveBackPoint")]
    public Vector4 LeaveOtherPoint;

    /// <summary>Not named yet. Seen: passed as rcx to 29DBC0; passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0x7340)]
    public ulong Unk_7340;

    /// <summary>Not named yet. Seen: passed as rcx to 298150; passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0x7348)]
    public ulong Unk_7348;
}
