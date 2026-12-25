using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSLodImp</summary>
[GameClass("CS::CSLodImp", Vtable = 0x3A7DEB0, Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct CSLodImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Stack of the free places in the pool.</summary>
    [FieldOffset(0x10)]
    [Source("13075B0 fills 1000h numbers of 2 bytes; 1308430 puts the number of a freed item on top")]
    public nint FreeIndices;

    /// <summary>Number of free places left in the pool.</summary>
    [FieldOffset(0x18)]
    [Source("1308430 adds 1 for each item given back to FreeIndices")]
    public uint FreeCount;

    /// <summary>Memory of all level of detail items, 1000h places of A0h bytes.</summary>
    [FieldOffset(0x20)]
    [Source("13075B0 allocates A0000h bytes; 1308430 turns an address into its number with a size of A0h")]
    public nint Pool;

    /// <summary>Handle of the update that runs on a worker thread.</summary>
    [FieldOffset(0x28)]
    [Source("13075B0 creates it; 1308600 queues the update (1308EE0) with it and waits on it the next time")]
    public nint UpdateWork;

    [FieldOffset(0x30)]
    [Source("1308600 sets it after queuing the update; the next call waits for UpdateWork and clears it")]
    public bool IsUpdateQueued;

    /// <summary>Not named yet. Seen: returned by 1308310 virtual CS::CSLodImp[20].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>What the camera sees, for the levels of detail.</summary>
    [FieldOffset(0x40)]
    [Source("13075B0 constructs it (23B3C30); 1308EE0 renews it from the camera RendMan gives")]
    public GXViewVolume CameraVolume;

    [FieldOffset(0x360)]
    public CSEzTask EzTask;

    /// <summary>List of the level of detail items that belong to no place yet or to the camera's.</summary>
    [FieldOffset(0x390)]
    [Source("13075B0 makes the list object; 1308EE0 and 1309040 go through it")]
    public CSLodImp_390* Items;

    [FieldOffset(0x398)]
    [Source("allocator of the list after it, 13075B0; 1307A10 frees the entries with it")]
    public nint ViewSpotAllocator;

    /// <summary>List of places the levels of detail were calculated for.</summary>
    [FieldOffset(0x3A0)]
    [Source("1309040 adds an entry of 38h bytes for the camera when none of the list is within 2 metres")]
    public nint ViewSpots;

    [FieldOffset(0x3A8)]
    [Source("size of the list at ViewSpots; 1307A10 sets 0")]
    public ulong ViewSpotCount;

    [FieldOffset(0x3B8)]
    [Source("allocator of the list after it, 13075B0")]
    public nint DebugBoxesAllocator;

    /// <summary>Debug: boxes to draw this frame.</summary>
    [FieldOffset(0x3C0)]
    [Source("1308600 draws each entry in the color of its kind and empties the list")]
    public nint DebugBoxes;

    [FieldOffset(0x3C8)]
    [Source("size of the list at DebugBoxes; 1308600 sets 0")]
    public ulong DebugBoxCount;
}
