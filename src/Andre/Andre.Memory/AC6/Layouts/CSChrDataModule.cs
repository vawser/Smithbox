using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrDataModule. AP (HP in the code) of the character, and where it comes from in the map</summary>
[GameClass("CS::CSChrDataModule", Vtable = 0x38067B8, Size = 0x390)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x390)]
public unsafe struct CSChrDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character's part in the map file; empty when it wasn't placed by one.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 829160 builds it in place; 82B1C0 fills it from MsbResource and MsbPartIndex")]
    public CSMsbPartsEne MsbPart;

    /// <summary>The loaded map file (MSB) the character was placed by.</summary>
    [FieldOffset(0x70)]
    [Source("function 82B1C0 stores it, 829160 clears it")]
    public nint MsbResource;

    /// <summary>Not named yet. Seen: passed as r8 to 1546960 sets up or destroys CS::CSMsbPartsEne; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Index of the character's part in its map file; -1 when it wasn't placed by one.</summary>
    [FieldOffset(0x80)]
    [Source("function 82B1C0 looks the part up in the MSB's enemy list with it (15579A0)")]
    public int MsbPartIndex;

    /// <summary>Same map as BlockId, in the form the game hands to its map functions.</summary>
    [FieldOffset(0x84)]
    [Source("82B1C0 copies BlockId into it (C4C450) and writes its bytes into the character's name as [area block region]")]
    public uint OwnBlockId;

    /// <summary>The map the character belongs to, as bytes: the highest byte is the area.</summary>
    [FieldOffset(0x88)]
    [Source("82B1C0 takes it from MsbResource, or from the part if it names another map; getter 829D30")]
    public uint BlockId;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 1219260; address passed as rcx to 72FFB0.</summary>
    [FieldOffset(0x90)]
    public byte Unk_90;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 14h; compared with 0.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Allocator of the AnimSound map.</summary>
    [FieldOffset(0x148)]
    [Source("DLMap: allocator at the start; constructor 829160")]
    public nint AnimSoundAllocator;

    /// <summary>Head node of the map of sound objects made by the character's animations.</summary>
    [FieldOffset(0x150)]
    [Source("829940 and 82ABC0 walk the map from it; 829160 creates it")]
    public nint AnimSoundHead;

    /// <summary>Number of sound objects in the AnimSound map.</summary>
    [FieldOffset(0x158)]
    [Source("std::map size behind the head, 829940 changes it")]
    public long AnimSoundCount;

    /// <summary>Allocator of the Sound list.</summary>
    [FieldOffset(0x160)]
    [Source("DLVector: allocator at the start; constructor 829160")]
    public nint SoundAllocator;

    /// <summary>First of the character's other sound objects.</summary>
    [FieldOffset(0x168)]
    [Source("DLVector of pointers: 829940 and 82A390 go from here to SoundEnd in steps of 8")]
    public nint SoundBegin;

    /// <summary>Address after the last Sound entry.</summary>
    [FieldOffset(0x170)]
    [Source("DLVector: end of the used entries; 829940 sets it back to SoundBegin")]
    public nint SoundEnd;

    /// <summary>Address after the last Sound entry there is room for.</summary>
    [FieldOffset(0x178)]
    [Source("DLVector: end of the buffer; constructor 829160")]
    public nint SoundCapacityEnd;

    [FieldOffset(0x180)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>CharaInitParam row the map gives the character; 0 is none.</summary>
    [FieldOffset(0x1B0)]
    [Source("82B1C0 takes it from the map part (18 of its enemy data, CharaInitID); 73A3A0 reads the CharaInitParam row with it")]
    public int CharaInitParamId;

    /// <summary>Talk script (ESD) the map gives the character.</summary>
    [FieldOffset(0x1B4)]
    [Source("82B1C0 takes it from the map part (10 of its enemy data, TalkID); 863570, the talk module's getter, returns it")]
    public int TalkId;

    /// <summary>Index of the platoon event the character belongs to in the map file; -1 is none.</summary>
    [FieldOffset(0x268)]
    [Source("82B1C0 stores what 82C580 finds: the event of type F (platoon) in the MSB whose 32 part indices contain this part")]
    public int PlatoonEventIndex;

    /// <summary>Animation the map starts the character with; -1 when there is none or it is over.</summary>
    [FieldOffset(0x26C)]
    [Source("82B1C0 takes it from the map part (38 of its enemy data, BackupEventAnimID); 80F8C0 sets it to -1 with a later animation")]
    public int BackupEventAnimId;

    /// <summary>Current AP.</summary>
    [FieldOffset(0x278)]
    [Source("setter 82C6A0 keeps it between 0 and MaxHp; debug text HP : [%d / %d] in 82BCA0")]
    public int Hp;

    /// <summary>Maximum AP with every bonus applied.</summary>
    [FieldOffset(0x27C)]
    [Source("setter 82AEC0; 82A460 works it out from BaseMaxHp and the special effects")]
    public int MaxHp;

    /// <summary>Maximum AP before special effects.</summary>
    [FieldOffset(0x280)]
    [Source("virtual 10 returns it to 82A460, which multiplies it with the rates of the special effects; 82B590 and 82B680 fill it")]
    public int BaseMaxHp;

    /// <summary>Current FP, left over from the Souls games; no energy of an AC.</summary>
    [FieldOffset(0x284)]
    [Source("setter 82B010 keeps it between 0 and MaxFp; debug text MP : [%d / %d] in 82BCA0")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x288)]
    [Source("setter 82B010 limits Fp to it; 82A530 works it out from BaseMaxFp")]
    public int MaxFp;

    /// <summary>Maximum FP before special effects.</summary>
    [FieldOffset(0x28C)]
    [Source("virtual 18 returns it to 82A530")]
    public int BaseMaxFp;

    /// <summary>Old stamina value of this module. The one the game uses is in CSStaminaModule.</summary>
    [FieldOffset(0x290)]
    [Source("setter 82B0D0 keeps it between -50 and MaxStamina; the debug text 82BCA0 takes the stamina from CSStaminaModule instead")]
    public float Stamina;

    /// <summary>Maximum of the old stamina value.</summary>
    [FieldOffset(0x294)]
    [Source("82A630 works it out from BaseMaxStamina and the special effects")]
    public float MaxStamina;

    /// <summary>Maximum of the old stamina value before special effects.</summary>
    [FieldOffset(0x298)]
    [Source("virtual 20 returns it to 82A630")]
    public float BaseMaxStamina;

    /// <summary>Not named yet. Seen: copied to CS::CSChrDataModule+29C; returned by 733980; returned by 82B730.</summary>
    [FieldOffset(0x2A0)]
    public uint Unk_2A0;

    /// <summary>Maximum AP used to raise the current AP when the maximum grows.</summary>
    [FieldOffset(0x2B0)]
    [Source("82A460 works out the maximum with the argument 1 and heals by as much as it has grown")]
    public int ExpectedMaxHp;

    /// <summary>Maximum FP used to raise the current FP when the maximum grows.</summary>
    [FieldOffset(0x2B4)]
    [Source("82A530 works it out from BaseMaxFp and raises Fp by as much as it has grown")]
    public int ExpectedMaxFp;

    /// <summary>Not named yet. Seen: passed as xmm0 to 743EB0; set to 0.</summary>
    [FieldOffset(0x2C0)]
    public uint Unk_2C0;

    /// <summary>Lowest AP while HasHpFloor is set.</summary>
    [FieldOffset(0x2C4)]
    [Source("setter 82C6A0 doesn't let Hp fall below it while HasHpFloor is set")]
    public int HpFloor;

    /// <summary>Lowest AP as a share of MaxHp, 0 to 1, while HasHpFloorRate is set.</summary>
    [FieldOffset(0x2C8)]
    [Source("setter 82C6A0 multiplies it with MaxHp for the lowest Hp while HasHpFloorRate is set")]
    public float HpFloorRate;

    /// <summary>Name of the character: that of its map part, with the map number behind it (UTF-16).</summary>
    [FieldOffset(0x358)]
    [Source("829B90 returns it; the string that starts at 350: text in place, or its address when NameCapacity is 8 or more")]
    public nint NameText;

    /// <summary>Number of letters in the name.</summary>
    [FieldOffset(0x368)]
    [Source("std::wstring length; 82AD20 needs more than 9 before it writes the number")]
    public long NameLength;

    /// <summary>Letters there is room for; from 8 on NameText is an address.</summary>
    [FieldOffset(0x370)]
    [Source("std::wstring capacity; 829B90 compares it with 8")]
    public long NameCapacity;

    /// <summary>Number in a name of the form c0000_0000; -1 is none.</summary>
    [FieldOffset(0x380)]
    [Source("82AD20 stores it and writes it with %04d over the seventh to tenth letter of the name")]
    public int NameNumber;

    /// <summary>
    /// Bit 0: IsNoDeath. AP stops at 1 (can't-die check 82A290 returns true while it is set; fall code 88E0B0 and 88E600 read it)<br/>
    /// Bit 1: IsNoDamage. Damage doesn't lower the AP (829720 ignores any loss of AP while it is set; 82A250)<br/>
    /// Bit 2: HasHpFloor. AP doesn't fall below HpFloor (setter 82C6A0 uses HpFloor while it is set)<br/>
    /// Bit 3: HasHpFloorRate. AP doesn't fall below HpFloorRate times MaxHp (setter 82C6A0 uses HpFloorRate while it is set)<br/>
    /// Bit 4: IsNoDeathByDebug. Debug switch: AP stops at 1 (can't-die check 82C2C0; debug text No Dead: %d in 82BCA0)<br/>
    /// Bit 5: IsNoDamageByDebug. Debug switch: hits do nothing (debug text No Damage: %d in 82BCA0; the damage code 877BE0 returns at once while it is set (82A1F0))<br/>
    /// Bit 7: IsNoFpConsume. FP can't go down (setter 82B010 ignores any decrease while it is set)<br/>
    /// </summary>
    [FieldOffset(0x384)]
    public byte Flags_384;
    public readonly bool IsNoDeath => (Flags_384 >> 0 & 1) != 0;
    public readonly bool IsNoDamage => (Flags_384 >> 1 & 1) != 0;
    public readonly bool HasHpFloor => (Flags_384 >> 2 & 1) != 0;
    public readonly bool HasHpFloorRate => (Flags_384 >> 3 & 1) != 0;
    public readonly bool IsNoDeathByDebug => (Flags_384 >> 4 & 1) != 0;
    public readonly bool IsNoDamageByDebug => (Flags_384 >> 5 & 1) != 0;
    public readonly bool IsNoFpConsume => (Flags_384 >> 7 & 1) != 0;

    /// <summary>Share of MaxHp the character had at the last entry of the play log.</summary>
    [FieldOffset(0x388)]
    [Source("756370 writes the play log ChrHpChanged when Hp divided by MaxHp is more than 0.1 away from it, then stores the new share")]
    public float LoggedHpRate;

    /// <summary>AP at the last entry of the play log.</summary>
    [FieldOffset(0x38C)]
    [Source("756370 stores Hp in it after writing the play log ChrHpChanged")]
    public int LoggedHp;
}
