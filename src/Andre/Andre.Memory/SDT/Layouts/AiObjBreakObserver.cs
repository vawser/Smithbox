using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAD10. It has no vtable, so the game doesn't tell its name. Map objects the script watches for breaking.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AD10", Size = 0x158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct AiObjBreakObserver
{
    /// <summary>Number of watched objects.</summary>
    [FieldOffset(0x150)]
    [Source("AI Lua AddObserveObjBreak")]
    public long ObjectCount;
}
