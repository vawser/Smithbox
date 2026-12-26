using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x91A0. It has no vtable, so the game doesn't tell its name. Special effects the script watches for.</summary>
[GameClass("NS_SPRJ::SprjAiThink+91A0", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiSpecialEffectObserver
{
    [FieldOffset(0x0)]
    [Source("constructor 5AC9F0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("list allocator, constructor 5AC9F0")]
    public nint EffectsAllocator;

    /// <summary>Head of the list of watched effects.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua AddObserveSpecialEffectAttribute walks it")]
    public nint EffectsHead;

    [FieldOffset(0x18)]
    [Source("list size, constructor 5AC9F0")]
    public long EffectCount;
}
