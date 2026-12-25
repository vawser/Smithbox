using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3768. It has no vtable, so the game doesn't tell its name. Special effects the script watches for.</summary>
[GameClass("CS::CSAiThink+3768", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiSpecialEffectObserver
{
    [FieldOffset(0x0)]
    [Source("constructor 565EF0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("vector allocator, constructor 565EF0")]
    public nint EffectsAllocator;

    /// <summary>Array of watched effects of 8 bytes: target number, effect ID and the state at the last check.</summary>
    [FieldOffset(0x10)]
    [Source("5663C0 walks it")]
    public nint EffectsBegin;

    [FieldOffset(0x18)]
    [Source("end of the same vector")]
    public nint EffectsEnd;

    [FieldOffset(0x20)]
    [Source("end of the memory of the same vector")]
    public nint EffectsCapacityEnd;
}
