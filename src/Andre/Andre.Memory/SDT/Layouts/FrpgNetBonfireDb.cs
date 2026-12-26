using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetBonfireDb. State of the sculptor's idols, kept apart for the own world and the world of a host</summary>
[GameClass("NS_SPRJ::FrpgNetBonfireDb", Vtable = 0x29B0D98, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct FrpgNetBonfireDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("76FBA0 and 76FA70 use this list when 832050 says the player is in the own world")]
    public nint OwnWorldIdolsAllocator;

    /// <summary>List of the idols of the player's own world (FrpgNetBonfireDbItem).</summary>
    [FieldOffset(0x28)]
    [Source("76EC30 writes it to the save, 76E0A0 checks each entry against BonfireWarpParam")]
    public nint OwnWorldIdolsHead;

    [FieldOffset(0x30)]
    [Source("76F460 empties the list until it is 0")]
    public long OwnWorldIdolCount;

    [FieldOffset(0x38)]
    [Source("76FBA0 and 76FA70 use this list when 832050 says the player is in another world")]
    public nint OtherWorldIdolsAllocator;

    /// <summary>List of the idols of a host's world, a leftover of multiplayer.</summary>
    [FieldOffset(0x40)]
    [Source("76F460 empties it, never written to the save")]
    public nint OtherWorldIdolsHead;

    [FieldOffset(0x48)]
    [Source("76F460 empties the list until it is 0")]
    public long OtherWorldIdolCount;
}
