using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDAA0. It has no vtable, so the game doesn't tell its name. Path finding and following for one AI with Havok's navigator. Used in place of CSRouteManager when the game has it turned on.</summary>
[GameClass("CS::CSAiThink+DAA0", Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct NavigatorRoute
{
    /// <summary>Havok's navigator with the game's code around it.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 294220 stores what 297CA0 builds from the Havok AI world")]
    public nint Navigator;

    [FieldOffset(0x18)]
    [Source("constructor 294220")]
    public CSAiThink* AiThink;

    /// <summary>Point to walk to next.</summary>
    [FieldOffset(0x170)]
    [Source("2774C0 copies it to CSAiThink.MoveTargetPosition")]
    public Vector4 NextPoint;

    /// <summary>Kind of destination, -2 for none.</summary>
    [FieldOffset(0x198)]
    [Source("295A40 tests it against -2, the same value AiRouteRequest uses")]
    public int DestinationType;

    /// <summary>Use path finding.</summary>
    [FieldOffset(0x1D1)]
    [Source("AI Lua SetEnableUsePath 2C0FE0 sets it; 276D10 first turns it on unless byte 61 of the NpcThinkParam row is set or the character flies")]
    public bool IsPathEnabled;

    /// <summary>Draw the result of the path search, for debugging.</summary>
    [FieldOffset(0x268)]
    [Source("constructor stores the setting AI.IsDbgDrawPathFindingResult")]
    public bool DrawsPathResult;
}
