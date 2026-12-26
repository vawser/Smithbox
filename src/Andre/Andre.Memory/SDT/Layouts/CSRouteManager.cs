using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRouteManager. Finds paths for one AI and follows them.</summary>
[GameClass("NS_SPRJ::SprjRouteManager", Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSRouteManager
{
    /// <summary>Point to walk to next.</summary>
    [FieldOffset(0x0)]
    [Source("608990 copies it to SprjAiThink.MoveTargetPosition")]
    public Vector4 NextPoint;

    [FieldOffset(0x10)]
    [Source("5BC180 stores the goal of the path it starts")]
    public Vector4 Goal;

    /// <summary>Number of the target to walk to, one of the TARGET and POINT numbers of the scripts; -2 for none.</summary>
    [FieldOffset(0x28)]
    [Source("AI Lua FollowPath (608730) passes its target number on; 5BAED0 and 5BA2A0 test it for -2, 601540 compares it with SprjAiThink.TurnTarget")]
    public int DestinationTarget;

    /// <summary>-1 while there is no result.</summary>
    [FieldOffset(0x90)]
    [Source("AI Lua GetPathResult")]
    public int PathResult;

    /// <summary>The navmesh face the character stands on.</summary>
    [FieldOffset(0x98)]
    [Source("constructor 5B9DB0 stores its argument; menu text Cur Ride Nvm Parts")]
    public StandingNavimeshFace* StandingFace;

    /// <summary>Notices when the character does not get ahead for 1 second.</summary>
    [FieldOffset(0xB0)]
    [Source("constructor 5B9DB0 builds it with 5B8610, 5BB6B0 updates it with 5B8C00, 5BA2A0 reports it")]
    public RouteStuckCheck StuckCheck;

    /// <summary>Notices when the character does not get ahead for 3 seconds.</summary>
    [FieldOffset(0xD0)]
    [Source("constructor 5B9DB0 builds it with 5B8610, 5BB6B0 updates it with 5B8C00, 5BA2A0 reports it")]
    public RouteStuckCheck LongStuckCheck;

    [FieldOffset(0xF0)]
    [Source("constructor 5B9DB0")]
    public CSAiThink* AiThink;

    [FieldOffset(0xF9)]
    [Source("AI Lua LastPathFindingIsFailed returns it, 5BC180 sets it when the search failed")]
    public bool HasPathFailed;

    /// <summary>Walk straight to the goal when no path is found.</summary>
    [FieldOffset(0xFB)]
    [Source("debug menu text Is enable direct move if fail path find")]
    public bool MovesStraightOnFailure;

    [FieldOffset(0xFC)]
    [Source("608990 stores the opposite of SprjAiThink.IsOnLadder")]
    public bool IsOffLadder;

    /// <summary>Nothing was found that sets it.</summary>
    [FieldOffset(0xFD)]
    [Source("608990 hands it to AiInterruptSources.IsStraightByPath each frame, 5BBE40 clears it")]
    public bool IsStraightByPath;

    /// <summary>Use path finding.</summary>
    [FieldOffset(0xFE)]
    [Source("AI Lua SetEnableUsePath")]
    public bool IsPathEnabled;

    /// <summary>How often the character had to search again because it left the path.</summary>
    [FieldOffset(0x100)]
    [Source("5BB6B0 raises it, 60C460 raises interrupt 57 when it reaches OffPathRepathLimit")]
    public int OffPathRepathCount;

    /// <summary>Seconds until the count is forgotten.</summary>
    [FieldOffset(0x104)]
    [Source("5BB6B0 counts it down and then clears OffPathRepathCount")]
    public float OffPathRepathTimer;

    [FieldOffset(0x108)]
    [Source("constructor 5B9DB0")]
    public CSRouteNavigatorInterfaceImpl NavigatorInterface;

    /// <summary>Follows the path that was found.</summary>
    [FieldOffset(0x120)]
    [Source("constructor 5B9DB0")]
    public SprjRouteNavigator* RouteNavigator;

    /// <summary>Tests whether a path exists without moving the character.</summary>
    [FieldOffset(0x128)]
    [Source("constructor 5B9DB0; 5BA2D0 (CheckDoesExistPath) searches with it")]
    public SprjRouteNavigator* CheckNavigator;

    [FieldOffset(0x130)]
    [Source("debug menu text ナビメッシュテスト位置表示")]
    public bool DrawsTestPosition;

    /// <summary>Seconds that OffPathRepathCount is kept.</summary>
    [FieldOffset(0x150)]
    [Source("debug menu text パスから外れてリパスした回数を保持する時間; 0.5")]
    public float OffPathRepathTime;

    /// <summary>Searches after leaving the path until the script gets an interrupt.</summary>
    [FieldOffset(0x154)]
    [Source("debug menu text パスから外れてリパスし続けている割り込み発生しきい値; 2")]
    public int OffPathRepathLimit;
}
