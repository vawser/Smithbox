using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MenuMan points to at 0x1200. It has no vtable, so the game doesn't tell its name. Mark on a point the grappling hook can reach</summary>
[GameClass("NS_SPRJ::MenuMan+1200", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GrappleMarker
{
    /// <summary>Position of the grapple point</summary>
    [FieldOffset(0x0)]
    [Source("8B5BE0 and 8B58E0 copy the position of the wire action target")]
    public Vector4 Position;

    /// <summary>Screen X of the mark</summary>
    [FieldOffset(0x10)]
    [Source("result of the projection C69B30 in 8B5BE0 and 8B58E0")]
    public float ScreenX;

    /// <summary>Screen Y of the mark</summary>
    [FieldOffset(0x14)]
    [Source("result of the projection C69B30 in 8B5BE0 and 8B58E0")]
    public float ScreenY;

    /// <summary>ID of the ledge the grapple point belongs to; not used while swinging</summary>
    [FieldOffset(0x18)]
    [Source("ID given to ActionEdgeMngImp (EF4830) in 8B5BE0; -1 for none")]
    public ulong EdgeId;

    /// <summary>True when there is a mark to show</summary>
    [FieldOffset(0x20)]
    [Source("cleared in 8B5BE0 and 8B58E0 when there is no target or it is behind the camera")]
    public bool IsShown;

    /// <summary>How near the point is: 1 near, 0 at the far limit</summary>
    [FieldOffset(0x28)]
    [Source("1 up to the distance at A0 of WireActionTargetMngImp, falling to 0 at the distance at A4 (8B5BE0, 8B58E0)")]
    public float Nearness;
}
