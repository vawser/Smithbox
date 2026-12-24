using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EventNonActiveBlockManagerImp. Remembers the maps that were unloaded last.</summary>
[GameClass("CS::EventNonActiveBlockManagerImp", Vtable = 0x2C2B368, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct EventNonActiveBlockManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map IDs, oldest first.</summary>
    [FieldOffset(0x8)]
    [Source("60E520 adds a map that is unloaded, 60E3B0 takes it out again when it loads")]
    public fixed int RecentMapIds[64];

    [FieldOffset(0x110)]
    [Source("count of the fixed vector, at most 64")]
    public long RecentMapCount;

    [FieldOffset(0x118)]
    [Source("60E9A0 sets it when the event manager is built, 60E9B0 clears it when it ends; adding and removing do nothing while it is off")]
    public bool IsActive;
}
