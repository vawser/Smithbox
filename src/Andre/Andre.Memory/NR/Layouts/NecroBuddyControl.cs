using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNecroBuddyManImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. The three family spirits of one player.</summary>
[GameClass("CS::CSNecroBuddyManImpl+8", Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct NecroBuddyControl
{
    /// <summary>Handle of the player who owns the spirits.</summary>
    [FieldOffset(0x0)]
    [Source("384E70 stores it; 3874F0 looks up the player with it")]
    public ulong OwnerHandle;

    /// <summary>First spirit.</summary>
    [FieldOffset(0x10)]
    [Source("3861A0 makes it from PlayerCommonParam.revenantSummon1_BuddyParamId")]
    public NecroBuddySlot FirstSpirit;

    /// <summary>Second spirit.</summary>
    [FieldOffset(0x70)]
    [Source("3861A0 makes it from PlayerCommonParam.revenantSummon2_BuddyParamId")]
    public NecroBuddySlot SecondSpirit;

    /// <summary>Third spirit.</summary>
    [FieldOffset(0xD0)]
    [Source("3861A0 makes it from PlayerCommonParam.revenantSummon3_BuddyParamId")]
    public NecroBuddySlot ThirdSpirit;

    /// <summary>Access to the owner as a target.</summary>
    [FieldOffset(0x138)]
    [Source("384E70 and 3881E0 make it for the owner")]
    public CSChrInsHandleTargetAccessor* OwnerTarget;

    /// <summary>
    /// Bit 0: HadSpEffectState457. The owner had special effect state 457 at the last update; when that state ends, all spirits get their full HP (3874F0 stores whether the owner has a special effect with state 457; when it is set and the state is gone, all spirits get their full HP)<br/>
    /// Bit 1: IsFullHealRequested. All spirits get their full HP at the next update (3874F0 gives all spirits their full HP while it is set, then clears it)<br/>
    /// </summary>
    [FieldOffset(0x140)]
    public byte Flags_140;
    public readonly bool HadSpEffectState457 => (Flags_140 >> 0 & 1) != 0;
    public readonly bool IsFullHealRequested => (Flags_140 >> 1 & 1) != 0;
}
