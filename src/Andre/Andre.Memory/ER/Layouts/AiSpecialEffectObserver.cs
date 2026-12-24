using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDBF0. It has no vtable, so the game doesn't tell its name. Special effects the script watches for.</summary>
[GameClass("CS::CSAiThink+DBF0", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiSpecialEffectObserver
{
    [FieldOffset(0x0)]
    [Source("constructor 2DC010")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint EffectsAllocator;

    /// <summary>Head of the list of watched effects.</summary>
    [FieldOffset(0x10)]
    [Source("2DC510 walks it")]
    public nint EffectsHead;

    [FieldOffset(0x18)]
    [Source("list size")]
    public long EffectCount;
}
