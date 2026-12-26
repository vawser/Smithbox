using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrResistModule. Build-up of poison, terror, burn, enfeeblement and shock, in this order in every array. The code still calls them poison, disease, blood, curse and freeze.</summary>
[GameClass("NS_SPRJ::SprjChrResistModule", Vtable = 0x2A8D178, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjChrResistModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>What is left before the ailment starts, one entry for each ailment. It is filled again when it does.</summary>
    [FieldOffset(0x10)]
    [Source("BD9D30 takes the build-up of an effect off it; A00F60 turns SpEffectParam.stateInfo 2, 5, 6, 116 and 260 into the index 0 to 4; BDA460 lets it come back")]
    public fixed int Resist[5];

    /// <summary>Full resistance, to which Resist refills.</summary>
    [FieldOffset(0x24)]
    [Source("BDA570: base resistance times the rate plus the points")]
    public fixed int MaxResist[5];

    /// <summary>Recovery not yet added to Resist.</summary>
    [FieldOffset(0x38)]
    [Source("BDA460 keeps the part of the recovery below 1 here")]
    public fixed float RecoverRemainder[5];

    /// <summary>Ailments whose resistance was used up in this update: bit 0 poison, 1 terror, 2 burn, 3 enfeeblement, 4 shock.</summary>
    [FieldOffset(0x4C)]
    [Source("BD9D30 sets the bit of the ailment whose Resist is used up; BDA450 copies it into PreviousTriggeredAilments and clears it each update")]
    public uint TriggeredAilments;

    /// <summary>TriggeredAilments of the update before.</summary>
    [FieldOffset(0x50)]
    [Source("BDA450; HKS env 3041 GetStatusEffectTiming tests a bit in it (BDA010)")]
    public uint PreviousTriggeredAilments;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x54)]
    public byte Unk_54;
}
