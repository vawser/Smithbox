using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSessionManagerImp points to at 0x30. It has no vtable, so the game doesn't tell its name. Which player of the session looks after each map block</summary>
[GameClass("CS::CSSessionManagerImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2085)]
public unsafe struct MapOwnerTable
{
    [FieldOffset(0x0)]
    [Source("first member of the map C95400 adds to")]
    public nint OwnersAllocator;

    /// <summary>Map from a map block to the user ID of its owner.</summary>
    [FieldOffset(0x8)]
    [Source("C96BB0 stores the user ID for a map block here, C96080 looks one up")]
    public nint OwnersHead;

    [FieldOffset(0x10)]
    [Source("C96BB0 stops adding at 128")]
    public long OwnerCount;

    [FieldOffset(0x18)]
    [Source("first member of the second map C96BB0 adds to")]
    public nint OwnMapsAllocator;

    /// <summary>The map blocks the player owns.</summary>
    [FieldOffset(0x20)]
    [Source("C96BB0 adds the map block here too when the owner is the player, the event test 57EFA0 searches it")]
    public nint OwnMapsHead;

    [FieldOffset(0x28)]
    [Source("C96BB0 stops adding at 128")]
    public long OwnMapCount;

    [FieldOffset(0x30)]
    [Source("first member of the list C95D20 adds to")]
    public nint PlayerMapsAllocator;

    /// <summary>List of the players with the map blocks each has loaded.</summary>
    [FieldOffset(0x38)]
    [Source("C95D20 adds an entry for each player who joins, C96130 adds a map block to the player's own")]
    public nint PlayerMapsHead;

    [FieldOffset(0x40)]
    [Source("C95D20 raises it")]
    public long PlayerMapsCount;

    /// <summary>vtable of an embedded CS::CSFixedList&lt;CS::DP_MAPOWNER_NOTIFY_WORLDBLOCK,256&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x48)]
    public nint FixedList_DP_MAPOWNER_NOTIFY_WORLDBLOCK_256;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    /// <summary>Changes of map blocks that wait to be sent, 256 at most; their entries are in the object itself.</summary>
    [FieldOffset(0x2054)]
    [Source("C96130 raises it when a guest adds a map block to the changes")]
    public int PendingChangeCount;

    /// <summary>Change that has waited longest and is sent first.</summary>
    [FieldOffset(0x2058)]
    [Source("C96130 puts new changes at the end behind it, C97EA0 starts sending with it")]
    public nint OldestPendingChange;

    /// <summary>Not named yet. Seen: points to an object: reads its +10 (UInt64); copied to another object; tested for 0.</summary>
    [FieldOffset(0x2068)]
    public ulong Unk_2068;

    /// <summary>Seconds until the next waiting change may be sent.</summary>
    [FieldOffset(0x2080)]
    [Source("C97EA0 takes off the frame time, sends waiting changes only while it is 0 and adds 1 for a change that loads a map block")]
    public float ChangeSendDelay;

    /// <summary>The owners or the loaded map blocks have changed.</summary>
    [FieldOffset(0x2084)]
    [Source("C965C0 and C978F0 set it, update C96B60 tests and clears it")]
    public bool HasChanged;
}
