using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xF060. It has no vtable, so the game doesn't tell its name. The patrol route of a character.</summary>
[GameClass("CS::CSAiThink+F060", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct AiMoveRoute
{
    [FieldOffset(0x0)]
    [Source("constructor 363880")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint PointsAllocator;

    /// <summary>Head of the list of route points.</summary>
    [FieldOffset(0x10)]
    [Source("3640E0 walks it to a point")]
    public nint PointsHead;

    /// <summary>Number of route points.</summary>
    [FieldOffset(0x18)]
    [Source("368580 checks the index against it")]
    public long PointCount;

    [FieldOffset(0x21)]
    [Source("AI Lua GetMovePointType returns it")]
    public byte RouteType;
}
