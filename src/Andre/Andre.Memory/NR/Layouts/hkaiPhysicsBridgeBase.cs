using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkaiPhysicsBridgeBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkaiPhysicsBridgeBase", Vtable = 0x2DEA848)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct hkaiPhysicsBridgeBase
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>vtable of an embedded hkaiWorld::Listener, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint Listener;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
