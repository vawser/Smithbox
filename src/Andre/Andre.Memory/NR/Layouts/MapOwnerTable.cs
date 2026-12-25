using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSessionManagerImp points to at 0x30. It has no vtable, so the game doesn't tell its name. Which player of the session looks after each map block</summary>
[GameClass("CS::CSSessionManagerImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x69)]
public unsafe struct MapOwnerTable
{
    [FieldOffset(0x0)]
    [Source("first member of the map DD5A30 adds to")]
    public nint OwnersAllocator;

    /// <summary>Map from a map block to the user ID of its owner.</summary>
    [FieldOffset(0x8)]
    [Source("DD5A30 stores the user ID for a map block here, DD45B0 looks one up")]
    public nint OwnersHead;

    [FieldOffset(0x10)]
    [Source("DD5A30 stops adding at 192")]
    public long OwnerCount;

    [FieldOffset(0x18)]
    [Source("first member of the second map DD5A30 adds to")]
    public nint OwnMapsAllocator;

    /// <summary>The map blocks the player owns.</summary>
    [FieldOffset(0x20)]
    [Source("DD5A30 adds the map block here too when the owner is the player, the event test 5A3F00 searches it")]
    public nint OwnMapsHead;

    [FieldOffset(0x28)]
    [Source("DD5A30 stops adding at 192")]
    public long OwnMapCount;

    [FieldOffset(0x30)]
    [Source("first member of the list DD5050 empties")]
    public nint PlayerMapsAllocator;

    /// <summary>List of the players with the map blocks each has loaded.</summary>
    [FieldOffset(0x38)]
    [Source("DD46F0 adds a map block to the player's own entry, DD4530 looks a player up")]
    public nint PlayerMapsHead;

    [FieldOffset(0x40)]
    [Source("DD5050 clears it with the list")]
    public long PlayerMapsCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>The owners or the loaded map blocks have changed.</summary>
    [FieldOffset(0x68)]
    [Source("set by DD4520, DD46F0, DD5050 and DD7CE0, which change the owners or the loaded map blocks")]
    public bool HasChanged;
}
