using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRouteNavigator. Searches one path on the navmesh and follows it.</summary>
[GameClass("NS_SPRJ::SprjRouteNavigator", Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct SprjRouteNavigator
{
    /// <summary>Who the path is for.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 5BDB60 stores its argument")]
    public nint Interface;

    /// <summary>Where the character is on the path.</summary>
    [FieldOffset(0x10)]
    [Source("5C0960 stores the start of the search, 5BF1A0 stores the position of the character each time; 5BCD70 draws the path from it")]
    public Vector4 CurrentPosition;

    [FieldOffset(0x20)]
    [Source("5C0960 stores the start of the search, 5BF580 begins the direct way with it")]
    public Vector4 SearchStart;

    [FieldOffset(0x30)]
    [Source("5C0D00 stores the goal of the search, 5BF580 compares the end of the path with it")]
    public Vector4 SearchGoal;

    /// <summary>The real goal while HasGraphPath is on; SearchGoal is then a point on the way.</summary>
    [FieldOffset(0x40)]
    [Source("5C0960 stores the goal here when the search has to be split, 5BFD50 searches again to it when the first part is done")]
    public Vector4 FinalGoal;

    /// <summary>Path request that is worked on, 0 for none.</summary>
    [FieldOffset(0x50)]
    [Source("5C0D00 stores the number of the path request, 5BF580 asks for its result with it")]
    public uint RequestId;

    /// <summary>The path that was found.</summary>
    [FieldOffset(0x58)]
    [Source("5BF580 gives it to 1039F30 to fill")]
    public NavigatorPath Path;

    /// <summary>0 none, 1 searching, 2 path found, 3 failed, 4 went straight instead, 5 path stops too far from the goal, 6 path stops within 2 metres of the goal.</summary>
    [FieldOffset(0x90)]
    [Source("5BF580 stores it; 5BA2D0 and 5BC180 take 2 and 4 to 6 as found")]
    public int PathResult;

    /// <summary>Rough way to a goal that is far away. Nothing was found that turns the switch on.</summary>
    [FieldOffset(0x98)]
    [Source("5C0960 fills it with FDA350, only while the switch 3D543E1 is on and the goal is over 40 metres away")]
    public NavigatorPath GraphPath;

    /// <summary>The path leads only to a point on the way.</summary>
    [FieldOffset(0xD0)]
    [Source("5C0960 sets it when SearchGoal is a point of GraphPath, 5BFD50 then goes on to FinalGoal")]
    public bool HasGraphPath;

    [FieldOffset(0xE4)]
    [Source("constructor 5BDB60 sets 0.5, 5BF0C0 stores the radius argument in it and in Radius")]
    public float DefaultRadius;

    [FieldOffset(0xE8)]
    [Source("5BF0C0 stores the height argument in it and in Height")]
    public float DefaultHeight;

    [FieldOffset(0xF8)]
    [Source("5BEA60 stores its argument")]
    public StandingNavimeshFace* StandingFace;

    /// <summary>Point to walk to next.</summary>
    [FieldOffset(0x100)]
    [Source("5BF1A0 stores the point that 5BFD50 found; 5BE830 returns it to SprjRouteManager.NextPoint")]
    public Vector4 NextPoint;

    [FieldOffset(0x110)]
    [Source("5BF1A0 stores the first point that is left in Path; cleared with the path")]
    public Vector4 FirstPathPoint;

    /// <summary>0 no path, 1 the search failed or no point is left, 2 at the end or the path was dropped, 3 walking to NextPoint or still waiting for the search.</summary>
    [FieldOffset(0x120)]
    [Source("5BF1A0 sets it from the state of the search and the result of 5BFD50, 5BBE40 acts on it")]
    public int MoveState;

    /// <summary>Called by Havok while the path is followed.</summary>
    [FieldOffset(0x1E0)]
    [Source("constructor 5BDB60 writes its vtable")]
    public CSHkAiPathFollowingBehaviorInterfaceImpl PathFollowing;

    /// <summary>The Havok AI character that follows the path.</summary>
    [FieldOffset(0x1F0)]
    [Source("constructor 5BDB60 makes it")]
    public SprjHkAiCharacter* HavokCharacter;

    /// <summary>Which set of path following values is used.</summary>
    [FieldOffset(0x1F8)]
    [Source("5C1070 picks a row of seven movement values with it and gives them to HavokCharacter")]
    public int FollowSettingIndex;

    /// <summary>Radius of the character on the navmesh.</summary>
    [FieldOffset(0x1FC)]
    [Source("5BF0C0 stores it, 5BEFA0 passes it to the search, 5C0960 gives it to HavokCharacter")]
    public float Radius;

    /// <summary>Height of the character.</summary>
    [FieldOffset(0x200)]
    [Source("5BF0C0 stores it from the size of the character that 6013A0 asks for, 5C0960 gives it to HavokCharacter as the top of its sensor box")]
    public float Height;

    /// <summary>Distance to a point of the path that counts as reached.</summary>
    [FieldOffset(0x204)]
    [Source("debug menu text 到達したと見なす距離; 5BF0C0 stores three times the radius plus an argument")]
    public float ArriveDistance;

    /// <summary>Overrides how many steps a path search may take; 0 leaves it alone.</summary>
    [FieldOffset(0x20C)]
    [Source("debug menu text 強制上書きイテレーション回数")]
    public int ForcedIterations;

    /// <summary>Overrides how far a path search may go; 0 leaves it alone.</summary>
    [FieldOffset(0x210)]
    [Source("debug menu text 強制上書きパス検索距離")]
    public float ForcedSearchDistance;

    [FieldOffset(0x214)]
    [Source("debug menu text Draw Path Finding Result; first value from the game property AI.IsDbgDrawPathFindingResult")]
    public bool DrawsPath;

    [FieldOffset(0x215)]
    [Source("debug menu text Draw Path Finding Result Idx")]
    public bool DrawsPathIndices;

    /// <summary>Draw the box in which Havok looks for obstacles.</summary>
    [FieldOffset(0x216)]
    [Source("debug menu text Draw Sensor AABB")]
    public bool DrawsSensorArea;

    /// <summary>This one only searches paths and moves nobody.</summary>
    [FieldOffset(0x217)]
    [Source("1038F50 sets it for the navigator of the debug menu; 5BE2A0 and 5C0960 leave out the path following then")]
    public bool IsTestNavigator;

    /// <summary>Radius the current path was searched with.</summary>
    [FieldOffset(0x244)]
    [Source("5C0D00 stores half the width of the search request, 5BE2A0 draws the path with it")]
    public float PathRadius;
}
