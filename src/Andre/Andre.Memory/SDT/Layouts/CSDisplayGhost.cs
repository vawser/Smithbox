using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDisplayGhost. Shows the ghost of a message in the world: a player who plays a gesture. Never seen in this game: the only call that asks for a ghost (in 75A620) passes gesture 0, for which nothing is done.</summary>
[GameClass("NS_SPRJ::CSDisplayGhost", Vtable = 0x2A92358, Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct CSDisplayGhost
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSDisplayGhost Base;

    /// <summary>1 when a ghost is to be shown</summary>
    [FieldOffset(0xA8)]
    [Source("BF31A0 stores 1, but not for gesture 0, which its only caller 75A620 passes; the step Wait_forPlayRequest (BF3730) starts only at 1 and clears it")]
    public int IsPlayRequested;

    /// <summary>True if the ghost shown now is to go away, also to make room for the next one</summary>
    [FieldOffset(0xAC)]
    [Source("BF3200 and each new request (BF31A0) set it; the step Update_forBloodMessageGhost (BF34F0) goes on to fade the ghost out when it is set")]
    public bool IsEndRequested;

    /// <summary>Opacity of the ghost, 0 to 1</summary>
    [FieldOffset(0xB0)]
    [Source("BF34F0 raises it to 1 and BF3590 lowers it to 0 by the frame time; both store it as the opacity of the ghost")]
    public float FadeAlpha;

    /// <summary>Character that is shown as the ghost</summary>
    [FieldOffset(0xB8)]
    [Source("the step Init_forLoadResource (BF33D0) takes it from the ghost characters of the character manager with A493C0")]
    public ChrIns* PlayerGhost;

    /// <summary>Seconds to wait at least for the models of the ghost</summary>
    [FieldOffset(0xD0)]
    [Source("BF3730 sets 0.5; the step Wait_forLoadResource (BF3670) counts it down and goes on once it is below 0 and the character is ready")]
    public float LoadTimeRemaining;

    /// <summary>True once the gesture of the ghost has played to its end</summary>
    [FieldOffset(0xD8)]
    [Source("BF34F0 sets it from a flag of the ghost and starts to fade out; BF3590 then asks for the ghost again, so that it repeats")]
    public bool IsAnimationDone;

    /// <summary>Gesture the ghost plays, counted from 1</summary>
    [FieldOffset(0xDC)]
    [Source("BF3730 copies RequestedGestureNumber; BF32B0 makes the animation number from it with 7BAE30: 80000 for 1, then in steps of 10")]
    public int GestureNumber;

    /// <summary>Place of the ghost</summary>
    [FieldOffset(0xE0)]
    [Source("BF31A0 stores the place of the message; BF3730 and BF32B0 move the ghost there with 9F2600")]
    public Vector4 Position;

    /// <summary>Direction the ghost faces, in radians</summary>
    [FieldOffset(0xF0)]
    [Source("BF31A0 stores it; BF3730 passes it as the second number of the rotation of the ghost")]
    public float Yaw;

    /// <summary>Weapons, armour and body of the ghost, kept by the message</summary>
    [FieldOffset(0xF8)]
    [Source("BF31A0 stores the address at 5C of the data at 10 of the message; BF3730 dresses the ghost with the items in it")]
    public nint GhostData;

    /// <summary>Gesture asked for with the request</summary>
    [FieldOffset(0x100)]
    [Source("BF31A0 stores its argument and does nothing when it is 0; BF3730 copies it to GestureNumber")]
    public int RequestedGestureNumber;
}
