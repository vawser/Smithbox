using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSWireActionHitChangeModule. Collision with the object the grappling hook is aimed at</summary>
[GameClass("NS_SPRJ::CSWireActionHitChangeModule", Vtable = 0x2A90210, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSWireActionHitChangeModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Where the hook point is.</summary>
    [FieldOffset(0x10)]
    [Source("BEA500 stores the chosen hook point")]
    public Vector4 TargetPosition;

    /// <summary>What the character stood on when the hook point was chosen.</summary>
    [FieldOffset(0x20)]
    [Source("BEA500 stores ChrIns+1AD8 (Ground) in it")]
    public nint GroundHitObject;

    /// <summary>The object or map part that carries the hook point; null for none.</summary>
    [FieldOffset(0x28)]
    [Source("BEA500 stores the object or map part of the hook point; BEA5A0 changes the collision with it near the target")]
    public nint TargetHitObject;

    /// <summary>Distance to the hook point at which the collision changes, in metres.</summary>
    [FieldOffset(0x30)]
    [Source("BEA500; the game takes it from WireActionTargetMngImp")]
    public float Distance;

    /// <summary>Square of Distance.</summary>
    [FieldOffset(0x34)]
    [Source("BEA500 stores Distance times itself; BEA5A0 compares it")]
    public float DistanceSquared;

    /// <summary>Makes the distance count differently up and down.</summary>
    [FieldOffset(0x38)]
    [Source("BEA500 divides Distance by another distance; BEA5A0 multiplies the height with it")]
    public float HeightScale;

    /// <summary>The hook point it was set up for; -1 none.</summary>
    [FieldOffset(0x40)]
    [Source("BEA5A0 compares it with the target of WireActionTargetMngImp")]
    public ulong TargetHandle;
}
