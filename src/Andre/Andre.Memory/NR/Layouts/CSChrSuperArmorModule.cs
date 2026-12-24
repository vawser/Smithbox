using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrSuperArmorModule. Its size isn't known: the struct ends at the last field found. Stance: the hidden value that breaks and opens an enemy to a critical hit</summary>
[GameClass("CS::CSChrSuperArmorModule", Vtable = 0x2C14430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrSuperArmorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    [Source("state machine 400 SA取得")]
    public float SuperArmor;

    /// <summary>Maximum, bonus included, of the last update.</summary>
    [FieldOffset(0x14)]
    [Source("function 48E720 compares it with the new maximum each update and stores that")]
    public float LastMaxSuperArmor;

    /// <summary>Added to the character's base maximum.</summary>
    [FieldOffset(0x18)]
    [Source("function 48D7F0 (state machine 402) adds it to the character's base value")]
    public float MaxSuperArmorBonus;

    /// <summary>Time left before the value refills.</summary>
    [FieldOffset(0x1C)]
    [Source("function 48E720 counts it down and refills SuperArmor when it runs out; 48D5F0 and 48E3C0 restart it on a hit")]
    public float RecoverTimer;

    /// <summary>The stance is broken; further hits don't lower it.</summary>
    [FieldOffset(0x20)]
    [Source("function 48E3C0 sets it on a break, 48D3E0 clears it with the refill")]
    public bool IsBroken;

    /// <summary>IsBroken of the frame before.</summary>
    [FieldOffset(0x21)]
    [Source("function 48E720 copies IsBroken into it each update")]
    public bool WasBroken;

    /// <summary>The current animation keeps the stance broken, so recovery waits until it ends.</summary>
    [FieldOffset(0x22)]
    [Source("time act event 0 type 71 sets it; 48E720 keeps IsBroken while it is set and clears it each update")]
    public bool IsBreakHeldByAnim;

    /// <summary>First of a chain of extra stance values that special effects give; each breaks on its own.</summary>
    [FieldOffset(0x28)]
    [Source("48D410 adds or updates an entry for a special effect with SpEffectParam.subSa (state info 610 to 618), 48D4F0 lowers it by the stance damage")]
    public nint SubStanceList;
}
