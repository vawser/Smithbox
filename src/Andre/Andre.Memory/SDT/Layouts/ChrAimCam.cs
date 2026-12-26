using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrAimCam. Camera behind the player while aiming</summary>
[GameClass("NS_SPRJ::ChrAimCam", Vtable = 0x29A5D28, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct ChrAimCam
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;

    /// <summary>Camera speed from the options, for the turning by stick or mouse.</summary>
    [FieldOffset(0x12C)]
    [Source("734790 copies the camera speed from the options, 7321E0 turns the camera faster with it")]
    public float SpeedSetting;

    /// <summary>The camera is to turn at once instead of by input.</summary>
    [FieldOffset(0x144)]
    [Source("734790 sets it when aiming begins; 7321E0 then sets the angles at once")]
    public bool IsSnapRequested;

    /// <summary>Up and down angle in radians.</summary>
    [FieldOffset(0x148)]
    [Source("7321E0 changes it by input and sets 0 on a snap without SnapPitch")]
    public float Pitch;

    /// <summary>Angle about the vertical axis in radians.</summary>
    [FieldOffset(0x14C)]
    [Source("7321E0 changes it by input and sets it on a snap")]
    public float Yaw;

    /// <summary>The snap goes to SnapPitch and SnapYaw.</summary>
    [FieldOffset(0x150)]
    [Source("734790 sets it with SnapPitch and SnapYaw, 7321E0 tests and clears it")]
    public bool HasSnapAngles;

    /// <summary>Pitch the next snap goes to, in radians.</summary>
    [FieldOffset(0x154)]
    [Source("734790 stores it, 7321E0 copies it to Pitch")]
    public float SnapPitch;

    /// <summary>Yaw the next snap goes to, in radians.</summary>
    [FieldOffset(0x158)]
    [Source("734790 stores it, 7321E0 copies it to Yaw")]
    public float SnapYaw;
}
