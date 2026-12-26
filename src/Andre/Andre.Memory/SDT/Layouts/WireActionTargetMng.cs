using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WireActionTargetMngImp. Its size isn't known: the struct ends at the last field found. Picks the grappling hook point the player would use now and keeps the one a running hook move goes to</summary>
[GameClass("NS_SPRJ::WireActionTargetMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x159)]
public unsafe struct WireActionTargetMng
{
    /// <summary>Camera from which the points are judged</summary>
    [FieldOffset(0x0)]
    [Source("A70020 stores the character camera, A6F8A0 clears it")]
    public ChrCam* ChrCam;

    /// <summary>State of the picked point: 0 none, 1 the hook can be used on it, 2 found but out of reach</summary>
    [FieldOffset(0x8)]
    [Source("EFD8E0 stores 1 for a point inside the action distance and 2 for one that is only inside the find distance; EFACC0 gives a target for 1 only")]
    public byte TargetState;

    /// <summary>Place on the edge the hook would grab</summary>
    [FieldOffset(0x10)]
    [Source("EFD8E0 stores the place, EFACC0 returns it")]
    public Vector4 TargetPosition;

    /// <summary>Where on the edge the place lies, from 0 at its first end to 1 at the other</summary>
    [FieldOffset(0x20)]
    [Source("EFD8E0 stores the place's distance from the edge's first end divided by the edge's length and works TargetPosition out from it each update")]
    public float TargetEdgeRate;

    /// <summary>ID of the picked edge, or -1</summary>
    [FieldOffset(0x28)]
    [Source("EFD8E0 stores it, EF4830 finds the action edge with it; the fourth byte tells where the edge belongs to")]
    public ulong TargetEdgeId;

    /// <summary>Metres this edge may be farther away than others</summary>
    [FieldOffset(0x30)]
    [Source("WireVariationParam.extendWireActionDistance of the edge, from EEC5B0; EFD8E0 adds it to the largest action and find distances")]
    public float TargetExtraDistance;

    /// <summary>Direction the edge was picked with while locked on</summary>
    [FieldOffset(0x40)]
    [Source("EFD8E0 stores the stick's direction or the direction to the lock-on target it picked the edge with, 0 otherwise")]
    public Vector4 TargetSelectDirection;

    /// <summary>Place the running hook move goes to; follows TargetPosition while no hook move runs</summary>
    [FieldOffset(0x50)]
    [Source("EFAF40 copies +10 to it when the hook move starts, for HKS act 3018; EFAE70 returns it")]
    public Vector4 FixedPosition;

    /// <summary>TargetEdgeRate of the running hook move</summary>
    [FieldOffset(0x60)]
    [Source("EFAF40 copies +20 to it; EFD8E0 works FixedPosition out from it as the edge moves")]
    public float FixedEdgeRate;

    /// <summary>ID of the edge the running hook move goes to, or -1</summary>
    [FieldOffset(0x68)]
    [Source("EFAF40 copies +28 to it, EFAE90 finds the edge's WireVariationParam with it")]
    public ulong FixedEdgeId;

    /// <summary>TargetExtraDistance of the running hook move</summary>
    [FieldOffset(0x70)]
    [Source("EFAF40 copies +30 to it")]
    public float FixedExtraDistance;

    /// <summary>TargetSelectDirection of the running hook move</summary>
    [FieldOffset(0x80)]
    [Source("EFAF40 copies +40 to it")]
    public Vector4 FixedSelectDirection;

    /// <summary>ID of the edge the player is on the way to, or -1 when no hook move runs</summary>
    [FieldOffset(0x90)]
    [Source("EFAF40 stores the edge's ID when the hook move starts, EFD8E0 stores -1 once it is over; EFD8E0 doesn't pick this edge again and 8B5FD0 marks it")]
    public ulong ActiveEdgeId;

    /// <summary>The picked point is kept as long as it stays inside the soft-lock ranges</summary>
    [FieldOffset(0x98)]
    [Source("debug menu EFCCC0 labels it whether the target is soft-locked; EFD8E0 sets it with a new edge")]
    public bool IsSoftLocked;

    /// <summary>Largest distance, in metres, from which the hook can be used</summary>
    [FieldOffset(0x9C)]
    [Source("EFAF80 copies WirePointSearchParamMng.ActionDistanceFar each update")]
    public float ActionDistanceFar;

    /// <summary>Smallest distance, in metres, from which the hook can be used</summary>
    [FieldOffset(0xA0)]
    [Source("EFAF80 copies WirePointSearchParamMng.ActionDistanceNear")]
    public float ActionDistanceNear;

    /// <summary>Largest distance, in metres, from which a point is found and marked</summary>
    [FieldOffset(0xA4)]
    [Source("EFAF80 copies WirePointSearchParamMng.FindDistanceFar; 8B58E0 shows the markers inside it")]
    public float FindDistanceFar;

    /// <summary>Height above the view's centre in which points are considered, in metres at FilterDistance</summary>
    [FieldOffset(0xA8)]
    [Source("EFAF80 copies WirePointSearchParamMng.FilterHeightUpper; EFBC60 tests it")]
    public float FilterHeightUpper;

    /// <summary>Height below the view's centre in which points are considered, in metres at FilterDistance</summary>
    [FieldOffset(0xAC)]
    [Source("EFAF80 copies WirePointSearchParamMng.FilterHeightLower; EFBC60 tests it")]
    public float FilterHeightLower;

    /// <summary>Distance left and right of the view's centre in which points are considered, in metres at FilterDistance; half of the whole width</summary>
    [FieldOffset(0xB0)]
    [Source("EFAF80 copies WirePointSearchParamMng.FilterWidth; EFBC60 tests it to each side")]
    public float FilterWidth;

    /// <summary>Distance, in metres, at which the filter ranges are measured; default 15</summary>
    [FieldOffset(0xB4)]
    [Source("debug menu EFCCC0 labels it the view filter distance; constructor sets 15")]
    public float FilterDistance;

    /// <summary>Degrees around the left stick's direction in which an edge is picked while locked on; default 45</summary>
    [FieldOffset(0xB8)]
    [Source("debug menu EFCCC0: leftStickEdgeSelect selectAngle; EFD8E0 uses it while locked on")]
    public float StickSelectAngle;

    /// <summary>The same angle when the stick is not moved and the lock-on target's direction is used; default 180</summary>
    [FieldOffset(0xBC)]
    [Source("debug menu EFCCC0: leftStickEdgeSelect selectAngle neutral")]
    public float NeutralSelectAngle;

    /// <summary>Degrees the stick may turn away before a picked edge is let go of while locked on; default 45</summary>
    [FieldOffset(0xC0)]
    [Source("debug menu EFCCC0: leftStickEdgeSelect holdAngle, the angle that ends the soft lock while locked on")]
    public float StickHoldAngle;

    /// <summary>A hook move is running and another one may follow it; only edges that fit ConsecutiveMinDistance and the three angles are picked then</summary>
    [FieldOffset(0xC4)]
    [Source("EFD8E0 sets it from bit 22 of the player's action flags and clears it when bit 21, set by HKS act 3018, is off, when EFD720 is true or when ConsecutiveTimer ran out")]
    public bool IsConsecutiveWire;

    /// <summary>Seconds left until IsConsecutiveWire is turned off; 0 while the countdown hasn't begun</summary>
    [FieldOffset(0xC8)]
    [Source("debug menu EFCCC0: ConsecutiveWire extraTimer; EFD8E0 counts it down")]
    public float ConsecutiveTimer;

    /// <summary>Seconds IsConsecutiveWire stays on once its countdown has begun; default 0.5</summary>
    [FieldOffset(0xCC)]
    [Source("debug menu EFCCC0: ConsecutiveWire extraTime, there called the extension time of the filtering; EFD8E0 starts +C8 with it")]
    public float ConsecutiveExtraTime;

    /// <summary>Smallest distance, in metres, between the place the running hook move goes to and the next edge; default 5</summary>
    [FieldOffset(0xD0)]
    [Source("debug menu EFCCC0: ConsecutiveWire minDist; EFD8E0 measures from the place BB1270 gives")]
    public float ConsecutiveMinDistance;

    /// <summary>Largest angle to the side, in degrees, between the running hook move's direction and the way to the next edge; default 75</summary>
    [FieldOffset(0xD4)]
    [Source("debug menu EFCCC0: ConsecutiveWire angleY; EFD8E0")]
    public float ConsecutiveAngleY;

    /// <summary>Largest angle upwards, in degrees, from the place the running hook move goes to to the next edge; default 90</summary>
    [FieldOffset(0xD8)]
    [Source("debug menu EFCCC0: ConsecutiveWire angleUp; EFD8E0")]
    public float ConsecutiveAngleUp;

    /// <summary>Largest angle downwards, in degrees, from the place the running hook move goes to to the next edge; default 75</summary>
    [FieldOffset(0xDC)]
    [Source("debug menu EFCCC0: ConsecutiveWire angleDown; EFD8E0")]
    public float ConsecutiveAngleDown;

    /// <summary>Seconds left in which the picked point is kept though it left the ranges</summary>
    [FieldOffset(0xE0)]
    [Source("debug menu EFCCC0, timer for the longer soft lock; EFD8E0 counts it down")]
    public float SoftLockExtraTimer;

    /// <summary>Seconds a usable point is kept after it left the filter ranges, while the player's action asks for grappling points first; default 0.5, 0 turns it off</summary>
    [FieldOffset(0xE4)]
    [Source("debug menu EFCCC0, longer soft lock in seconds with 0 for off; EFD8E0 starts +E0 with it only while the action flag of HKS act 3035 is on and the player isn't locked on")]
    public float SoftLockExtraTime;

    /// <summary>The search for points is stopped</summary>
    [FieldOffset(0xE8)]
    [Source("EFAF80 skips the search EFD8E0 when it is set")]
    public bool IsPaused;

    /// <summary>Updates the target every frame</summary>
    [FieldOffset(0xF0)]
    [Source("constructor EF94E0 gives it EFAF80")]
    public WireActionTargetUpdateTask UpdateTask;

    /// <summary>Debug: menu of the hook's settings</summary>
    [FieldOffset(0x120)]
    [Source("EFCCC0 creates it, EFCC40 frees it")]
    public nint DebugMenu;

    /// <summary>Debug: draws the edges that were considered and the rays that check them</summary>
    [FieldOffset(0x128)]
    [Source("debug menu EFCCC0, item for the nearest edge candidates and the check rays in red")]
    public bool DebugDrawCandidates;

    /// <summary>Debug: how many candidates are drawn; default 30</summary>
    [FieldOffset(0x12C)]
    [Source("debug menu EFCCC0, number of candidates to show; constructor sets 30")]
    public int DebugCandidateCount;

    /// <summary>Degrees upwards at which the rays that check a point run, from the game property RaycastElevationDeg</summary>
    [FieldOffset(0x130)]
    [Source("debug menu EFCCC0; constructor reads the game property Game.Player.WireAction.RaycastElevationDeg")]
    public float RaycastElevation;

    /// <summary>Only points inside the filter ranges are considered, except when an edge is picked by direction while locked on</summary>
    [FieldOffset(0x134)]
    [Source("debug menu EFCCC0, item for the view filter; EF9880 tests it; on by default")]
    public bool UseViewFilter;

    /// <summary>Debug: draws the borders of the filter ranges</summary>
    [FieldOffset(0x135)]
    [Source("debug menu EFCCC0; EFAF80 calls EFCA60 when it is set")]
    public bool DebugDrawViewFilter;

    /// <summary>The picked point is kept until it leaves the soft-lock ranges</summary>
    [FieldOffset(0x136)]
    [Source("debug menu EFCCC0, item for the target soft lock; EFD8E0 keeps the picked point only when it is set; on by default")]
    public bool UseSoftLock;

    /// <summary>Debug: draws the borders of the soft-lock ranges</summary>
    [FieldOffset(0x137)]
    [Source("debug menu EFCCC0; EFAF80 calls EFCAD0 when it is set")]
    public bool DebugDrawSoftLock;

    /// <summary>Another point is looked for when the kept one gets out of reach; the old one stays when none is found</summary>
    [FieldOffset(0x138)]
    [Source("debug menu EFCCC0, item for searching again when the soft-locked target leaves the action range; EFD8E0 tests it only with the action flag of HKS act 3035 and without lock-on; on by default")]
    public bool SearchAgainOutOfReach;

    /// <summary>Debug: draws the picked point</summary>
    [FieldOffset(0x139)]
    [Source("debug menu EFCCC0; EFAF80 calls EFD4B0 when it is set")]
    public bool DebugDrawTarget;

    /// <summary>Debug: draws the area in which the player's collision changes for the hook move</summary>
    [FieldOffset(0x13A)]
    [Source("debug menu EFCCC0: Show Hit Change Area; A4CA70 tests it")]
    public bool DebugDrawHitChangeArea;

    /// <summary>Horizontal distance, in metres, from the edge at which the player's collision changes, from the game property HitChangeDistance_XZ</summary>
    [FieldOffset(0x13C)]
    [Source("debug menu EFCCC0; constructor reads the game property Game.Player.WireAction.HitChangeDistance_XZ")]
    public float HitChangeDistanceXZ;

    /// <summary>Vertical distance, in metres, from the edge at which the player's collision changes, from the game property HitChangeDistance_Y</summary>
    [FieldOffset(0x140)]
    [Source("debug menu EFCCC0; constructor reads the game property Game.Player.WireAction.HitChangeDistance_Y")]
    public float HitChangeDistanceY;

    /// <summary>Debug: draws the grid cells that are searched for edges</summary>
    [FieldOffset(0x144)]
    [Source("debug menu EFCCC0, item for the grid of the nearest point search; EFAF80 tests it")]
    public bool DebugDrawSearchGrid;

    /// <summary>Half angle, in degrees, of the cone behind the player, as the camera looks, in which edges are left out when not locked on; default 105, so an edge must lie within 75 degrees of the camera's direction</summary>
    [FieldOffset(0x148)]
    [Source("debug menu EFCCC0, filter angle behind the player; EEDA30 and EFD8E0 reject the edge when the angle between the way from the edge to the player and the camera's direction (EFB2C0), both without height, is smaller")]
    public float BehindFilterAngle;

    /// <summary>The same half angle while locked on; default 45, so an edge must lie within 135 degrees of the camera's direction</summary>
    [FieldOffset(0x14C)]
    [Source("debug menu EFCCC0, the same angle while locked on; EEDA30 and EFD8E0 compare it like +148")]
    public float BehindFilterAngleLocked;

    /// <summary>Debug: draws the angles of WireVariationParam in which each edge can be used</summary>
    [FieldOffset(0x150)]
    [Source("debug menu EFCCC0, group for the recognition range; EEDA30 tests it")]
    public bool DebugDrawRecognition;

    /// <summary>Debug: size of that drawing, in metres; default 1</summary>
    [FieldOffset(0x154)]
    [Source("debug menu EFCCC0; EEDA30 draws with it; constructor sets 1")]
    public float DebugRecognitionRadius;

    /// <summary>Debug: turns that drawing</summary>
    [FieldOffset(0x158)]
    [Source("debug menu EFCCC0, item for turning the drawing; EEDA30 tests it")]
    public bool DebugRotateRecognition;
}
