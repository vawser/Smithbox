using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrDataModule. HP, posture, deathblows left, and where the character comes from in the map</summary>
[GameClass("NS_SPRJ::SprjChrDataModule", Vtable = 0x2A8BE18, Size = 0x260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct SprjChrDataModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character's part in the map file; its PartData is null when the character wasn't placed by one.</summary>
    [FieldOffset(0x10)]
    [Source("vtable of an embedded NS_SPRJ::SprjMsbPartsEne, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>The loaded map file (MSB) the character was placed by.</summary>
    [FieldOffset(0x58)]
    [Source("BD6880 stores it, BD5690 looks the part up in it")]
    public nint MsbResource;

    /// <summary>Not named yet. Seen: passed as r8 to 10A8C00 sets up or destroys NS_SPRJ::SprjMsbPartsEne; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Index of the character's part in its map file; -1 when it wasn't placed by one.</summary>
    [FieldOffset(0x68)]
    [Source("BD5690 uses it as the index in the MSB's part list")]
    public int MsbPartIndex;

    /// <summary>Index of the map block the MSB belongs to; -1 none.</summary>
    [FieldOffset(0x6C)]
    [Source("BD6880 gets it from the MSB through 82B130")]
    public int MsbBlockIndex;

    /// <summary>The map the character counts as being in, as bytes: the highest byte is the area.</summary>
    [FieldOffset(0x74)]
    [Source("BD6880 takes the map of the MSB; 10A8060 replaces it when the part names another map")]
    public uint BlockId;

    /// <summary>Talk script ID from the map file.</summary>
    [FieldOffset(0x7C)]
    [Source("BD6880 copies it from the part data of the map")]
    public int TalkId;

    /// <summary>Current HP. Kept between 0 and MaxHp, and at 1 while the character can't die.</summary>
    [FieldOffset(0x130)]
    [Source("HKS env 1000 GetHP reads it (5A9C80); BD64E0 sets it; state machine 1000 HP取得")]
    public int Hp;

    /// <summary>Maximum HP with special effects.</summary>
    [FieldOffset(0x134)]
    [Source("5A9E40 returns it; BD5EA0 stores the maximum with the effects there and BD64E0 keeps Hp below it")]
    public int MaxHp;

    /// <summary>Maximum HP before special effects.</summary>
    [FieldOffset(0x138)]
    [Source("BD6AE0 reads NpcParam.hp, BD6DC0 PlayerGameData; BD5EA0 works MaxHp out from it")]
    public int BaseMaxHp;

    /// <summary>Current FP; ninjutsu and spells of the older games used it.</summary>
    [FieldOffset(0x13C)]
    [Source("HKS env 2016 GetFP (613380); state machine 2016 MP取得")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x140)]
    [Source("BD6660 limits Fp to it")]
    public int MaxFp;

    /// <summary>Maximum FP before special effects.</summary>
    [FieldOffset(0x144)]
    [Source("BD6AE0 reads NpcParam.mp; BD5FF0 works MaxFp out from it")]
    public int BaseMaxFp;

    /// <summary>Posture left; the code calls it stamina. Full at MaxPosture, broken at 0 or below, so the bar on screen shows the part that is missing.</summary>
    [FieldOffset(0x148)]
    [Source("HKS env 1001 GetStamina (6135C0); hits lower it through BD4DE0 and BD6710; EMEVD and ESD read the same getter; state machine 1001 スタミナ取得")]
    public int Posture;

    /// <summary>Maximum posture with special effects.</summary>
    [FieldOffset(0x14C)]
    [Source("HKS env 2010 GetMaxStamina (751440); BD60F0 stores the maximum with effects; state machine 2010 最大スタミナ取得")]
    public int MaxPosture;

    /// <summary>Maximum posture before special effects.</summary>
    [FieldOffset(0x150)]
    [Source("BD6AE0 reads NpcParam.stamina, BD6DC0 PlayerGameData; BD60F0 works MaxPosture out from it")]
    public int BaseMaxPosture;

    /// <summary>Posture of the update before.</summary>
    [FieldOffset(0x154)]
    [Source("BD6F90 copies Posture into it")]
    public int PreviousPosture;

    /// <summary>Maximum posture of the update before.</summary>
    [FieldOffset(0x158)]
    [Source("BD6F90 copies MaxPosture into it")]
    public int PreviousMaxPosture;

    /// <summary>Posture recovery not yet added to Posture.</summary>
    [FieldOffset(0x15C)]
    [Source("A04850 keeps the part of the recovery below 1 here")]
    public float PostureRecoverRemainder;

    /// <summary>Maximum HP used to raise the current HP when the maximum grows; special effects that don't change the current HP are left out of it.</summary>
    [FieldOffset(0x160)]
    [Source("BD5EA0 computes the maximum a second time and heals by as much as it has grown")]
    public int ExpectedMaxHp;

    /// <summary>Maximum FP used to raise the current FP when the maximum grows.</summary>
    [FieldOffset(0x164)]
    [Source("BD5FF0 computes it from BaseMaxFp and raises Fp by as much as it has grown")]
    public int ExpectedMaxFp;

    /// <summary>Part of the maximum HP the last hit took, 0 to 1.</summary>
    [FieldOffset(0x16C)]
    [Source("BD6440 stores the HP damage of a hit divided by MaxHp")]
    public float LastHpDamageRate;

    /// <summary>HP damage taken in the last frame with a hit.</summary>
    [FieldOffset(0x170)]
    [Source("BD54D0 adds up the HP damage of the hits, starting over at the first hit of a frame")]
    public int HpDamageThisFrame;

    /// <summary>Posture damage taken in the last frame with any: from hits, and from its own attacks that hit, are guarded, deflected or parried.</summary>
    [FieldOffset(0x174)]
    [Source("BD5500 adds up the posture damage, starting over at the first in a frame; B6E6A0 calls it for the character that is hit, B69350 and B698D0 for the attacker (842790 reads AtkParam.directAtkStamDamage_Attacker and the two repel fields)")]
    public int PostureDamageThisFrame;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt16); address passed as r8 to 157A90.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>
    /// Bit 0: IsUnableToDie. HP stops at 1 (EMEVD entity function 750310 sets it; BD5DF0 tests it)<br/>
    /// Bit 1: IsHpLossDisabled. HP can't go down (BD4D40 and BD5DB0 refuse to lower the HP while it is set)<br/>
    /// Bit 2: IsNoDead. HP stops at 1, like IsUnableToDie (BD7D00 answers yes for it, as for the debug switch of the whole game; BD5DF0 asks that)<br/>
    /// Bit 3: IsDamageDisabled. Hits take no HP and count no deathblow. Posture damage still happens (BD64C0 sets it (A57710 through B6A890, for enemies other than the one chosen); B6E6A0 then skips the HP loss and the deathblow count (BD5CE0))<br/>
    /// Bit 4: IsPostureLossDisabled. Posture can't go down (BD6710 refuses to lower Posture while it is set)<br/>
    /// Bit 5: IsFpLossDisabled. FP can't go down (BD6660 refuses to lower Fp while it is set)<br/>
    /// Bit 6: WasHpDamaged. HP damage was taken in this frame (BD54D0 sets it at the first hit with HP damage; the update of the module clears it (BD6F7D))<br/>
    /// Bit 7: WasPostureDamaged. Posture damage was taken in this frame, from a hit or from an attack of its own that hit, was guarded, deflected or parried (BD5500 sets it at the first posture damage; the update of the module clears it (BD6F7D))<br/>
    /// </summary>
    [FieldOffset(0x228)]
    public byte Flags_228;
    public readonly bool IsUnableToDie => (Flags_228 >> 0 & 1) != 0;
    public readonly bool IsHpLossDisabled => (Flags_228 >> 1 & 1) != 0;
    public readonly bool IsNoDead => (Flags_228 >> 2 & 1) != 0;
    public readonly bool IsDamageDisabled => (Flags_228 >> 3 & 1) != 0;
    public readonly bool IsPostureLossDisabled => (Flags_228 >> 4 & 1) != 0;
    public readonly bool IsFpLossDisabled => (Flags_228 >> 5 & 1) != 0;
    public readonly bool WasHpDamaged => (Flags_228 >> 6 & 1) != 0;
    public readonly bool WasPostureDamaged => (Flags_228 >> 7 & 1) != 0;

    /// <summary>Posture that came back in this update.</summary>
    [FieldOffset(0x22C)]
    [Source("A04850 stores what it adds; debug text BD7630")]
    public int PostureRecovered;

    /// <summary>Posture that comes back per second.</summary>
    [FieldOffset(0x230)]
    [Source("A04850 stores the speed; debug text BD7630")]
    public int PostureRecoverSpeed;

    /// <summary>Posture up to which a lost part can be regained.</summary>
    [FieldOffset(0x258)]
    [Source("BD6710 lowers it by 20% of the posture a hit takes and by all of any other loss; BD62D0 (time act) turns a part of what is above Posture back into posture")]
    public int RegainablePosture;

    /// <summary>Deathblows still needed to kill the character. HP can't reach 0 while it is above 0. The full number is NpcParam.ninsatuNum (BD5830).</summary>
    [FieldOffset(0x25C)]
    [Source("ESD function 121, AI Lua GetNinsatsuNum and the text \"NinsatsuNum\" read it (BD5870); B6E6A0 lowers it by 1 for a deathblow")]
    public int DeathblowsLeft;
}
