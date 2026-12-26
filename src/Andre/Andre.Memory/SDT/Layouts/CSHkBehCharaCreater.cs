using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehCharaCreater</summary>
[GameClass("NS_SPRJ::CSHkBehCharaCreater", Vtable = 0x2B718C0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSHkBehCharaCreater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Hands a character to the thread that sets it up</summary>
    [FieldOffset(0x8)]
    [Source("FE99C0 stores it; FE9B00 calls it for each waiting character")]
    public nint RequestCallback;

    /// <summary>Slots of the characters being created</summary>
    [FieldOffset(0x10)]
    [Source("FE9EC0 creates it, entries of 48h bytes")]
    public nint Slots;

    /// <summary>First slot that waits to be handed to the thread</summary>
    [FieldOffset(0x18)]
    [Source("FE9B00 takes the whole list from it and clears it")]
    public nint PendingHead;

    /// <summary>Last slot that waits to be handed to the thread</summary>
    [FieldOffset(0x20)]
    [Source("FE9B00 clears it together with PendingHead")]
    public nint PendingTail;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x28)]
    [Source("FE9EC0 sets it to 600h")]
    public int SlotCapacity;

    /// <summary>Lock of the waiting list</summary>
    [FieldOffset(0x30)]
    [Source("FE9B00 holds it while it takes the waiting list")]
    public DLPlainLightMutex Lock;
}
