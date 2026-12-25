using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrGarageCam. Camera of the garage and its menus: plays camera animations and can move along lanes</summary>
[GameClass("CS::ChrGarageCam", Vtable = 0x37D3DB8, Size = 0x300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x300)]
public unsafe struct ChrGarageCam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>inferred: true once the camera was used</summary>
    [FieldOffset(0x130)]
    [Source("the virtual function 6EB850 sets it")]
    public bool IsUpdated;

    /// <summary>Field of view for animations that bring none, in radians</summary>
    [FieldOffset(0x188)]
    [Source("the constructor 6E9F90 fills it from the camera's own field of view; 6EC040 passes it to 6EBAA0, which starts FieldOfView with it")]
    public float DefaultFieldOfView;

    /// <summary>Row of GarageCameraAnimParam in use; negative to take the row of the current map</summary>
    [FieldOffset(0x18C)]
    [Source("6EC040 stores GameMan's 1BC when it is not negative and 6ED650 looks the GarageCameraAnimParam row up with it; while negative it makes the ID from the map of the player")]
    public int AnimParamId;

    /// <summary>Camera shown now or being moved to, one of the numbers in beginCameraId and endCameraId of the row</summary>
    [FieldOffset(0x190)]
    [Source("6EC040 stores the asked camera when its animation begins; -1 after AnimParamId changed")]
    public int CameraId;

    /// <summary>Seconds until the camera goes to NextCameraId</summary>
    [FieldOffset(0x194)]
    [Source("6EC040 sets it from MenuParam.Garage_FocusWaitTime, or 0 for a set with bNoWait, takes the frame time off and starts the change at 0")]
    public float ChangeDelay;

    /// <summary>Seconds until the camera may move along its lane</summary>
    [FieldOffset(0x198)]
    [Source("6EC040 sets it from MenuParam.Garage_CamPadWaitTime and takes the frame time off; above 0 it does not call the lane movement 6EBEA0")]
    public float InputDelay;

    /// <summary>Camera the garage goes to after ChangeDelay; -1 for none</summary>
    [FieldOffset(0x19C)]
    [Source("6EC040 stores the camera asked for and clears it to -1 when the change starts")]
    public int NextCameraId;

    /// <summary>Field of view of the animation, in radians</summary>
    [FieldOffset(0x1A8)]
    [Source("the animation function 6EBAA0 fills it; 6EC040 hands it to the field of view of the camera at 50")]
    public float FieldOfView;

    /// <summary>Position and orientation from the animation</summary>
    [FieldOffset(0x1B0)]
    [Source("the animation function 6EBAA0 fills it; 6EC040 turns it by the orbit of 230 and stores it as the camera's matrix")]
    public Matrix4x4 AnimMatrix;

    /// <summary>Seconds the blur of the briefing has faded in</summary>
    [FieldOffset(0x1F0)]
    [Source("6EC040 counts it up to MenuParam.Garage_BriefingBokeTime and down again; its square share times Garage_BriefingBokeRate goes to the renderer")]
    public float BriefingBlurTime;

    /// <summary>Seconds waited before the blur of the briefing</summary>
    [FieldOffset(0x1F4)]
    [Source("6EC040 counts it up to MenuParam.Garage_BriefingBokeWaitTime before BriefingBlurTime starts to rise")]
    public float BriefingBlurWait;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5906D8F.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Place of the running animation in the queue at 1F8</summary>
    [FieldOffset(0x218)]
    [Source("6EC040 raises it when an animation is over")]
    public ulong FirstAnim;

    /// <summary>Number of animations in the queue at 1F8, the running one included</summary>
    [FieldOffset(0x220)]
    [Source("6EC040 lowers it when an animation is over and clears the queue for a set with bOtherAnimCancel")]
    public ulong AnimCount;

    /// <summary>How far the camera has moved along its lane</summary>
    [FieldOffset(0x230)]
    [Source("6EC040 moves it with 6EBEA0 and takes the moved matrix from 6EAA30; the stick values it passes are always 0 in this version")]
    public GarageCamOrbit Orbit;
}
