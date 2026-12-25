using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::HeroSelectViewModel</summary>
[GameClass("CS::HeroSelectViewModel", Vtable = 0x2C484B8, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct HeroSelectViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Not named yet. Seen: set to the result of DDA5F0; compared with the result of DDA5F0; compared with 0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>True when the entry of the local player is in use</summary>
    [FieldOffset(0x18)]
    [Source("8D2930 sets it with the data of the player's own session member")]
    public bool HasLocalEntry;

    /// <summary>ID of the local player</summary>
    [FieldOffset(0x28)]
    [Source("8D2930 stores PlayerGameData PlayerId (20BE20)")]
    public int LocalPlayerId;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 998594.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Heroes chosen by the players of the session</summary>
    [FieldOffset(0x68)]
    [Source("8D2930 fills one entry of 18h bytes per player, found by platform id")]
    public nint PlayerEntries;

    /// <summary>End of the entries at PlayerEntries</summary>
    [FieldOffset(0x70)]
    [Source("end of the loop in 8D2930")]
    public nint PlayerEntriesEnd;

    /// <summary>End of the memory at PlayerEntries</summary>
    [FieldOffset(0x78)]
    [Source("8D2930 grows the list when the end reaches it")]
    public nint PlayerEntriesCapacity;
}
