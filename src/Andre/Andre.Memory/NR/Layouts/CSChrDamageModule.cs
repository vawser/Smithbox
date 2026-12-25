using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrDamageModule. Its size isn't known: the struct ends at the last field found. Takes hits and works out their damage</summary>
[GameClass("CS::CSChrDamageModule", Vtable = 0x2C11710)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSChrDamageModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the Attack list.</summary>
    [FieldOffset(0x10)]
    [Source("DLVector: allocator at the start, 42F770 reserves room with it")]
    public nint AttackAllocator;

    /// <summary>First entry of the character's running attacks.</summary>
    [FieldOffset(0x18)]
    [Source("DLVector of 16-byte entries: number of the attack in DmgManImp, a bool and the time act event that made it (4341D0)")]
    public nint AttackBegin;

    /// <summary>Address after the last used Attack entry.</summary>
    [FieldOffset(0x20)]
    [Source("DLVector: end of the used entries")]
    public nint AttackEnd;

    /// <summary>Address after the last Attack entry there is room for.</summary>
    [FieldOffset(0x28)]
    [Source("DLVector: end of the buffer")]
    public nint AttackCapacityEnd;

    /// <summary>HP the character had when it took the periodic damage that is passed on; 0 when 1 HP was left and it can't die.</summary>
    [FieldOffset(0x30)]
    [Source("431B30 stores the character's HP here before the periodic damage; 4326A0 hands it with the damage to the linked character")]
    public int LinkedDamageHp;

    /// <summary>HP change by special effects in this update: negative takes HP, positive heals.</summary>
    [FieldOffset(0x34)]
    [Source("431B30 stores the HP change the special effects ask for in this update (506EC0) and adds it to Hp, and takes their owner as attacker only when it is below 0; 432070 hands a loss with its sign turned to the Joint module")]
    public int PeriodicHpChange;

    /// <summary>HP change for the linked character in this update: negative takes HP.</summary>
    [FieldOffset(0x38)]
    [Source("431B30 stores the part of the special effects' HP change that is meant for the linked character (506EC0); 4326A0 turns the sign and passes it on as damage")]
    public int LinkedHpChange;

    /// <summary>HP change by the replayed attacks of the Jamais Vu effect in this update: negative takes HP.</summary>
    [FieldOffset(0x3C)]
    [Source("431B30 stores it from the special effects' results (506EC0); 432070 turns the sign and sends it to the character's recorder in CSJamaisVuManImpl with JamaisVuAttribute")]
    public int JamaisVuHpChange;

    /// <summary>Special effects have just killed the character.</summary>
    [FieldOffset(0x40)]
    [Source("431B30 sets it when the periodic damage brings Hp to 0; 432070 then starts the death")]
    public bool IsKilledByEffect;

    /// <summary>The effect in which the character's runes leave the body starts after the death by a special effect.</summary>
    [FieldOffset(0x41)]
    [Source("431B30 sets it for a deadly special effect unless another effect is about to bring the character back (505780); 432070 then has 3D5310 start a ChrSoulEatSlot (4B3C40)")]
    public bool StartsSoulEat;

    /// <summary>Special attribute of JamaisVuHpChange.</summary>
    [FieldOffset(0x42)]
    [Source("431B30 stores it beside JamaisVuHpChange; 432070 sends both on")]
    public byte JamaisVuAttribute;

    /// <summary>HP the special effects gave the character in this update.</summary>
    [FieldOffset(0x44)]
    [Source("431B30 stores HP after the special effects minus HP before, less the part the results name; 432070 hands it to the Joint module when it is above 0")]
    public int PeriodicHpGain;

    [FieldOffset(0x48)]
    [Source("state machine 1119 攻撃方向取得")]
    public sbyte AttackDirection;

    [FieldOffset(0x4C)]
    [Source("state machine 1120 部位グループ取得")]
    public uint HitPartsGroup;

    /// <summary>Share of the maximum HP the last damage took, 0 to 1.</summary>
    [FieldOffset(0x50)]
    [Source("same use as in ER, function 4408E0")]
    public float LastDamageRate;

    /// <summary>Direction of the last hit.</summary>
    [FieldOffset(0x60)]
    [Source("function 4381F0 copies it from the hit")]
    public Vector4 HitDirection;

    /// <summary>Knockback distance in metres the last hit asks for, before anything the character does against it.</summary>
    [FieldOffset(0x70)]
    [Source("inferred: 439E80 stores the blowingCorrection of the hit's AtkParam row times 0.01, or 0 without a row; time act code 403100 clears it")]
    public float KnockBackDistance;

    /// <summary>
    /// Bit 2: JamaisVuDamage (state machine 397 ジャメヴュダメージが発生したか)<br/>
    /// Bit 3: LinkDamage (state machine 1013 リンクダメージが発生したか)<br/>
    /// </summary>
    [FieldOffset(0x78)]
    public byte Flags_78;
    public readonly bool JamaisVuDamage => (Flags_78 >> 2 & 1) != 0;
    public readonly bool LinkDamage => (Flags_78 >> 3 & 1) != 0;

    /// <summary>Debug: farthest distance the current attack has reached.</summary>
    [FieldOffset(0x7C)]
    [Source("432790 keeps the largest reach (532070) of the running attacks; 4341D0 clears it for a new attack")]
    public float AttackDebugDistance;

    /// <summary>Debug: farthest point the current attack has reached.</summary>
    [FieldOffset(0x80)]
    [Source("432790 stores the point that belongs to AttackDebugDistance and draws it")]
    public Vector4 AttackDebugPosition;

    /// <summary>Debug: where the character stood when its animation last changed; the reach of an attack is measured from here.</summary>
    [FieldOffset(0x90)]
    [Source("433E80 stores the character's position (466470) when 403100 passes an event to the behaviour graph; 432790 measures and draws AttackDebugDistance from it")]
    public Vector4 AttackDebugOrigin;

    /// <summary>Debug: draw how far the current attack has reached.</summary>
    [FieldOffset(0xA0)]
    [Source("432790 draws AttackDebugPosition only while it is set")]
    public bool DrawsAttackDistance;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +28 (Float32); points to an object: reads its +30 (Float32).</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +28 (Float32); points to an object: reads its +C (Float32); points to an object: reads its +10 (Float32).</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (Float32); points to an object: reads its +1C (UInt8); points to an object: reads its +8 (Float32).</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
