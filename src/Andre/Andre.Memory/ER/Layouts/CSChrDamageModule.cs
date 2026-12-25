using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrDamageModule. Takes hits and works out their damage</summary>
[GameClass("CS::CSChrDamageModule", Vtable = 0x2A3BA90, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSChrDamageModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the Attack list.</summary>
    [FieldOffset(0x10)]
    [Source("DLVector: allocator at the start, 43FC10 reserves room with it")]
    public nint AttackAllocator;

    /// <summary>First entry of the character's running attacks.</summary>
    [FieldOffset(0x18)]
    [Source("DLVector of 16-byte entries: number of the attack in DmgManImp, a bool and the time act event that made it (4467A0)")]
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
    [Source("4413B0 stores the character's HP here before the periodic damage; 4417B0 hands it with the damage to the linked character")]
    public int LinkedDamageHp;

    /// <summary>HP change by special effects in this update: negative takes HP, positive heals.</summary>
    [FieldOffset(0x34)]
    [Source("4413B0 stores the HP change the special effects ask for in this update (4F8BB0) and adds it to Hp; 4417B0 turns the sign and passes it to the linked character as damage")]
    public int PeriodicHpChange;

    /// <summary>Special effects have just killed the character.</summary>
    [FieldOffset(0x38)]
    [Source("4413B0 sets it when the periodic damage brings Hp to 0; 4417B0 then starts the death")]
    public bool IsKilledByEffect;

    /// <summary>The effect in which the character's runes leave the body starts after the death by a special effect.</summary>
    [FieldOffset(0x39)]
    [Source("4413B0 sets it for a deadly special effect unless another effect is about to bring the character back (4F7C30); 4417B0 then has 3F56E0 start a ChrSoulEatSlot")]
    public bool StartsSoulEat;

    [FieldOffset(0x3C)]
    [Source("state machine 1119 攻撃方向取得")]
    public sbyte AttackDirection;

    [FieldOffset(0x40)]
    [Source("state machine 1120 部位グループ取得")]
    public uint HitPartsGroup;

    /// <summary>Share of the maximum HP the last damage took, 0 to 1.</summary>
    [FieldOffset(0x44)]
    [Source("function 44A740 divides the damage by MaxHp and caps it at 1; the play log calls it damage_rate")]
    public float LastDamageRate;

    /// <summary>Direction of the last hit.</summary>
    [FieldOffset(0x50)]
    [Source("function 446160 copies it from the hit")]
    public Vector4 HitDirection;

    /// <summary>Knockback distance in metres the last hit asks for, before anything the character does against it.</summary>
    [FieldOffset(0x60)]
    [Source("inferred: 4478F0 stores the blowingCorrection of the hit's AtkParam row times 0.01, or 0 without a row; time act code 41BDF0 clears it")]
    public float KnockBackDistance;

    /// <summary>Bit 0: IsOverkilled. The last hit did far more damage than was needed to kill (4489F0 sets it when a deadly hit does at least 1.5 times MaxHp)</summary>
    [FieldOffset(0x68)]
    public byte Flags_68;
    public readonly bool IsOverkilled => (Flags_68 >> 0 & 1) != 0;

    /// <summary>Debug: farthest distance the current attack has reached.</summary>
    [FieldOffset(0x6C)]
    [Source("4418E0 keeps the largest reach (520980) of the running attacks; 442EE0 clears it for a new attack")]
    public float AttackDebugDistance;

    /// <summary>Debug: farthest point the current attack has reached.</summary>
    [FieldOffset(0x70)]
    [Source("4418E0 stores the point that belongs to AttackDebugDistance and draws it")]
    public Vector4 AttackDebugPosition;

    /// <summary>Debug: where the character stood when its animation last changed; the reach of an attack is measured from here.</summary>
    [FieldOffset(0x80)]
    [Source("442C30 stores the character's position when an event goes to the behaviour graph; 4418E0 measures and draws AttackDebugDistance from it")]
    public Vector4 AttackDebugOrigin;

    /// <summary>Debug: draw how far the current attack has reached.</summary>
    [FieldOffset(0x90)]
    [Source("4418E0 draws AttackDebugPosition only while it is set")]
    public bool DrawsAttackDistance;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +30 (Float32); points to an object: reads its +38 (Float32).</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (Float32); points to an object: reads its +10 (Float32); points to an object: reads its +20 (Float32).</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +10 (UInt32); points to an object: reads its +8 (Float32); points to an object: reads its +0 (Packed128_Float32).</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
