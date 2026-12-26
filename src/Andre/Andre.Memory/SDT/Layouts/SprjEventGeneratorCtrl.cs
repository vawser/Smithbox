using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventGeneratorCtrl. Lua functions to call when an enemy generator makes a character.</summary>
[GameClass("NS_SPRJ::SprjEventGeneratorCtrl", Vtable = 0x2991E98, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventGeneratorCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map from generator ID to Lua event ID.</summary>
    [FieldOffset(0x10)]
    [Source("6DA440 (AI Lua AddGeneEvent) adds an event under the ID of the generator, 6DA560 looks it up and calls the Lua event")]
    public nint EventsHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long EventCount;
}
