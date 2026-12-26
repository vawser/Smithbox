using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldBlockAi points to at 0xB8. It has no vtable, so the game doesn't tell its name. The sounds the enemies of a map block can hear</summary>
[GameClass("NS_SPRJ::SprjWorldBlockAi+B8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21)]
public unsafe struct SoundTargetMan
{
    /// <summary>Allocator of SoundsBegin</summary>
    [FieldOffset(0x0)]
    [Source("611F70, called by 6113B0 to add a sound, makes the list larger through it")]
    public nint Allocator;

    /// <summary>Sounds that can be heard now, 70h bytes each</summary>
    [FieldOffset(0x8)]
    [Source("6113B0 adds a sound from its AiSoundParam row or renews an equal one; 611A00 counts its time down and removes it at the end")]
    public nint SoundsBegin;

    /// <summary>End of the entries in SoundsBegin</summary>
    [FieldOffset(0x10)]
    [Source("6113B0 raises it for each sound")]
    public nint SoundsEnd;

    /// <summary>End of the memory of SoundsBegin</summary>
    [FieldOffset(0x18)]
    [Source("6113B0 makes the list larger when SoundsEnd reaches it")]
    public nint SoundsCapacityEnd;

    /// <summary>True to draw the sounds in the world, for debugging</summary>
    [FieldOffset(0x20)]
    [Source("the debug menu entry for drawing sound sources sets it; 6114B0 draws only when it is set")]
    public bool IsDebugDrawn;
}
