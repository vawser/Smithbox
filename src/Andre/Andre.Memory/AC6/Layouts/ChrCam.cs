using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrCam. The camera of the player: picks between the follow, aim, garage and fall cameras and blends them</summary>
[GameClass("CS::ChrCam", Vtable = 0x37C7470, Size = 0x1190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1190)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;

    /// <summary>Camera that follows the player or a locked target.</summary>
    [FieldOffset(0x130)]
    [Source("constructor 6BEE50 makes an object of AD0h bytes with 6CA5F0, whose table carries no name; 6C02B0 updates it through the virtual function at 20")]
    public nint FollowCam;

    /// <summary>Camera for aiming.</summary>
    [FieldOffset(0x138)]
    [Source("constructor 6BEE50 makes it with 6BCC50; 6C02B0 updates it with 6BD7C0 in modes 1 and 3 and takes the picture from it")]
    public ChrAimCam* AimCam;

    /// <summary>Camera shown when the player falls to death.</summary>
    [FieldOffset(0x140)]
    [Source("constructor 6BEE50 makes it with 6F4C60")]
    public FallDieCam* FallDieCam;

    /// <summary>Camera of the garage.</summary>
    [FieldOffset(0x150)]
    [Source("constructor 6BEE50 makes it with 6E9F90; 6C02B0 updates it with 6EC040 in mode 7")]
    public ChrGarageCam* GarageCam;

    /// <summary>Request: put the cameras in place at once, without blending.</summary>
    [FieldOffset(0x158)]
    [Source("constructor 6BEE50 sets it; 6C02B0 sets the snap flags of the cameras and clears it")]
    public bool IsSnapRequested;

    /// <summary>0 follow camera, 1 going to the aim camera, 2 going to the camera at 148, 3 aim camera, 4 going back from the aim camera, 5 camera at 148, 6 going back from it, 7 garage, 8 the camera keeps its height, drifts after the player and looks at them</summary>
    [FieldOffset(0x15C)]
    [Source("6C14F0 changes it; 6C02B0 switches on it and picks the camera to update")]
    public int Mode;

    /// <summary>Part of the blend to the new camera that is left, 1 to 0</summary>
    [FieldOffset(0x160)]
    [Source("6C14F0 sets it to 1 for a new blend, or to what was done of the last one when it turns around; 6C02B0 lowers it by the frame time over BlendTime and blends the two cameras with it (6BFC70)")]
    public float BlendLeft;

    /// <summary>Seconds the change of camera takes</summary>
    [FieldOffset(0x164)]
    [Source("constructor 6BEE50 stores 0.2; 6C14F0 stores 0.2 for the aim camera and a time from GameMan for the camera at 148; 6C02B0 divides the frame time by it")]
    public float BlendTime;

    /// <summary>Not named yet. Seen: returned by C32FF0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1140)]
    public byte Unk_1140;

    /// <summary>A locked target was handed over for this update.</summary>
    [FieldOffset(0x1142)]
    [Source("C339E0 sets it with the target data at 170; 6C02B0 passes them to the follow camera and clears it")]
    public bool HasLockTarget;

    /// <summary>Seconds for which lock-on stays active without a request.</summary>
    [FieldOffset(0x1150)]
    [Source("C33CC0 copies LockTgtMan.LockOnTimer into it")]
    public float LockOnTimer;
}
