using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrSuperArmorModule. Its size isn't known: the struct ends at the last field found. Stance: the hidden value that breaks and opens an enemy to a critical hit</summary>
[GameClass("CS::CSChrSuperArmorModule", Vtable = 0x2A3FC58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x23)]
public unsafe struct CSChrSuperArmorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    [Source("state machine 400 SA取得")]
    public float SuperArmor;

    /// <summary>Maximum, bonus included, of the last update.</summary>
    [FieldOffset(0x14)]
    [Source("function 47EC10 compares it with the new maximum each update and stores that")]
    public float LastMaxSuperArmor;

    /// <summary>Added to the character's base maximum.</summary>
    [FieldOffset(0x18)]
    [Source("function 47E300 (state machine 402) adds it to the character's base value")]
    public float MaxSuperArmorBonus;

    /// <summary>Time left before the value refills.</summary>
    [FieldOffset(0x1C)]
    [Source("function 47EC10 counts it down and refills SuperArmor when it runs out; 47E0F0 and 47E930 restart it on a hit")]
    public float RecoverTimer;

    /// <summary>The stance is broken; further hits don't lower it.</summary>
    [FieldOffset(0x20)]
    [Source("function 47E930 sets it on a break, 47E0A0 clears it with the refill")]
    public bool IsBroken;

    /// <summary>IsBroken of the frame before.</summary>
    [FieldOffset(0x21)]
    [Source("function 47EC10 copies IsBroken into it each update")]
    public bool WasBroken;

    /// <summary>The current animation keeps the stance broken, so recovery waits until it ends.</summary>
    [FieldOffset(0x22)]
    [Source("time act event 0 type 71 sets it; 47EC10 keeps IsBroken while it is set and clears it each update")]
    public bool IsBreakHeldByAnim;
}
