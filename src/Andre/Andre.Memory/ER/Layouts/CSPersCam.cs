using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPersCam</summary>
[GameClass("CS::CSPersCam", Vtable = 0x2AA2B30, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSPersCam
{
    [FieldOffset(0x0)]
    public CSCam Base;

    /// <summary>Vertical field of view in radians for a 16:9 screen; narrower screens keep the same width of view.</summary>
    [FieldOffset(0x50)]
    [Source("B13210 default 0.7505 (43 degrees); B13BF0 widens the copy for the renderer camera when AspectRatio is below 16:9")]
    public float FieldOfView;

    /// <summary>Width divided by height.</summary>
    [FieldOffset(0x54)]
    [Source("B13210 default 16:9")]
    public float AspectRatio;

    /// <summary>Nothing closer than this is drawn, in metres.</summary>
    [FieldOffset(0x58)]
    [Source("B13210 default 0.05")]
    public float NearClip;

    /// <summary>Nothing farther than this is drawn, in metres.</summary>
    [FieldOffset(0x5C)]
    [Source("B13210 default 10000")]
    public float FarClip;
}
