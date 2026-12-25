using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkaiPhysicsWorldListener. Its size isn't known: the struct ends at the last field found. Turns the bodies of the physics world into obstacles for the navmesh</summary>
[GameClass("hkaiPhysicsWorldListener", Vtable = 0x2CE1B28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct hkaiPhysicsWorldListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsBridgeBase Base;

    /// <summary>Bits of the body types that make no obstacle</summary>
    [FieldOffset(0x38)]
    [Source("1329840 and 1329870 refuse a body whose type bit is in it")]
    public byte IgnoredBodyTypes;

    /// <summary>Not named yet. Seen: returned by 1328D10 virtual hkaiPhysicsWorldListener[38].</summary>
    [FieldOffset(0x39)]
    public byte Unk_39;

    /// <summary>Offset from physics to navigation positions</summary>
    [FieldOffset(0x40)]
    [Source("132BF00, 132BFA0 and 132B4F0 add it to the position of a body")]
    public Vector4 PhysicsOffset;

    /// <summary>
    /// Physics world whose bodies are followed<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x50)]
    [Source("constructor 13286A0 stores it")]
    public nint PhysicsWorld;

    /// <summary>Map from body ID to its silhouette generator</summary>
    [FieldOffset(0x58)]
    [Source("13293C0 adds the hkaiPhysicsBodySilhouetteGenerator of a body to it")]
    public nint SilhouetteGenerators;

    /// <summary>Map from body ID to its obstacle generator of the older kind</summary>
    [FieldOffset(0x68)]
    [Source("1329330 adds the hkaiPhysicsBodyObstacleGenerator_old of a body to it")]
    public nint OldObstacleGenerators;

    /// <summary>Map from body ID to its obstacle generator</summary>
    [FieldOffset(0x78)]
    [Source("13292A0 adds the hkaiPhysicsBodyObstacleGenerator of a body to it")]
    public nint ObstacleGenerators;
}
