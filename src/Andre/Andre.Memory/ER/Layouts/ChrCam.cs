using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrCam. The camera of the player: picks between the follow, aim and spyglass cameras and blends them</summary>
[GameClass("CS::ChrCam", Vtable = 0x2A2CA18, Size = 0x1130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1130)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;

    /// <summary>Camera that follows the player or a locked target.</summary>
    [FieldOffset(0x60)]
    [Source("constructor 3B0680; update 3B11D0 copies its matrix and field of view here")]
    public ChrExFollowCam* FollowCam;

    /// <summary>Camera for aiming with a bow or the like.</summary>
    [FieldOffset(0x68)]
    [Source("constructor 3B0680; 3AF180 updates it with PlayerCommonParam.chrAimCam values")]
    public ChrAimCam* AimCam;

    /// <summary>Camera of the telescopes in the world.</summary>
    [FieldOffset(0x70)]
    [Source("constructor 3B0680; 3B11D0 starts it from the distant view manager")]
    public CSDistViewCam* DistViewCam;

    /// <summary>Request: put the cameras in place at once, without blending.</summary>
    [FieldOffset(0x78)]
    [Source("3B11D0 sets the snap flags of all three cameras and clears it")]
    public bool IsSnapRequested;

    /// <summary>0 follow camera, 1 going to the aim camera, 2 aim camera, 3 going back, 4 going to the telescope camera, 5 telescope camera, 6 going back from it, 7 looking at LookAtTarget.</summary>
    [FieldOffset(0x7C)]
    [Source("3B11D0 switches on it and picks the camera to update")]
    public int Mode;

    /// <summary>Part of the blend to the new camera that is left, 1 to 0.</summary>
    [FieldOffset(0x80)]
    [Source("set to 1 at each mode change, runs down by the frame time over BlendTime; 3B1040 blends the two cameras with it")]
    public float BlendLeft;

    /// <summary>Seconds a change of camera takes.</summary>
    [FieldOffset(0x84)]
    [Source("3B11D0 divides the frame time by it")]
    public float BlendTime;

    /// <summary>Camera stick: up/down, then left/right, -1 to 1.</summary>
    [FieldOffset(0x90)]
    [Source("3B1F60 fills it from the pad, 3B7BF0 takes the turn of the camera from it")]
    public Vector2 StickInput;

    /// <summary>Mouse movement in degrees: up/down, then left/right.</summary>
    [FieldOffset(0xA0)]
    [Source("3B1F60 fills it from the pad, 3B7BF0 turns it from degrees to radians and subtracts it from the angles")]
    public Vector2 MouseInput;

    /// <summary>A locked target was handed over this frame.</summary>
    [FieldOffset(0x1120)]
    [Source("the lock-on manager's 7174E0 sets it with the target's position, 3B11D0 passes it to the follow camera and clears it")]
    public bool HasLockTarget;

    /// <summary>Request: turn the camera behind the player.</summary>
    [FieldOffset(0x1121)]
    [Source("the lock-on manager's 717560 sets it, 3B11D0 turns it into the follow camera's request")]
    public bool IsResetRequested;

    /// <summary>Character the camera looks at in mode 7.</summary>
    [FieldOffset(0x1128)]
    [Source("3B11D0 stores the character when it goes to mode 7 and reads its position there")]
    public ChrIns* LookAtTarget;
}
