using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHavokBufferCapacity. Memory for the bodies, motions and constraints of the physics world, enlarged by 1.5 or 2 times when full</summary>
[GameClass("NS_SPRJ::CSHavokBufferCapacity", Vtable = 0x2B82D98, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSHavokBufferCapacity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Physics world the buffers belong to<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("1051190 stores it and signs up for its three \"buffer full\" events")]
    public nint World;

    /// <summary>Number of bodies the first buffer holds</summary>
    [FieldOffset(0x10)]
    [Source("4000 in constructor 1050AE0, buffer of 4000 times B0h bytes")]
    public int BodyCapacity;

    /// <summary>First buffer for bodies</summary>
    [FieldOffset(0x18)]
    [Source("constructor 1050AE0 allocates it, destructor 1050B90 frees it")]
    public nint BodyBuffer;

    /// <summary>Number of motions the first buffer holds</summary>
    [FieldOffset(0x20)]
    [Source("4000 in constructor 1050AE0, buffer of 4000 times 80h bytes")]
    public int MotionCapacity;

    /// <summary>First buffer for motions</summary>
    [FieldOffset(0x28)]
    [Source("constructor 1050AE0 allocates it, destructor 1050B90 frees it")]
    public nint MotionBuffer;

    /// <summary>Number of constraints the first buffer holds</summary>
    [FieldOffset(0x30)]
    [Source("2500 in constructor 1050AE0, buffer of 2500 times 48h bytes")]
    public int ConstraintCapacity;

    /// <summary>First buffer for constraints</summary>
    [FieldOffset(0x38)]
    [Source("constructor 1050AE0 allocates it, destructor 1050B90 frees it")]
    public nint ConstraintBuffer;

    /// <summary>Number of bodies after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x40)]
    [Source("10515E0, the function for full bodies that 1051190 signs up, sets it; constructor 1050AE0 clears it")]
    public int GrownBodyCapacity;

    /// <summary>Enlarged buffer for bodies</summary>
    [FieldOffset(0x48)]
    [Source("10515E0 allocates it; 1050B90 frees it")]
    public nint GrownBodyBuffer;

    /// <summary>Number of motions after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x50)]
    [Source("10518A0, the function for full motions that 1051190 signs up, sets it; constructor 1050AE0 clears it")]
    public int GrownMotionCapacity;

    /// <summary>Enlarged buffer for motions</summary>
    [FieldOffset(0x58)]
    [Source("10518A0 allocates it; 1050B90 frees it")]
    public nint GrownMotionBuffer;

    /// <summary>Number of constraints after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x60)]
    [Source("1051750, the function for full constraints that 1051190 signs up, sets it; constructor 1050AE0 clears it")]
    public int GrownConstraintCapacity;

    /// <summary>Enlarged buffer for constraints</summary>
    [FieldOffset(0x68)]
    [Source("1051750 allocates it; 1050B90 frees it")]
    public nint GrownConstraintBuffer;
}
