using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xD9C8. It has no vtable, so the game doesn't tell its name. Finds paths for one AI and follows them.</summary>
[GameClass("CS::CSAiThink+D9C8", Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSRouteManager
{
    /// <summary>Point to walk to next.</summary>
    [FieldOffset(0x0)]
    [Source("2C7370 copies it to CSAiThink.MoveTargetPosition")]
    public Vector4 NextPoint;

    /// <summary>-1 while there is no result.</summary>
    [FieldOffset(0x70)]
    [Source("AI Lua GetPathResult")]
    public int PathResult;

    [FieldOffset(0xF8)]
    [Source("constructor 2E5F50")]
    public CSAiThink* AiThink;

    [FieldOffset(0x102)]
    [Source("2C7370 stores the opposite of CSAiThink.IsOnLadder")]
    public bool IsOffLadder;

    /// <summary>Use path finding.</summary>
    [FieldOffset(0x104)]
    [Source("AI Lua SetEnableUsePath")]
    public bool IsPathEnabled;

    [FieldOffset(0x108)]
    [Source("constructor")]
    public CSRouteNavigatorInterfaceImpl NavigatorInterface;

    /// <summary>Follows the path that was found.</summary>
    [FieldOffset(0x118)]
    [Source("constructor allocates 0xF0 bytes, 2E9F40")]
    public nint RouteNavigator;
}
