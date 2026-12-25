using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHavokBufferCapacity. Memory for the bodies, motions and constraints of the physics world, enlarged by 1.5 or 2 times when full</summary>
[GameClass("CS::CSHavokBufferCapacity", Vtable = 0x3AC94E0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSHavokBufferCapacity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Physics world the buffers belong to<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("1486A60 stores it and signs up for its three \"buffer full\" events")]
    public nint World;

    /// <summary>Number of bodies the first buffer holds</summary>
    [FieldOffset(0x10)]
    [Source("4000, buffer of 4000 times A0h bytes")]
    public int BodyCapacity;

    /// <summary>First buffer for bodies</summary>
    [FieldOffset(0x18)]
    [Source("14865A0 allocates it")]
    public nint BodyBuffer;

    /// <summary>Number of motions the first buffer holds</summary>
    [FieldOffset(0x20)]
    [Source("4000, buffer of 4000 times 80h bytes")]
    public int MotionCapacity;

    /// <summary>First buffer for motions</summary>
    [FieldOffset(0x28)]
    [Source("14865A0 allocates it")]
    public nint MotionBuffer;

    /// <summary>Number of constraints the first buffer holds</summary>
    [FieldOffset(0x30)]
    [Source("2500, buffer of 2500 times 48h bytes")]
    public int ConstraintCapacity;

    /// <summary>First buffer for constraints</summary>
    [FieldOffset(0x38)]
    [Source("14865A0 allocates it")]
    public nint ConstraintBuffer;

    /// <summary>Number of bodies after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x44)]
    [Source("1486D40: 1.5 times the old capacity")]
    public int GrownBodyCapacity;

    /// <summary>Enlarged buffer for bodies</summary>
    [FieldOffset(0x48)]
    [Source("1486D40 frees the old one and stores the new one")]
    public nint GrownBodyBuffer;

    /// <summary>Number of motions after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x50)]
    [Source("1486E90: twice the old capacity")]
    public int GrownMotionCapacity;

    /// <summary>Enlarged buffer for motions</summary>
    [FieldOffset(0x58)]
    [Source("1486E90 frees the old one and stores the new one")]
    public nint GrownMotionBuffer;

    /// <summary>Number of constraints after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x60)]
    [Source("1486DF0: twice the old capacity")]
    public int GrownConstraintCapacity;

    /// <summary>Enlarged buffer for constraints</summary>
    [FieldOffset(0x68)]
    [Source("1486DF0 frees the old one and stores the new one")]
    public nint GrownConstraintBuffer;
}
