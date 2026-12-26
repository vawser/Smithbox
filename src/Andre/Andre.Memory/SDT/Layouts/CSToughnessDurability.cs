using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSToughnessDurability. Toughness that hits wear down</summary>
[GameClass("NS_SPRJ::CSToughnessDurability", Vtable = 0x2A8F660, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSToughnessDurability
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character it belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("BE5E60 takes the special effects and action flags from it")]
    public ChrIns* Owner;

    /// <summary>Toughness left.</summary>
    [FieldOffset(0x10)]
    [Source("debug text \"強靭度\" (BE6230)")]
    public float Toughness;

    /// <summary>Toughness of the update before.</summary>
    [FieldOffset(0x14)]
    [Source("the update copies Toughness into it")]
    public float PreviousToughness;

    /// <summary>Seconds until the toughness is full again.</summary>
    [FieldOffset(0x18)]
    [Source("BE5BF0 starts it at a hit with toughness damage and BE5D90 at other times: GameSystemParam.BaseToughnessRecoverTime times the character's correction (BE61A0, 845A70)")]
    public float RecoverTimer;

    /// <summary>Factor of the full toughness: above 1 makes the character harder to stagger. 1 outside the actions that give toughness.</summary>
    [FieldOffset(0x1C)]
    [Source("BE5D70 stores ToughnessParam.correctionRate times toughnessCorrectRate of the weapon or Magic row for the toughness time act event (B57190, BE5120); BE51E0 sets 1 outside it; BE6490 multiplies the full toughness by it; debug text (BE6230)")]
    public float ToughnessCorrectionRate;

    /// <summary>Toughness is used up.</summary>
    [FieldOffset(0x20)]
    [Source("set when Toughness is used up")]
    public bool IsBroken;

    /// <summary>IsBroken of the update before.</summary>
    [FieldOffset(0x21)]
    [Source("the update copies IsBroken into it")]
    public bool WasBroken;

    /// <summary>Toughness broke during the toughness part of the animation.</summary>
    [FieldOffset(0x22)]
    [Source("BE5BF0 sets it while IsToughnessWindow is set")]
    public bool IsBrokenInWindow;
}
