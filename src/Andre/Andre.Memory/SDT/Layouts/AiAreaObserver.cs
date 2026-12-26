using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x9178. It has no vtable, so the game doesn't tell its name. Areas the script watches for targets.</summary>
[GameClass("NS_SPRJ::SprjAiThink+9178", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiAreaObserver
{
    [FieldOffset(0x0)]
    [Source("constructor 59C4F0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("list allocator, constructor 59C4F0")]
    public nint AreasAllocator;

    /// <summary>Head of the list of watched areas.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua GetInterruptStatus walks it by slot number")]
    public nint AreasHead;

    [FieldOffset(0x18)]
    [Source("list size, constructor 59C4F0")]
    public long AreaCount;

    /// <summary>A target entered a watched area in this frame.</summary>
    [FieldOffset(0x20)]
    [Source("59E7E0 works it out, 59E760 raises interrupt 16 for it, INTERUPT_Inside_ObserveArea in the game's scripts")]
    public bool HasEnteredArea;

    /// <summary>A target left a watched area in this frame.</summary>
    [FieldOffset(0x21)]
    [Source("59E7E0 works it out, 59E760 raises interrupt 40 for it, INTERUPT_Outside_ObserveArea in the game's scripts")]
    public bool HasLeftArea;
}
