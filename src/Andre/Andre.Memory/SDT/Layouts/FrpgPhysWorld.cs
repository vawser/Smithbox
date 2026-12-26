using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPhysWorld</summary>
[GameClass("NS_SPRJ::FrpgPhysWorld", Vtable = 0x2A07DF0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FrpgPhysWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Havok's physics world<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 94B800 creates it with 18FBC20")]
    public nint World;

    /// <summary>Not named yet. Seen: returned by 950640; passed as xmm0 to 19E5060; addss argument xmm1.</summary>
    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Seconds of the last physics step</summary>
    [FieldOffset(0x3C)]
    [Source("950990 stores the time it was given, after setting up the solver for it")]
    public float StepTime;

    /// <summary>Number of solver iterations used in a step; longer frames get more</summary>
    [FieldOffset(0x48)]
    [Source("950990 works it out from the step time, at least 4, and gives it to the world too")]
    public int SolverIterations;
}
