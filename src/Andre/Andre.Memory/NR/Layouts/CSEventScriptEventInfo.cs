using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventScriptEventInfo. The Lua events of each loaded map.</summary>
[GameClass("CS::CSEventScriptEventInfo", Vtable = 0x2C2DFD8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventScriptEventInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map from map to its events.</summary>
    [FieldOffset(0x10)]
    [Source("61BC90 walks it and frees the event list of each map, 61BDA0 looks a map up")]
    public nint MapsHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long MapCount;

    /// <summary>ID for the next event that is made at run time.</summary>
    [FieldOffset(0x20)]
    [Source("61C020 returns it and raises it by 1; below 10000 it starts again there")]
    public int NextEventId;
}
