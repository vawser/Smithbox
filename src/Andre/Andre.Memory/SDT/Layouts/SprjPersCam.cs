using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjPersCam</summary>
[GameClass("NS_SPRJ::SprjPersCam", Vtable = 0x29DF2A8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjPersCam
{
    [FieldOffset(0x0)]
    public SprjCam Base;

    /// <summary>Vertical field of view in radians for a 16:9 screen; narrower screens keep the same width of view.</summary>
    [FieldOffset(0x50)]
    [Source("F00C30 default 0.7505 (43 degrees); F01260 widens the copy for the renderer camera when AspectRatio is below 16:9")]
    public float FieldOfView;

    /// <summary>Width divided by height. The game overwrites it, so a change here does not last.</summary>
    [FieldOffset(0x54)]
    [Source("F00C30 default 16:9; F01260 sets it from the size of the window at each update")]
    public float AspectRatio;

    /// <summary>Nothing closer than this is drawn, in metres.</summary>
    [FieldOffset(0x58)]
    [Source("F00C30 default 0.08")]
    public float NearClip;

    /// <summary>Nothing farther than this is drawn, in metres.</summary>
    [FieldOffset(0x5C)]
    [Source("F00C30 default 10000")]
    public float FarClip;
}
