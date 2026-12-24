using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrToughnessModule. Its size isn't known: the struct ends at the last field found. Poise: how much the character withstands before a hit staggers it</summary>
[GameClass("CS::CSChrToughnessModule", Vtable = 0x2C14C90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E)]
public unsafe struct CSChrToughnessModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Current poise.</summary>
    [FieldOffset(0x10)]
    [Source("update 497C20 clamps it to the row's minimum and maximum")]
    public float Toughness;

    /// <summary>Poise of the frame before.</summary>
    [FieldOffset(0x14)]
    [Source("update 497C20 copies Toughness into it")]
    public float PreviousToughness;

    /// <summary>Maximum poise.</summary>
    [FieldOffset(0x18)]
    [Source("update 497C20 computes it from the base value and the ToughnessParam row")]
    public float MaxToughness;

    /// <summary>ToughnessParam row of the current animation; 0 outside a poise window.</summary>
    [FieldOffset(0x1C)]
    [Source("update 497C20 looks the row up with it (EA3BC0)")]
    public int ToughnessParamId;

    /// <summary>Time in seconds left before poise refills.</summary>
    [FieldOffset(0x20)]
    [Source("a hit sets it, the update counts it down and refills Toughness at 0")]
    public float RecoverTimer;

    /// <summary>Multiplier for the poise damage taken.</summary>
    [FieldOffset(0x24)]
    [Source("function 497AE0 multiplies the poise damage by it; the poise time act event sets it")]
    public float DamageRate;

    /// <summary>The current animation has a poise window.</summary>
    [FieldOffset(0x28)]
    [Source("update 497C20 clears ToughnessParamId when it has just ended")]
    public bool IsToughnessWindow;

    /// <summary>IsToughnessWindow of the frame before.</summary>
    [FieldOffset(0x29)]
    [Source("update 497C20 compares it with IsToughnessWindow to find the window's start and end")]
    public bool WasToughnessWindow;

    /// <summary>Poise is broken.</summary>
    [FieldOffset(0x2A)]
    [Source("function 497AE0 sets it when Toughness falls to 0 or below")]
    public bool IsBroken;

    /// <summary>IsBroken of the frame before.</summary>
    [FieldOffset(0x2B)]
    [Source("update 497C20 copies IsBroken into it")]
    public bool WasBroken;

    /// <summary>The maximum has to be computed again.</summary>
    [FieldOffset(0x2D)]
    [Source("update 497C20 computes MaxToughness only while it is set and clears it; mounting (485B10) sets it")]
    public bool IsMaxToughnessDirty;
}
