using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjFlipperImp points to at 0x60. It has no vtable, so the game doesn't tell its name. Time of one past frame</summary>
[GameClass("NS_SPRJ::SprjFlipperImp+60", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrameRecord
{
    /// <summary>Clock ticks the frame took</summary>
    [FieldOffset(0x0)]
    [Source("11AB400 stores FrameTicks minus LastFrameTicks")]
    public long Ticks;

    /// <summary>1 when the frame before this one was late, so that the time it ran over is made up for, or when this frame was shown without waiting</summary>
    [FieldOffset(0x8)]
    [Source("11AB400 stores IsFrameLate here before it works it out again for this frame; IsWaitSkipped sets that to 1 first")]
    public int WasFrameBeforeLate;
}
