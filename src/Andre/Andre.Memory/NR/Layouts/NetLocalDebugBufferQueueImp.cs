using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetLocalDebugBufferQueueImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetLocalDebugBufferQueueImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x41D)]
public unsafe struct NetLocalDebugBufferQueueImp
{
    /// <summary>Share of the packets that is dropped, 0 to 1.</summary>
    [FieldOffset(0x410)]
    [Source("update E05050 draws a random number F561D0 and sets IsDropping when this is larger, C43900 sets it")]
    public float DropChance;

    /// <summary>Slot of the current frame in the ring of 32.</summary>
    [FieldOffset(0x414)]
    [Source("update E05050 raises it by one and wraps it at 32")]
    public int CurrentSlot;

    /// <summary>How many frames a packet arrives late.</summary>
    [FieldOffset(0x418)]
    [Source("TestNetStep C43900 sets it, 31 at most")]
    public int DelaySlots;

    /// <summary>Packets of this frame are dropped.</summary>
    [FieldOffset(0x41C)]
    [Source("update E05050 sets it by the random number of the frame")]
    public bool IsDropping;
}
