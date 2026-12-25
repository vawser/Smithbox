using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkaiPhysicsBridgeBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkaiPhysicsBridgeBase", Vtable = 0x2D0F300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct hkaiPhysicsBridgeBase
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>vtable of an embedded hkaiWorld::Listener, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint Listener;

    /// <summary>
    /// Navigation world that gets the obstacles<br/>
    /// Points to a hkaiWorld<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("constructor 1397560 stores it")]
    public nint World;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 1684500; passed as rcx to 2574490.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
