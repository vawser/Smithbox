using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrToughnessModule. Its size isn't known: the struct ends at the last field found. Poise: how much the character withstands before a hit staggers it</summary>
[GameClass("CS::CSChrToughnessModule", Vtable = 0x2A40BC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E)]
public unsafe struct CSChrToughnessModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Current poise.</summary>
    [FieldOffset(0x10)]
    [Source("update 487490 clamps it to the row's minimum and maximum")]
    public float Toughness;

    /// <summary>Poise of the frame before.</summary>
    [FieldOffset(0x14)]
    [Source("update 487490 copies Toughness into it")]
    public float PreviousToughness;

    /// <summary>Maximum poise.</summary>
    [FieldOffset(0x18)]
    [Source("update 487490 computes it from the base value and the ToughnessParam row")]
    public float MaxToughness;

    /// <summary>ToughnessParam row of the current animation; 0 outside a poise window.</summary>
    [FieldOffset(0x1C)]
    [Source("update 487490 and 487150 look ToughnessParam up with it")]
    public int ToughnessParamId;

    /// <summary>Time in seconds left before poise refills.</summary>
    [FieldOffset(0x20)]
    [Source("a hit sets it, the update counts it down and refills Toughness at 0")]
    public float RecoverTimer;

    /// <summary>Multiplier for the poise damage taken.</summary>
    [FieldOffset(0x24)]
    [Source("function 487230 multiplies the poise damage by it; the poise time act event sets it")]
    public float DamageRate;

    /// <summary>The current animation has a poise window.</summary>
    [FieldOffset(0x28)]
    [Source("the poise time act event sets it, 487460 clears it")]
    public bool IsToughnessWindow;

    /// <summary>IsToughnessWindow of the frame before.</summary>
    [FieldOffset(0x29)]
    [Source("update 487490 compares it with IsToughnessWindow to find the window's start and end")]
    public bool WasToughnessWindow;

    /// <summary>Poise is broken.</summary>
    [FieldOffset(0x2A)]
    [Source("function 487230 sets it when Toughness falls to 0 or below")]
    public bool IsBroken;

    /// <summary>IsBroken of the frame before.</summary>
    [FieldOffset(0x2B)]
    [Source("update 487490 copies IsBroken into it")]
    public bool WasBroken;

    [FieldOffset(0x2D)]
    public byte Unk_2D;
}
