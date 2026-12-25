using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXDecalManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXDecalManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x478)]
public unsafe struct GXDecalManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    [Source("23EEE30 stores the world that made this; 238C7E0 adds no decal without it")]
    public GXWorld* World;

    /// <summary>Not named yet. Seen: passed as r8 to 25EAF80.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    [Source("238FE80 allocates every table from it")]
    public nint Allocator;

    [FieldOffset(0x28)]
    [Source("238FE80 sets it")]
    public bool IsCreated;

    /// <summary>List of the decals in the order they were made, as pointers.</summary>
    [FieldOffset(0x80)]
    [Source("238F670 takes the first entry and removes it by its id with 23910C0 when there is no free slot")]
    public nint DecalsBegin;

    [FieldOffset(0x88)]
    [Source("238F670 compares it with DecalsBegin")]
    public nint DecalsEnd;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: address passed as rdx to 28F4C70; passed as rcx to 2382E20; tested for 0.</summary>
    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    /// <summary>Not named yet. Seen: address passed as rdx to 28F4C70; passed as rcx to 2382E20; tested for 0.</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; address passed as rcx to 306E660; tested for 0.</summary>
    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    /// <summary>Not named yet. Seen: address passed as rdx to 23A93A0; passed as rcx to 2418680; tested for 0.</summary>
    [FieldOffset(0x370)]
    public ulong Unk_370;

    /// <summary>Table of the decals by slot.</summary>
    [FieldOffset(0x390)]
    [Source("238FE80 makes SlotCount pointers; 238C630 looks for one that is 0")]
    public nint Slots;

    /// <summary>How often each slot was used, so an old id is not taken for a new decal.</summary>
    [FieldOffset(0x398)]
    [Source("238FE80 makes SlotCount numbers of 2 bytes; 238C630 adds 1 to that of the slot it hands out and makes it the upper half of the decal's id")]
    public nint SlotUseCounts;

    /// <summary>Most decals at the same time.</summary>
    [FieldOffset(0x3A0)]
    [Source("238FE80 stores the wanted number of decals; 238C630 starts at 0 again there")]
    public uint SlotCount;

    [FieldOffset(0x3A4)]
    [Source("238C630 starts looking for a free slot after it and stores the slot it hands out")]
    public uint LastSlot;

    [FieldOffset(0x3E0)]
    [Source("238C7E0 locks it while it adds a decal")]
    public DLPlainLightMutex Mutex;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x470)]
    public ulong Unk_470;
}
