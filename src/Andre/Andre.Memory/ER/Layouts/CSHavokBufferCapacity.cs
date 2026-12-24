using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHavokBufferCapacity. Memory for the bodies, motions and constraints of the physics world, enlarged by 1.5 or 2 times when full</summary>
[GameClass("CS::CSHavokBufferCapacity", Vtable = 0x2B971B8, Size = 0x78)]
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
    [Source("C642E0 stores it and signs up for its three \"buffer full\" events")]
    public nint World;

    /// <summary>Number of bodies the first buffer holds</summary>
    [FieldOffset(0x10)]
    [Source("4000, buffer of 4000 times B0h bytes")]
    public int BodyCapacity;

    /// <summary>First buffer for bodies</summary>
    [FieldOffset(0x18)]
    [Source("passed to the world's setup by C64370")]
    public nint BodyBuffer;

    /// <summary>Number of motions the first buffer holds</summary>
    [FieldOffset(0x20)]
    [Source("4000, buffer of 4000 times 80h bytes")]
    public int MotionCapacity;

    /// <summary>First buffer for motions</summary>
    [FieldOffset(0x28)]
    [Source("passed to the world's setup by C64370")]
    public nint MotionBuffer;

    /// <summary>Number of constraints the first buffer holds</summary>
    [FieldOffset(0x30)]
    [Source("2500, buffer of 2500 times 48h bytes")]
    public int ConstraintCapacity;

    /// <summary>First buffer for constraints</summary>
    [FieldOffset(0x38)]
    [Source("passed to the world's setup by C64370")]
    public nint ConstraintBuffer;

    /// <summary>Number of bodies after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x40)]
    [Source("C645F0: 1.5 times the old capacity")]
    public int GrownBodyCapacity;

    /// <summary>Enlarged buffer for bodies</summary>
    [FieldOffset(0x48)]
    [Source("C645F0 frees the old one and stores the new one")]
    public nint GrownBodyBuffer;

    /// <summary>Number of motions after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x50)]
    [Source("C64750: twice the old capacity")]
    public int GrownMotionCapacity;

    /// <summary>Enlarged buffer for motions</summary>
    [FieldOffset(0x58)]
    [Source("C64750 frees the old one and stores the new one")]
    public nint GrownMotionBuffer;

    /// <summary>Number of constraints after the buffer was enlarged, 0 = never</summary>
    [FieldOffset(0x60)]
    [Source("C646B0: twice the old capacity")]
    public int GrownConstraintCapacity;

    /// <summary>Enlarged buffer for constraints</summary>
    [FieldOffset(0x68)]
    [Source("C646B0 frees the old one and stores the new one")]
    public nint GrownConstraintBuffer;
}
