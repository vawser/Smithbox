using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventGeneratorCtrl. Events to run when a generator spawns.</summary>
[GameClass("CS::CSEventGeneratorCtrl", Vtable = 0x2C2C528, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventGeneratorCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map from generator entity ID to event ID.</summary>
    [FieldOffset(0x10)]
    [Source("614050 looks the generator up and runs its event")]
    public nint EventsHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long EventCount;
}
