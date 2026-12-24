using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDB70. It has no vtable, so the game doesn't tell its name. Special effects the script watches for.</summary>
[GameClass("CS::CSAiThink+DB70", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiSpecialEffectObserver
{
    [FieldOffset(0x0)]
    [Source("constructor 28AD40")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint EffectsAllocator;

    /// <summary>Head of the list of watched effects.</summary>
    [FieldOffset(0x10)]
    [Source("28B2D0 walks it")]
    public nint EffectsHead;

    [FieldOffset(0x18)]
    [Source("list size")]
    public long EffectCount;
}
