using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrDockingModule. Holding on to things: ledges, walls to hug, hook points and water</summary>
[GameClass("NS_SPRJ::CSChrDockingModule", Vtable = 0x2A7F160, Size = 0x8D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8D0)]
public unsafe struct CSChrDockingModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>What the character holds on to: -1 nothing, 0 a ledge from the air, 1 a wall, 2 a ledge from the ground, 3 a point of an object, 4 a swimming hit, 5 the start of a hook flight, 6 climbing up from a ledge.</summary>
    [FieldOffset(0x10)]
    [Source("debug text \"DockedTargetType\" (B7E720), names in the table 3B096A0")]
    public int DockedTargetType;

    /// <summary>Finds ledges to hang from.</summary>
    [FieldOffset(0x20)]
    [Source("constructor")]
    public CSChrDockingEdgeSelector Edge;

    /// <summary>Finds walls to hug.</summary>
    [FieldOffset(0x290)]
    [Source("constructor; the text \"CoverStartEdgeAngle\" (B89320)")]
    public CSChrDockingWallSelector Wall;

    /// <summary>Finds single points to hold on to.</summary>
    [FieldOffset(0x4F0)]
    [Source("vtable of an embedded NS_SPRJ::CSChrDockingPointSelector, whose own fields aren't traced")]
    public nint Point;

    /// <summary>Finds water to swim in.</summary>
    [FieldOffset(0x570)]
    [Source("vtable of an embedded NS_SPRJ::CSChrDockingSwimHitSelector, whose own fields aren't traced")]
    public nint SwimHit;

    /// <summary>Finds the point where a flight with the grappling hook begins.</summary>
    [FieldOffset(0x5F0)]
    [Source("vtable of an embedded NS_SPRJ::CSChrDockingWireMoveStartPointSelector, whose own fields aren't traced")]
    public nint WireMoveStart;

    /// <summary>Finds where the character can climb up from hanging.</summary>
    [FieldOffset(0x6D0)]
    [Source("constructor")]
    public CSChrDockingHangClimbPointSelector HangClimb;

    /// <summary>Something is in the way toward the start of the ledge or wall.</summary>
    [FieldOffset(0x84C)]
    [Source("HKS env 3051 HasObstacleAtDockingStart")]
    public bool HasObstacleAtStart;

    /// <summary>Something is in the way toward the end of the ledge or wall.</summary>
    [FieldOffset(0x84D)]
    [Source("HKS env 3052 HasObstacleAtDockingEnd")]
    public bool HasObstacleAtEnd;

    /// <summary>Hugging a wall was checked in this update.</summary>
    [FieldOffset(0x8A0)]
    [Source("HKS act 3026 CheckWallHugStart sets it (B7D810)")]
    public bool IsWallHugChecked;

    /// <summary>Hanging from a ledge from above was checked in this update.</summary>
    [FieldOffset(0x8A1)]
    [Source("HKS act 3027 CheckGroundHangStart sets it (B7D810)")]
    public bool IsGroundHangChecked;

    /// <summary>Hanging from a ledge in the air was checked in this update.</summary>
    [FieldOffset(0x8A2)]
    [Source("HKS act 3028 CheckAirHangStart sets it (B7D810)")]
    public bool IsAirHangChecked;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2F29C0.</summary>
    [FieldOffset(0x8A8)]
    public ulong Unk_8A8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x8B0)]
    public ulong Unk_8B0;
}
