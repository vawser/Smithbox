using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3740. It has no vtable, so the game doesn't tell its name. Areas the script watches for targets.</summary>
[GameClass("CS::CSAiThink+3740", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiAreaObserver
{
    [FieldOffset(0x0)]
    [Source("constructor 6044DB1")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("list allocator, constructor 6044DB1")]
    public nint AreasAllocator;

    /// <summary>Head of the list of watched areas.</summary>
    [FieldOffset(0x10)]
    [Source("508F60 walks it")]
    public nint AreasHead;

    [FieldOffset(0x18)]
    [Source("list size, 508E80 clears it")]
    public long AreaCount;
}
