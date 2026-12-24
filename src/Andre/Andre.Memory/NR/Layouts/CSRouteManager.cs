using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xD9B8. It has no vtable, so the game doesn't tell its name. Finds paths for one AI and follows them.</summary>
[GameClass("CS::CSAiThink+D9B8", Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSRouteManager
{
    /// <summary>Point to walk to next.</summary>
    [FieldOffset(0x0)]
    [Source("2774C0 copies it to CSAiThink.MoveTargetPosition")]
    public Vector4 NextPoint;

    /// <summary>-1 while there is no result.</summary>
    [FieldOffset(0x70)]
    [Source("272A51 compares it with -1")]
    public int PathResult;

    [FieldOffset(0xF8)]
    [Source("constructor 2A1600")]
    public CSAiThink* AiThink;

    /// <summary>Use path finding.</summary>
    [FieldOffset(0x102)]
    [Source("AI Lua SetEnableUsePath 2C0FE0 sets it; 276D10 first turns it on unless byte 61 of the NpcThinkParam row is set or the character flies")]
    public bool IsPathEnabled;

    [FieldOffset(0x108)]
    [Source("constructor 2A1600 builds it at 2A173F")]
    public CSRouteNavigatorInterfaceImpl NavigatorInterface;

    /// <summary>Follows the path that was found.</summary>
    [FieldOffset(0x118)]
    [Source("constructor 2A1600 stores what it allocates")]
    public nint RouteNavigator;
}
