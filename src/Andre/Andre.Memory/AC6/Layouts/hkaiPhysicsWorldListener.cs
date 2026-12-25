using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>hkaiPhysicsWorldListener. Turns the bodies of the physics world into obstacles for the navmesh</summary>
[GameClass("hkaiPhysicsWorldListener", Vtable = 0x3C75158, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct hkaiPhysicsWorldListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsBridgeBase Base;

    /// <summary>
    /// Physics world whose bodies are followed<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x50)]
    [Source("constructor 1C57D60 stores it; 1416CE0 signs the listener off from its events")]
    public nint PhysicsWorld;

    /// <summary>Map from body ID to its silhouette generator</summary>
    [FieldOffset(0x58)]
    [Source("hash map made in 1C57D60; 1C58990 changes it, 1C57DE0 frees it")]
    public nint SilhouetteGenerators;

    /// <summary>Map from body ID to its obstacle generator of the older kind</summary>
    [FieldOffset(0x68)]
    [Source("1C588E0 adds the hkaiPhysicsBodyObstacleGenerator_old of a body to it")]
    public nint OldObstacleGenerators;
}
