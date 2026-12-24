using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPersCam</summary>
[GameClass("CS::CSPersCam", Vtable = 0x2C3B3F8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSPersCam
{
    [FieldOffset(0x0)]
    public CSCam Base;

    /// <summary>Vertical field of view in radians for a 16:9 screen; narrower screens keep the same width of view.</summary>
    [FieldOffset(0x50)]
    [Source("6E6FF49 (constructor C4F8E0) default 0.7505 (43 degrees); C50090 widens the copy for the renderer camera when AspectRatio is below 16:9")]
    public float FieldOfView;

    /// <summary>Width divided by height.</summary>
    [FieldOffset(0x54)]
    [Source("6E6FF49 default 16:9; C50090 rewrites it as screen width / height")]
    public float AspectRatio;

    /// <summary>Nothing closer than this is drawn, in metres.</summary>
    [FieldOffset(0x58)]
    [Source("1015B84 (constructor C4F8E0) default 0.05")]
    public float NearClip;

    /// <summary>Nothing farther than this is drawn, in metres.</summary>
    [FieldOffset(0x5C)]
    [Source("6E6FF49 default 50000")]
    public float FarClip;
}
