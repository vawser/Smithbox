using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrSuperArmorModule. Super armor: a value of its own beside the ACS strain that keeps weak hits from interrupting the character</summary>
[GameClass("CS::CSChrSuperArmorModule", Vtable = 0x3826580, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrSuperArmorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Super armor that is left.</summary>
    [FieldOffset(0x10)]
    [Source("debug text 8F32D0 prints it as super armor durability; hit code 8F2C90 lowers it")]
    public float SuperArmor;

    /// <summary>Maximum, bonus included, of the last update.</summary>
    [FieldOffset(0x14)]
    [Source("update 8F30B0 compares it with the new maximum and stores that")]
    public float LastMaxSuperArmor;

    /// <summary>Extra super armor the current animation still has.</summary>
    [FieldOffset(0x18)]
    [Source("debug text 8F32D0 prints it as additional super armor durability; hit code 8F2C90 lowers the sum of both")]
    public float ExtraSuperArmor;

    /// <summary>Extra super armor the current animation gives.</summary>
    [FieldOffset(0x1C)]
    [Source("debug text 8F32D0 prints it as the limit of ExtraSuperArmor; time act event 305 sets both (8F2FA0)")]
    public float MaxExtraSuperArmor;

    /// <summary>Added to the character's base maximum.</summary>
    [FieldOffset(0x20)]
    [Source("function 8F29D0 adds it to the character's base value; update 8F30B0 fills it from the special effects")]
    public float MaxSuperArmorBonus;

    /// <summary>Time left before the value refills.</summary>
    [FieldOffset(0x24)]
    [Source("debug text 8F32D0 prints it as the wait before recovery; 8F2C90 restarts it on a hit, 8F30B0 counts it down")]
    public float RecoverTimer;

    /// <summary>Rate of the extra super armor the animation asks for; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("time act event 305 stores it (8F2FA0) and multiplies the extra super armor with it; 8F30B0 resets it to -1 each update")]
    public float ExtraSuperArmorRate;

    /// <summary>The super armor is broken; further hits don't lower it.</summary>
    [FieldOffset(0x30)]
    [Source("8F2C90 sets it on a break, 8F26D0 and 8F2F30 clear it with the refill")]
    public bool IsBroken;

    /// <summary>IsBroken of the frame before.</summary>
    [FieldOffset(0x31)]
    [Source("update 8F30B0 copies IsBroken into it")]
    public bool WasBroken;

    /// <summary>The current animation keeps the super armor broken, so recovery waits until it ends.</summary>
    [FieldOffset(0x33)]
    [Source("time act event 0 type 71 sets it (8F2F80); 8F30B0 keeps IsBroken while it is set, 8F326C clears it each frame")]
    public bool IsBreakHeldByAnim;

    /// <summary>Hits don't lower the super armor during this part of the animation.</summary>
    [FieldOffset(0x34)]
    [Source("time act event 0 type 146 sets it (8F2F70); 8F2C90 takes nothing off while it is set, 8F326C clears it each frame")]
    public bool IsSuperArmorDamageDisabled;
}
