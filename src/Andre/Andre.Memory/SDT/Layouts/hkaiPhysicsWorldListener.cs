using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hkaiPhysicsWorldListener. Its size isn't known: the struct ends at the last field found. Turns the bodies of the physics world into obstacles for the navmesh</summary>
[GameClass("hkaiPhysicsWorldListener", Vtable = 0x2DC2DC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct hkaiPhysicsWorldListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsBridgeBase Base;

    /// <summary>Bits of the body types that make no obstacle</summary>
    [FieldOffset(0x38)]
    [Source("19CFF80 and 19CFF50 refuse a body whose type bit is in it")]
    public byte IgnoredBodyTypes;

    /// <summary>Not named yet. Seen: returned by 19CFFB0 virtual hkaiPhysicsWorldListener[38].</summary>
    [FieldOffset(0x39)]
    public byte Unk_39;

    /// <summary>Offset from physics to navigation positions</summary>
    [FieldOffset(0x40)]
    [Source("19D2860, 19D25F0 and 19CF830 add it to the position of a body")]
    public Vector4 PhysicsOffset;

    /// <summary>
    /// Physics world whose bodies are followed<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x50)]
    [Source("constructor 19CFB00 stores it")]
    public nint PhysicsWorld;

    /// <summary>Map from body ID to its silhouette generator</summary>
    [FieldOffset(0x58)]
    [Source("19D0340 adds the hkaiPhysicsBodySilhouetteGenerator of a body to it")]
    public nint SilhouetteGenerators;

    /// <summary>Map from body ID to its obstacle generator of the older kind</summary>
    [FieldOffset(0x68)]
    [Source("19D0430 adds the hkaiPhysicsBodyObstacleGenerator_old of a body to it")]
    public nint OldObstacleGenerators;

    /// <summary>Map from body ID to its obstacle generator</summary>
    [FieldOffset(0x78)]
    [Source("19D0520 adds the hkaiPhysicsBodyObstacleGenerator of a body to it")]
    public nint ObstacleGenerators;
}
