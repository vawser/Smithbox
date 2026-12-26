using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrCam. The camera of the player: picks between the follow, aim, fall death and ballista cameras and blends them</summary>
[GameClass("NS_SPRJ::ChrCam", Vtable = 0x29A6D40, Size = 0x10E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10E0)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;

    /// <summary>Camera that follows the player.</summary>
    [FieldOffset(0x60)]
    [Source("constructor 733850 makes it with 739210")]
    public ChrExFollowCam* FollowCam;

    /// <summary>Camera for aiming.</summary>
    [FieldOffset(0x68)]
    [Source("constructor 733850 makes it")]
    public ChrAimCam* AimCam;

    /// <summary>Camera for falling to death.</summary>
    [FieldOffset(0x70)]
    [Source("constructor 733850 makes it")]
    public FallDieCam* FallDieCam;

    /// <summary>Camera for aiming a ballista.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 733850 makes it")]
    public BallistaAimCam* BallistaAimCam;

    /// <summary>Request: put the cameras in place at once, without turning.</summary>
    [FieldOffset(0x80)]
    [Source("734790 sets the snap flags of the follow, aim and ballista cameras and clears it; 9C5FE0 sets it when a lock-on is asked for while it is not allowed")]
    public bool IsSnapRequested;

    /// <summary>0 follow camera, 1 going to the aim camera, 2 aim camera, 3 going back to the follow camera, 4 the player falls to death: the camera keeps its height, draws near and looks at the player.</summary>
    [FieldOffset(0x84)]
    [Source("734790 switches on it and picks the camera to update; it sets 4 while WorldChrMan says the player is in a deadly fall")]
    public int Mode;

    /// <summary>Part of the blend to the new camera that is left, 1 to 0.</summary>
    [FieldOffset(0x88)]
    [Source("734790 sets it to 1 when the camera changes and takes the frame time divided by BlendTime off; 734450 blends the two cameras with it")]
    public float BlendLeft;

    /// <summary>Seconds a change between the follow and aim camera takes.</summary>
    [FieldOffset(0x8C)]
    [Source("734790 divides the frame time by it; debug menu 735680 text LerpTime; constructor 733850 sets 0.2")]
    public float BlendTime;

    /// <summary>A locked target was handed over this frame.</summary>
    [FieldOffset(0x10D0)]
    [Source("the lock-on manager's 9C5FE0 sets it with the target's position through 9C5F20; 734790 passes it to the follow camera and clears it")]
    public bool HasLockTarget;

    /// <summary>Request: turn the camera behind the player.</summary>
    [FieldOffset(0x10D1)]
    [Source("the lock-on manager's 9C5850 sets it; 734790 turns it into the follow camera's request")]
    public bool IsResetRequested;

    /// <summary>The ballista camera was in use in the last update.</summary>
    [FieldOffset(0x10D3)]
    [Source("734790 sets it while the ballista view is on and asks that camera to snap when it was 0")]
    public bool IsBallistaCamActive;
}
