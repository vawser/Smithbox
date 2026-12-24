using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDB48. It has no vtable, so the game doesn't tell its name. Areas the script watches for targets.</summary>
[GameClass("CS::CSAiThink+DB48", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiAreaObserver
{
    [FieldOffset(0x0)]
    [Source("269830 passes it to each area's test")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint AreasAllocator;

    /// <summary>Head of the list of watched areas.</summary>
    [FieldOffset(0x10)]
    [Source("269830 walks it")]
    public nint AreasHead;

    [FieldOffset(0x18)]
    [Source("list size")]
    public long AreaCount;

    /// <summary>A target came into an area in this frame.</summary>
    [FieldOffset(0x20)]
    [Source("269830 sets it; 269800 turns it into interrupt 16")]
    public bool HasEntered;

    /// <summary>A target left an area in this frame.</summary>
    [FieldOffset(0x21)]
    [Source("269830 sets it; 269800 turns it into interrupt 40")]
    public bool HasLeft;
}
