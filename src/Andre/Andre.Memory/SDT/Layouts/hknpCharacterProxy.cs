using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hknpCharacterProxy. Its size isn't known: the struct ends at the last field found. Capsule that moves a character through the physics world without being pushed by it</summary>
[GameClass("hknpCharacterProxy", Vtable = 0x2DBA500)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x155)]
public unsafe struct hknpCharacterProxy
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Surfaces the proxy touches</summary>
    [FieldOffset(0x18)]
    [Source("hkArray of 40h-byte entries added by 18F8B60")]
    public nint Contacts;

    /// <summary>Number of contacts</summary>
    [FieldOffset(0x20)]
    [Source("size of that hkArray")]
    public int ContactCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0x24)]
    [Source("capacity of that hkArray")]
    public uint ContactCapacity;

    /// <summary>Shape of the proxy</summary>
    [FieldOffset(0x28)]
    [Source("18FA010 sets it")]
    public nint Shape;

    /// <summary>Value for the game, not used by Havok</summary>
    [FieldOffset(0x30)]
    [Source("constructor 18F7EC0 copies it from the setup")]
    public nint UserData;

    /// <summary>Body other things collide with, FFFFFF = none</summary>
    [FieldOffset(0x38)]
    [Source("18FA780 adds a body to the world for it, 18FA8F0 destroys that; FFFFFF at the start")]
    public uint BodyId;

    /// <summary>Collision filter of the proxy</summary>
    [FieldOffset(0x3C)]
    [Source("constructor 18F7EC0 copies it from the setup")]
    public uint CollisionFilterInfo;

    /// <summary>
    /// Physics world the proxy moves in<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x40)]
    [Source("constructor 18F7EC0 copies it from the setup")]
    public nint World;

    /// <summary>Rotation of the proxy, three columns of four numbers</summary>
    [FieldOffset(0x50)]
    [Source("constructor 18F7EC0 makes the three columns from the setup's orientation")]
    public fixed float Rotation[12];

    /// <summary>Position of the proxy</summary>
    [FieldOffset(0x80)]
    [Source("constructor 18F7EC0 copies it from the setup")]
    public Vector4 Position;

    /// <summary>Bounds of the shape, least and greatest corner</summary>
    [FieldOffset(0x90)]
    [Source("18FA010 asks the shape for it")]
    public fixed float Aabb[8];

    /// <summary>Speed the proxy shall move with</summary>
    [FieldOffset(0xB0)]
    [Source("constructor 18F7EC0 copies it from the setup; 18F8B60 moves the proxy by it")]
    public Vector4 Velocity;

    /// <summary>Way the proxy shall move in the step</summary>
    [FieldOffset(0xC0)]
    [Source("18F8B60 stores the way of the step")]
    public Vector4 Displacement;

    /// <summary>Speed in the last step</summary>
    [FieldOffset(0xD0)]
    [Source("18F8B60 stores the speed used")]
    public Vector4 LastVelocity;

    /// <summary>One divided by the seconds of the last step</summary>
    [FieldOffset(0xE0)]
    [Source("18F8B60 stores the step's inverse time")]
    public float LastInvDeltaTime;

    /// <summary>Array of the listeners told about contacts</summary>
    [FieldOffset(0xE8)]
    [Source("1923470 calls each of them")]
    public nint Listeners;

    /// <summary>Number of listeners</summary>
    [FieldOffset(0xF0)]
    [Source("1923470 uses it as the count")]
    public int ListenerCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0xF4)]
    [Source("capacity of that hkArray")]
    public uint ListenerCapacity;

    /// <summary>Trigger bodies the proxy is in</summary>
    [FieldOffset(0xF8)]
    [Source("18FA960 compares the trigger bodies found with this list, adds the new ones and takes out those not found again; entries of 0Ch bytes: body, shape part, found flag")]
    public nint Triggers;

    /// <summary>Number of triggers</summary>
    [FieldOffset(0x100)]
    [Source("size of that hkArray")]
    public int TriggerCount;

    /// <summary>Capacity of the list; the top bit means the memory isn't its own</summary>
    [FieldOffset(0x104)]
    [Source("capacity of that hkArray")]
    public uint TriggerCapacity;

    /// <summary>Cosine of the steepest slope the proxy can climb</summary>
    [FieldOffset(0x108)]
    [Source("constructor 18F7EC0 takes the cosine of the setup's maxSlope")]
    public float MaxSlopeCosine;

    /// <summary>Friction while sliding</summary>
    [FieldOffset(0x10C)]
    [Source("dynamicFriction of the setup, copied by 18F7EC0")]
    public float DynamicFriction;

    /// <summary>Friction while standing</summary>
    [FieldOffset(0x110)]
    [Source("staticFriction of the setup, copied by 18F7EC0")]
    public float StaticFriction;

    /// <summary>Upward direction of the proxy</summary>
    [FieldOffset(0x120)]
    [Source("constructor 18F7EC0 copies it from the setup")]
    public Vector4 Up;

    /// <summary>Distance the proxy keeps from surfaces</summary>
    [FieldOffset(0x130)]
    [Source("keepDistance of the setup, copied by 18F7EC0")]
    public float KeepDistance;

    /// <summary>Extra distance within which contacts are kept</summary>
    [FieldOffset(0x134)]
    [Source("keepContactTolerance of the setup, copied by 18F7EC0")]
    public float KeepContactTolerance;

    /// <summary>How different two contact directions must be to count as two</summary>
    [FieldOffset(0x138)]
    [Source("contactAngleSensitivity of the setup, copied by 18F7EC0")]
    public float ContactAngleSensitivity;

    /// <summary>Number of extra planes the game may add to the solver</summary>
    [FieldOffset(0x13C)]
    [Source("userPlanes of the setup, copied by 18F7EC0")]
    public int UserPlanes;

    /// <summary>Highest speed the solver allows</summary>
    [FieldOffset(0x140)]
    [Source("maxCharacterSpeedForSolver of the setup, copied by 18F7EC0")]
    public float MaxSolverSpeed;

    /// <summary>Largest force the proxy pushes bodies with</summary>
    [FieldOffset(0x144)]
    [Source("characterStrength of the setup, copied by 18F7EC0")]
    public float CharacterStrength;

    /// <summary>Mass used when it pushes bodies</summary>
    [FieldOffset(0x148)]
    [Source("characterMass of the setup, copied by 18F7EC0")]
    public float CharacterMass;

    /// <summary>How fast the proxy gets out of a surface it is stuck in</summary>
    [FieldOffset(0x14C)]
    [Source("penetrationRecoverySpeed of the setup, copied by 18F7EC0")]
    public float PenetrationRecoverySpeed;

    /// <summary>Most shape casts in one step</summary>
    [FieldOffset(0x150)]
    [Source("maxCastIterations of the setup, copied by 18F7EC0")]
    public int MaxCastIterations;

    /// <summary>Whether contacts are looked for again when the ground is checked</summary>
    [FieldOffset(0x154)]
    [Source("refreshManifoldInCheckSupport of the setup, copied by 18F7EC0")]
    public bool RefreshManifoldInCheckSupport;
}
