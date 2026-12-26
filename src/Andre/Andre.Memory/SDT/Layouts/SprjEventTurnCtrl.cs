using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventTurnCtrl. Characters that an event or a talk script is turning.</summary>
[GameClass("NS_SPRJ::SprjEventTurnCtrl", Vtable = 0x2992C28, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventTurnCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of running turns.</summary>
    [FieldOffset(0x10)]
    [Source("6DFED0 and 6E01B0; EMEVD 2004[14] (9017D0) and ESD command 103 add to it")]
    public nint TurnsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long TurnCount;
}
