using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3340. It has no vtable, so the game doesn't tell its name. Finds paths for one AI on the navmesh and follows them.</summary>
[GameClass("CS::CSAiThink+3340", Size = 0x400)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x400)]
public unsafe struct CSRouteManager
{
    /// <summary>-1 while there is no result.</summary>
    [FieldOffset(0x70)]
    [Source("AI Lua GetPathResult")]
    public int PathResult;

    [FieldOffset(0xE0)]
    [Source("constructor 5797E0")]
    public CSAiThink* AiThink;

    [FieldOffset(0xEC)]
    [Source("526EE0 stores the opposite of CSAiThink.IsOnLadder")]
    public bool IsOffLadder;

    [FieldOffset(0xF0)]
    [Source("constructor 5797E0")]
    public CSRouteNavigatorInterfaceImpl NavigatorInterface;

    /// <summary>Follows the path that was found.</summary>
    [FieldOffset(0x100)]
    [Source("constructor 5797E0 allocates 0x180 bytes")]
    public nint RouteNavigator;
}
