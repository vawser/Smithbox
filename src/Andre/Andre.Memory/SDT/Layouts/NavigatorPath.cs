using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjRouteNavigator points to at 0x58. It has no vtable, so the game doesn't tell its name. The points of a path.</summary>
[GameClass("NS_SPRJ::SprjRouteNavigator+58", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct NavigatorPath
{
    /// <summary>Number of points on the path.</summary>
    [FieldOffset(0x28)]
    [Source("5BF580 takes the last point as this count minus 1")]
    public long PointCount;

    /// <summary>The path does not reach the goal.</summary>
    [FieldOffset(0x30)]
    [Source("inferred: 5BF580 reports a found path while it is 0 and otherwise measures how far the path is from the goal")]
    public bool IsIncomplete;
}
