using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrHitStopModule. The short freeze when a hit lands</summary>
[GameClass("NS_SPRJ::SprjChrHitStopModule", Vtable = 0x2A82E90, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SprjChrHitStopModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Seconds left of the current phase.</summary>
    [FieldOffset(0x10)]
    [Source("B9DAD0 sets it; the update counts it down")]
    public float PhaseTimeLeft;

    /// <summary>Seconds in which the motion comes back to full speed after the stop. The slowing down and the stop itself have fixed times of their own.</summary>
    [FieldOffset(0x14)]
    [Source("B9DAD0 stores it; B9CD90 works it out from AtkParam.hitStopTime and NpcParam.hitStopType: nothing for type 0, times HitStopTimeRate for type 1, unchanged for type 2; B9D1B0 uses it as the length of the last of the three phases")]
    public float HitStopTime;

    /// <summary>Time the character moves on in this frame.</summary>
    [FieldOffset(0x18)]
    [Source("the update works it out from the phase")]
    public float AdjustedFrameTime;

    /// <summary>Frame time without the freeze.</summary>
    [FieldOffset(0x1C)]
    [Source("the update keeps the frame time it was given")]
    public float OriginalFrameTime;

    /// <summary>0 none, 1 slowing down, 2 stopped, 3 speeding up again.</summary>
    [FieldOffset(0x20)]
    [Source("B9DAD0 sets 1")]
    public byte Phase;

    /// <summary>Controller vibration of the hit, -1 for none.</summary>
    [FieldOffset(0x24)]
    [Source("B9D930 takes AtkParam.HitRumbleIdByNormal, ByMiddle or ByRoot by the part of the weapon that hit, and AtkParam.HitRumbleId when that is -1; only for the main player")]
    public int RumbleId;
}
