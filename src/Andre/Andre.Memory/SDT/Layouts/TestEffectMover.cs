using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjSfxImp points to at 0xF0. It has no vtable, so the game doesn't tell its name. Debug tool that moves a test effect along a line or circle (game class CSDebugSfxMove)</summary>
[GameClass("NS_SPRJ::SprjSfxImp+F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x490)]
public unsafe struct TestEffectMover
{
    /// <summary>Whether the test effect is moved</summary>
    [FieldOffset(0x431)]
    [Source("menu switch in 110A750; 110AEF0 moves the effect only while it is set")]
    public bool AttachTestEffect;

    /// <summary>Way it moves: 0 straight, 1 in a circle, 2 in a circle without turning</summary>
    [FieldOffset(0x434)]
    [Source("the menu in 110A750 lists the types")]
    public int MoveType;

    /// <summary>Speed in meters per second on a line, in radians per second on a circle</summary>
    [FieldOffset(0x438)]
    [Source("menu number in 110A750, meters per second; 110AEF0 multiplies it with the frame time")]
    public float MoveSpeed;

    /// <summary>Radius of the circle in meters</summary>
    [FieldOffset(0x43C)]
    [Source("menu number in 110A750, used by 110AEF0 for types 1 and 2")]
    public float CircleRadius;

    /// <summary>How far it has moved: the distance in meters on a line, the angle in radians on a circle</summary>
    [FieldOffset(0x440)]
    [Source("110AEF0 adds speed times frame time to it")]
    public float MoveProgress;

    /// <summary>Place and direction the movement starts from</summary>
    [FieldOffset(0x450)]
    [Source("110ACF0 stores it; 110AEF0 starts from it")]
    public Matrix4x4 StartTransform;
}
