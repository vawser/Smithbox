using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::NetLocalDebugBufferQueueImp. Its size isn't known: the struct ends at the last field found. Holds packets back or drops them to act like a bad connection, for debugging</summary>
[GameClass("NS_SPRJ::NetLocalDebugBufferQueueImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x430)]
public unsafe struct NetLocalDebugBufferQueueImp
{
    /// <summary>Not named yet. Seen: shl 5.</summary>
    [FieldOffset(0x408)]
    public ulong Unk_408;

    /// <summary>Share of the packets that is dropped, 0 to 1.</summary>
    [FieldOffset(0x410)]
    [Source("TestNetStep A7A080 sets it next to the delay, 105E810 compares a random number with it to set IsDropping")]
    public float DropChance;

    /// <summary>Slot of the current frame in the ring of 32.</summary>
    [FieldOffset(0x414)]
    [Source("105E580 stores a packet in the slot with this number, 105E420 reads the one DelaySlots before it, both wrap at 32")]
    public int CurrentSlot;

    /// <summary>How many frames a packet arrives late.</summary>
    [FieldOffset(0x418)]
    [Source("TestNetStep A7A080 sets it, 105E420 takes it off CurrentSlot")]
    public int DelaySlots;

    /// <summary>Packets of this frame are dropped.</summary>
    [FieldOffset(0x41C)]
    [Source("105E810 sets it each frame, 105E580 stores no packet while it is set")]
    public bool IsDropping;

    /// <summary>How often each packet is stored; 0 keeps none.</summary>
    [FieldOffset(0x420)]
    [Source("105E580 stores each packet this many times")]
    public int CopiesPerPacket;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x428)]
    public nint DLNonCopyable;
}
