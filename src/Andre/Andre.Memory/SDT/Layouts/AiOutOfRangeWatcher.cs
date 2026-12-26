using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x7688. It has no vtable, so the game doesn't tell its name. Raises an interrupt when target 0 leaves a distance or an angle. The game calls it TargetOutOfRangeWatcher.</summary>
[GameClass("NS_SPRJ::SprjAiThink+7688", Size = 0x490)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x490)]
public unsafe struct AiOutOfRangeWatcher
{
    [FieldOffset(0x0)]
    [Source("constructor 5B6690")]
    public CSAiThink* AiThink;

    /// <summary>First of the 32 watches.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5B6690 builds 32 entries of 0x1C bytes; 5B68F0 and 5B6820 take a free one")]
    public AiOutOfRangeWatch FirstWatch;

    /// <summary>Slots of the scripts whose distance the target left in this frame.</summary>
    [FieldOffset(0x388)]
    [Source("AI Lua IsTargetOutOfRangeInterruptSlot looks in it (5B6CD0)")]
    public fixed int OutOfRangeSlots[32];

    /// <summary>Entries used in OutOfRangeSlots.</summary>
    [FieldOffset(0x408)]
    [Source("5B6CD0 searches this many entries; interrupt 35, INTERUPT_TargetOutOfRange in the game's scripts, comes with them")]
    public int OutOfRangeCount;

    /// <summary>Slots of the scripts whose angle the target left in this frame.</summary>
    [FieldOffset(0x40C)]
    [Source("AI Lua IsTargetOutOfAngleInterruptSlot looks in it (5B6C90)")]
    public fixed int OutOfAngleSlots[32];

    /// <summary>Entries used in OutOfAngleSlots.</summary>
    [FieldOffset(0x48C)]
    [Source("5B6C90 searches this many entries; interrupt 41, INTERUPT_TargetOutOfAngle in the game's scripts, comes with them")]
    public int OutOfAngleCount;
}
