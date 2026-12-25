using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrJigglerModule. Shaking of loose parts of the model</summary>
[GameClass("CS::CSChrJigglerModule", Vtable = 0x3807328, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSChrJigglerModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 119FD30.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 11A01C0; points to an object: reads its +0 (UInt64); passed as r9 to 833890.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64); passed as rcx to 119D7D0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Allocator of the list of shaking parts.</summary>
    [FieldOffset(0x30)]
    [Source("8322F0 gives the address to the function that adds a new one to the list")]
    public nint JigglersAllocator;

    /// <summary>First pointer of the list of shaking parts.</summary>
    [FieldOffset(0x38)]
    [Source("update 8306F0 goes through the pointers and runs each with 8307D0")]
    public nint JigglersBegin;

    /// <summary>End of the list of shaking parts.</summary>
    [FieldOffset(0x40)]
    [Source("update 8306F0 stops there")]
    public nint JigglersEnd;

    /// <summary>Allocator of the list of weapons whose shaking is still to be set up.</summary>
    [FieldOffset(0x50)]
    [Source("832240 adds an entry to the list at this address")]
    public nint WaitingWeaponsAllocator;

    /// <summary>First of the weapons whose shaking is still to be set up, 1 byte each.</summary>
    [FieldOffset(0x58)]
    [Source("831A20 goes through the bytes, looks the weapon up with 6F5890 and removes it once its shaking is set up or it has no model")]
    public nint WaitingWeaponsBegin;

    /// <summary>End of the list of waiting weapons.</summary>
    [FieldOffset(0x60)]
    [Source("831A20 stops there and moves it back by 1 for each weapon it removes")]
    public nint WaitingWeaponsEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>First of the changed parts, 4 bytes each.</summary>
    [FieldOffset(0x78)]
    [Source("831A20 sets the shaking of each part up again with 832100 and empties the list")]
    public nint ChangedPartsBegin;

    /// <summary>End of the list of changed parts.</summary>
    [FieldOffset(0x80)]
    [Source("831A20 stops there, then sets it back to ChangedPartsBegin")]
    public nint ChangedPartsEnd;

    /// <summary>All shaking parts are set up again in the next update.</summary>
    [FieldOffset(0x90)]
    [Source("830220 and 8302B0 empty the lists and set it; 831A20 sets everything up again with 82FD50 and clears it")]
    public bool IsFullSetupRequested;

    /// <summary>The setup waits for one more update.</summary>
    [FieldOffset(0x91)]
    [Source("8302B0 sets it; 831A20 only clears it and does nothing else")]
    public bool SkipsNextUpdate;
}
