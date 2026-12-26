using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrDamageModule. Works out the hits the character takes and holds its running attacks</summary>
[GameClass("NS_SPRJ::SprjChrDamageModule", Vtable = 0x2A7CD70, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct SprjChrDamageModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the Attack list.</summary>
    [FieldOffset(0x20)]
    [Source("DLVector: B639F0 frees the buffer with it")]
    public nint AttackAllocator;

    /// <summary>First entry of the character's running attacks.</summary>
    [FieldOffset(0x28)]
    [Source("DLVector of 16-byte entries: number of the attack, a bool and the time act event that made it (B6B550)")]
    public nint AttackBegin;

    /// <summary>Address after the last used Attack entry.</summary>
    [FieldOffset(0x30)]
    [Source("DLVector: end of the used entries")]
    public nint AttackEnd;

    /// <summary>Address after the last Attack entry there is room for.</summary>
    [FieldOffset(0x38)]
    [Source("DLVector: end of the buffer")]
    public nint AttackCapacityEnd;

    /// <summary>Direction of the last hit.</summary>
    [FieldOffset(0x50)]
    [Source("B68D00 copies it from the hit (B68E42); B65550 gives it a length of 1 and turns the character along it")]
    public Vector4 AttackVector;

    /// <summary>Direction of the last attack that hit.</summary>
    [FieldOffset(0x60)]
    [Source("HKS env 1119 GetAtkDirection; state machine 1119 攻撃方向取得")]
    public int AttackDirection;

    /// <summary>Group of the body part that was hit.</summary>
    [FieldOffset(0x64)]
    [Source("HKS env 1120 GetPartGroup; state machine 1120 部位グループ取得")]
    public int HitPartGroup;

    /// <summary>HP change by special effects in this update: negative takes HP, positive heals.</summary>
    [FieldOffset(0x6C)]
    [Source("B658B0 gets it from the special effects; B65BD0 reports it as damage")]
    public int PeriodicHpChange;

    [FieldOffset(0x78)]
    public CSDamagePriorityCtrl DamagePriorityCtrl;

    [FieldOffset(0xA0)]
    public CSDamageCoverCtrl DamageCoverCtrl;

    /// <summary>Debug: how far the current attack has reached, in metres.</summary>
    [FieldOffset(0xDC)]
    [Source("B66250 keeps the largest distance")]
    public float AttackDebugReach;

    /// <summary>Debug: farthest point the current attack has reached.</summary>
    [FieldOffset(0xE0)]
    [Source("B66250 stores it with AttackDebugReach")]
    public Vector4 AttackDebugPosition;

    /// <summary>Debug: where the character stood when its action began; the reach of an attack is measured from here.</summary>
    [FieldOffset(0xF0)]
    [Source("B66FA0 stores it at each event of the behaviour graph (B42390), B66250 measures from it")]
    public Vector4 AttackDebugOrigin;

    /// <summary>Not named yet. Seen: compared with 9; passed as r8 to 157A90.</summary>
    [FieldOffset(0x134)]
    public uint Unk_134;
}
