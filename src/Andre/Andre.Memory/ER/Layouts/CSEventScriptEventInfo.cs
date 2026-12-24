using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventScriptEventInfo. The Lua events of each loaded map.</summary>
[GameClass("CS::CSEventScriptEventInfo", Vtable = 0x2A7A0F8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventScriptEventInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of maps; each entry has a map ID and its event IDs.</summary>
    [FieldOffset(0x10)]
    [Source("60A100 adds an event ID under its map, 609F20 removes the events of an unloaded map")]
    public nint MapsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long MapCount;
}
