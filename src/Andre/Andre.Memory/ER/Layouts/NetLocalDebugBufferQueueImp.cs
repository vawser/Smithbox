using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetLocalDebugBufferQueueImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetLocalDebugBufferQueueImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x438)]
public unsafe struct NetLocalDebugBufferQueueImp
{
    /// <summary>Share of the packets that is dropped, 0 to 1.</summary>
    [FieldOffset(0x410)]
    [Source("inferred: TestNetStep B08780 sets it next to the delay, the other game's update compares a random number with it to set IsDropping")]
    public float DropChance;

    /// <summary>Slot of the current frame in the ring of 32.</summary>
    [FieldOffset(0x414)]
    [Source("CC05C0 stores a packet in the slot with this number, CC0440 reads the one DelaySlots before it, both wrap at 32")]
    public int CurrentSlot;

    /// <summary>How many frames a packet arrives late.</summary>
    [FieldOffset(0x418)]
    [Source("TestNetStep B08780 sets it, CC0440 takes it off CurrentSlot")]
    public int DelaySlots;

    /// <summary>Packets of this frame are dropped.</summary>
    [FieldOffset(0x41C)]
    [Source("CC05C0 stores no packet while it is set")]
    public bool IsDropping;

    /// <summary>Players that packets are kept for.</summary>
    [FieldOffset(0x428)]
    [Source("CC05C0 stores a packet for each entry from here to the end")]
    public nint SessionsBegin;

    [FieldOffset(0x430)]
    [Source("end of the same vector")]
    public nint SessionsEnd;
}
