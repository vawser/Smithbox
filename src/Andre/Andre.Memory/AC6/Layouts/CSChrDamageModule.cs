using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrDamageModule. Takes hits and works out their damage and their impact (ACS strain)</summary>
[GameClass("CS::CSChrDamageModule", Vtable = 0x38147F0, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct CSChrDamageModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the Attack list.</summary>
    [FieldOffset(0x10)]
    [Source("DLVector: allocator at the start, constructor 868650 reserves room with it")]
    public nint AttackAllocator;

    /// <summary>First entry of the character's running attacks.</summary>
    [FieldOffset(0x18)]
    [Source("DLVector of 72-byte entries: 86BD80 goes through them and asks DmgMan for each attack")]
    public nint AttackBegin;

    /// <summary>Address after the last used Attack entry.</summary>
    [FieldOffset(0x20)]
    [Source("DLVector: end of the used entries, 86BD80 divides the distance to AttackBegin by 72")]
    public nint AttackEnd;

    /// <summary>Address after the last Attack entry there is room for.</summary>
    [FieldOffset(0x28)]
    [Source("DLVector: end of the buffer")]
    public nint AttackCapacityEnd;

    /// <summary>Allocator of the FadingSfx list.</summary>
    [FieldOffset(0x30)]
    [Source("DLVector: allocator at the start, 87A600 grows the list with it")]
    public nint FadingSfxAllocator;

    /// <summary>First of the visual effects of ended attacks that are fading out.</summary>
    [FieldOffset(0x38)]
    [Source("DLVector of 768-byte entries: 8740D0 adds the effect of an attack that ends, 8715D0 adds the frame time at 4 of each entry, fades it with what is left and removes it after 1 second")]
    public nint FadingSfxBegin;

    /// <summary>Address after the last FadingSfx entry.</summary>
    [FieldOffset(0x40)]
    [Source("DLVector: end of the used entries, 8715D0 lowers it by 768")]
    public nint FadingSfxEnd;

    /// <summary>Address after the last FadingSfx entry there is room for.</summary>
    [FieldOffset(0x48)]
    [Source("DLVector: end of the buffer")]
    public nint FadingSfxCapacityEnd;

    /// <summary>AP the character had when it took the periodic damage that is passed on; 0 when 1 was left and it can't die.</summary>
    [FieldOffset(0xA8)]
    [Source("86B370 stores the smallest AP the linked character may have here, 86B7F0 hands it on")]
    public int LinkedDamageHp;

    /// <summary>AP change by special effects in this update: negative takes AP.</summary>
    [FieldOffset(0xAC)]
    [Source("86B370 stores the AP change the special effects ask for (966C30), or all AP when the character is to die, and adds it to Hp; 86B670 and 86B7F0 go on only while it isn't 0")]
    public int PeriodicHpChange;

    /// <summary>AP the character had before PeriodicHpChange was added.</summary>
    [FieldOffset(0xB0)]
    [Source("86B370 keeps the AP from before the periodic damage here")]
    public int HpBeforePeriodicDamage;

    /// <summary>A periodic damage waits for its second step.</summary>
    [FieldOffset(0xB8)]
    [Source("86B370 sets it at its end, 86B670 tests it")]
    public bool HasPeriodicDamage;

    /// <summary>Copy of a hit that is worked out later; 0 is none.</summary>
    [FieldOffset(0xC0)]
    [Source("879660 allocates 2B0 bytes and copies the hit into them when it isn't to be worked out yet; 86F8F0 takes it")]
    public nint DelayedHit;

    /// <summary>ACS strain: the impact the character has taken. At the threshold it is staggered.</summary>
    [FieldOffset(0xC8)]
    [Source("constructor 868A60; 869800 adds each hit to it, 86D170 returns its sum, which the debug text 82BCA0 calls accumulated impact and 73B1D0 divides by the threshold of DamageLevelConvThresholdParam")]
    public CSAccumulatedImpact AccumulatedImpact;

    /// <summary>Second count of the same impacts. Pulse Armor doesn't reset it.</summary>
    [FieldOffset(0x140)]
    [Source("constructor 868A60; 869800 adds the same hits to it, 871A90 lets it decay like the first; 86EF10, called by the Pulse Armor 8A20B0, clears only the first")]
    public CSAccumulatedImpact AccumulatedImpact2;

    /// <summary>Seconds of full EN left before the ACS strain falls by the curve for full EN.</summary>
    [FieldOffset(0x1B8)]
    [Source("871A90 counts it down while EN is full and else sets it to TentativePlayerParam.residualImpactSubSpeed_EnMaxSwitchWaitTimeSec; B67E20 takes another decay curve at 0")]
    public float ImpactDecayWaitTimer;

    /// <summary>Seconds since the last hit, which the ACS strain's decay depends on.</summary>
    [FieldOffset(0x1BC)]
    [Source("871A90 adds the frame time; 86E930 sets it to 0 on a hit, but for a player's ricochet only if TentativePlayerParam.IsRicochetNoResetResidualImpactSubTimer is off")]
    public float TimeSinceHit;

    /// <summary>The character is staggered.</summary>
    [FieldOffset(0x1C0)]
    [Source("870B40 hands it over (86F000), together with the lock of both impact counts")]
    public bool IsStaggered;

    /// <summary>How many times the character was staggered in a row.</summary>
    [FieldOffset(0x1C4)]
    [Source("86F000 adds 1 when IsStaggered goes on; 871A90 clears it when StaggerCountResetTimer runs out")]
    public int StaggerCount;

    /// <summary>Seconds left before StaggerCount goes back to 0.</summary>
    [FieldOffset(0x1C8)]
    [Source("86F000 sets it to GameSystemParam.DamageLevel_LevelUpCountResetTimeSec; 871A90 counts it down while the character isn't staggered")]
    public float StaggerCountResetTimer;

    /// <summary>Points collected while the character is hit without a chance to act.</summary>
    [FieldOffset(0x1D0)]
    [Source("8698F0 adds the hit's points and compares the sum with EnemyCommonParam.endPermanentStunStateValue (the player has one of its own); 86B210 clears it")]
    public int StunlockValue;

    /// <summary>The character breaks out of being hit without a chance to act.</summary>
    [FieldOffset(0x1D4)]
    [Source("8698F0 sets it when StunlockValue reaches the limit; 86B210 clears it")]
    public bool IsStunlockBroken;

    /// <summary>Hits do the extra damage for a staggered target (direct hit).</summary>
    [FieldOffset(0x1D8)]
    [Source("870C20 stores it for the behaviour code (812A40); 86E540 returns true for it, as it does while DisableTimer of the ACS strain runs, and the damage code BA4E50 then applies AtkParam.staggerCriticalRate_Phys and its counterparts")]
    public bool TakesStaggerDamage;

    /// <summary>Share of the maximum AP the last damage took, 0 to 1.</summary>
    [FieldOffset(0x1E0)]
    [Source("function 87AB00 divides the damage by MaxHp and caps it at 1")]
    public float LastDamageRate;

    /// <summary>Direction of the last hit.</summary>
    [FieldOffset(0x1F0)]
    [Source("870780 copies it from the hit; 86B030 turns it into an angle")]
    public Vector4 HitDirection;

    /// <summary>Allocator of the HitInterval map.</summary>
    [FieldOffset(0x208)]
    [Source("std::map: allocator at the start, 871A90 walks the tree")]
    public nint HitIntervalAllocator;

    /// <summary>Head node of the map that says for how long an attacker's attack can't hit again.</summary>
    [FieldOffset(0x210)]
    [Source("std::map: 871A90 counts the time at 20 of each node down and removes it at 0")]
    public nint HitIntervalHead;

    /// <summary>Number of entries in the HitInterval map.</summary>
    [FieldOffset(0x218)]
    [Source("std::map: number of nodes, 87BD20 lowers it")]
    public long HitIntervalCount;

    /// <summary>Bit 0: IsOverkilled. The last hit did far more damage than was needed to kill (877BE0 sets it when a deadly hit does at least 1.5 times MaxHp)</summary>
    [FieldOffset(0x224)]
    public byte Flags_224;
    public readonly bool IsOverkilled => (Flags_224 >> 0 & 1) != 0;

    /// <summary>Damage shown on the screen, added up over the last hits.</summary>
    [FieldOffset(0x228)]
    [Source("869AB0 adds the damage, at most 99999, and returns the sum for the display; 871A90 clears it")]
    public int ShownDamage;

    /// <summary>Seconds left before ShownDamage starts from 0 again.</summary>
    [FieldOffset(0x22C)]
    [Source("869AB0 sets it to MenuParam.FE_ShowDamageAccumulationTimeSec; 871A90 counts it down")]
    public float ShownDamageTimer;

    /// <summary>Handle of the character that shares this one's damage; -1 is none.</summary>
    [FieldOffset(0x230)]
    [Source("86B370 and 86B7F0 look the character up with it to pass periodic damage on; starts as -1")]
    public ulong LinkedDamageHandle;

    /// <summary>Debug: farthest distance the current attack has reached.</summary>
    [FieldOffset(0x238)]
    [Source("86BD80 keeps the largest reach of the running attacks; the debug text 873A70 prints it as the farthest distance the attack reaches from where the animation started")]
    public float AttackDebugDistance;

    /// <summary>Debug: farthest point the current attack has reached.</summary>
    [FieldOffset(0x240)]
    [Source("86BD80 stores the point that belongs to AttackDebugDistance")]
    public Vector4 AttackDebugPosition;

    /// <summary>Debug: where the character stood when its animation last changed.</summary>
    [FieldOffset(0x250)]
    [Source("86BD80 measures AttackDebugDistance from it")]
    public Vector4 AttackDebugOrigin;
}
