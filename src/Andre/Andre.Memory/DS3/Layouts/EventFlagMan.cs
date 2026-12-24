using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEventFlagManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x229)]
public unsafe struct EventFlagMan
{
    [FieldOffset(0x218)]
    [Source("event flag viewer trace")]
    public nint Groups;

    [FieldOffset(0x228)]
    [Source("event flag viewer trace")]
    public byte IsReady;
}
