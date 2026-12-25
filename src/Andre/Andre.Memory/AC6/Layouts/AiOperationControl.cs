using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x49D0. It has no vtable, so the game doesn't tell its name. Operations the AI runs beside its goals. Operations are Lua functions on up to 14 layers.</summary>
[GameClass("CS::CSAiThink+49D0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B)]
public unsafe struct AiOperationControl
{
    [FieldOffset(0x0)]
    [Source("vector allocator, constructor 541E50")]
    public nint LayersAllocator;

    /// <summary>Array of the operation layers.</summary>
    [FieldOffset(0x8)]
    [Source("543060 and 543220 step through it by 0x278")]
    public nint LayersBegin;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint LayersEnd;

    [FieldOffset(0x18)]
    [Source("constructor 541E50 makes room for 14 layers")]
    public nint LayersCapacityEnd;

    [FieldOffset(0x20)]
    [Source("constructor 541E50 stores its argument")]
    public CSAiThink* AiThink;

    /// <summary>Layer whose operation runs now.</summary>
    [FieldOffset(0x2A)]
    [Source("AI Lua SetupOperationLocal and RequestCallOperationLocal use it as the layer")]
    public sbyte LocalLayerId;
}
