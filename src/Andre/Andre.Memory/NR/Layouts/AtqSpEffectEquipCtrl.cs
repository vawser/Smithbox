using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::AtqSpEffectEquipCtrl</summary>
[GameClass("CS::AtqSpEffectEquipCtrl", Vtable = 0x2C1AB28, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct AtqSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment.</summary>
    [FieldOffset(0x28)]
    [Source("672700 hands over PlayerIns+670, 4FE790 stores it; 4FF6D0 reads the relics of slots 0 to 5 from it")]
    public ChrAsm* Equipment;

    /// <summary>The relics of all three players.</summary>
    [FieldOffset(0x30)]
    [Source("672700 hands over GameDataMan PartyRelics; 4FF6D0 reads slots 6 to 23 from it, six for each player")]
    public nint PartyRelics;

    /// <summary>The effects come from the relics of the whole party instead of the player's own.</summary>
    [FieldOffset(0x38)]
    [Source("C347D0 sets it on an expedition with others (66F250); 4FF6D0 then uses PartyRelics")]
    public bool IsUsingPartyRelics;

    [FieldOffset(0x40)]
    [Source("first member of the bit list at 48")]
    public nint ActiveFlagsAllocator;

    /// <summary>First of the bits that tell which effects of a slot are applied.</summary>
    [FieldOffset(0x48)]
    [Source("4FE790 makes 144 bits, six for each of the 24 slots; 4FEEB0 reads them")]
    public nint ActiveFlagsBegin;

    [FieldOffset(0x50)]
    [Source("end of the memory in use of the bit list")]
    public nint ActiveFlagsEnd;

    [FieldOffset(0x58)]
    [Source("vector end of storage")]
    public nint ActiveFlagsCapacityEnd;

    /// <summary>Number of bits in the list.</summary>
    [FieldOffset(0x60)]
    [Source("4FE790 raises it to 144")]
    public ulong ActiveFlagCount;
}
