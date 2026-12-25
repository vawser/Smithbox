using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrCam. The camera of the player: picks between the follow, aim and spyglass cameras and blends them</summary>
[GameClass("CS::ChrCam", Vtable = 0x2C07EF8, Size = 0x1130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1130)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;

    /// <summary>Camera that follows the player or a locked target.</summary>
    [FieldOffset(0x60)]
    [Source("destructor 36CA60 destroys it with the function of ChrExFollowCam (372400)")]
    public ChrExFollowCam* FollowCam;

    /// <summary>Camera for aiming with a bow or the like.</summary>
    [FieldOffset(0x68)]
    [Source("destructor 36CA60 destroys it with the function of ChrAimCam (368320)")]
    public ChrAimCam* AimCam;

    /// <summary>Camera of the telescopes in the world.</summary>
    [FieldOffset(0x70)]
    [Source("destructor 36CA60 destroys it with the function of CSDistViewCam (37E170)")]
    public CSDistViewCam* DistViewCam;

    /// <summary>Fourth camera, new in Nightreign; it takes the place of the aim camera when it exists.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 36C7B0 makes it with 36A5A0, the constructor of ChrAnalyzeCam")]
    public nint AnalyzeCam;

    /// <summary>Request: put the cameras in place at once, without blending.</summary>
    [FieldOffset(0x80)]
    [Source("36D740 sets the snap flags of all cameras and clears it; the lock-on manager's 757D20 sets it")]
    public bool IsSnapRequested;

    /// <summary>0 follow camera, 1 going to the aim camera, 2 aim camera, 3 going back, 4 going to the telescope camera, 5 telescope camera, 6 going back from it, 7 going to AnalyzeCam, 8 AnalyzeCam, 9 going back from it, 10 looking at LookAtTarget.</summary>
    [FieldOffset(0x84)]
    [Source("36D740 switches on it and picks the camera to update")]
    public int Mode;

    /// <summary>Part of the blend to the new camera that is left, 1 to 0.</summary>
    [FieldOffset(0x88)]
    [Source("36D740 sets 1 at each mode change and takes the frame time over BlendTime off")]
    public float BlendLeft;

    /// <summary>Seconds a change of camera takes.</summary>
    [FieldOffset(0x8C)]
    [Source("36D740 divides the frame time by it; starts at 0.08")]
    public float BlendTime;

    /// <summary>Camera stick: up/down, then left/right, -1 to 1.</summary>
    [FieldOffset(0x90)]
    [Source("36EAA0 fills it from the pad or clears it, 375980 takes the turn of the camera from it")]
    public Vector2 StickInput;

    /// <summary>Mouse movement in degrees: up/down, then left/right.</summary>
    [FieldOffset(0xA0)]
    [Source("36EAA0 fills it or clears it, 375980 turns it from degrees to radians and subtracts it from the angles")]
    public Vector2 MouseInput;

    /// <summary>A locked target was handed over this frame.</summary>
    [FieldOffset(0x1120)]
    [Source("the lock-on manager's 757D20 sets it with the target's position; 36D740 hands that position to FollowCam and clears it")]
    public bool HasLockTarget;

    /// <summary>Request: turn the camera behind the player.</summary>
    [FieldOffset(0x1121)]
    [Source("the lock-on manager's 757D20 sets it, 36D740 turns it into the follow camera's request and clears it")]
    public bool IsResetRequested;

    /// <summary>Character the camera looks at in mode 10.</summary>
    [FieldOffset(0x1128)]
    [Source("36D740 stores the character when it goes to mode 10")]
    public ChrIns* LookAtTarget;
}
