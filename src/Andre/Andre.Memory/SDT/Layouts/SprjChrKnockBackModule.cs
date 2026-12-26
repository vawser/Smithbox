using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrKnockBackModule. Pushes the character back after a hit</summary>
[GameClass("NS_SPRJ::SprjChrKnockBackModule", Vtable = 0x2A83F90, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SprjChrKnockBackModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Metres the character is pushed: by a hit, as the attacker by what its target is not pushed, or back from the map its attack struck.</summary>
    [FieldOffset(0x10)]
    [Source("BA3420 stores it: for a hit and on the attacker (B6BFE0), and for an attack that strikes the map (B71EF0); BA34B0 stores it on the attacker of a guarded hit; HKS env 1121 GetKnockbackDistance; state machine 1121 ノックバック距離取得")]
    public float KnockBackDistance;

    /// <summary>Seconds left of the push.</summary>
    [FieldOffset(0x14)]
    [Source("BA34B0 counts it down")]
    public float RemainingTime;

    /// <summary>Current speed of the push in m/s.</summary>
    [FieldOffset(0x18)]
    [Source("BA34B0 moves the character with it")]
    public float Speed;

    /// <summary>Seconds at the end of the push in which it slows down.</summary>
    [FieldOffset(0x1C)]
    [Source("BA3190 takes the DecTime field of KnockBackParam that belongs to the damage level of the hit (10C2970), or its argument when there is no level; BA34B0 slows the push down once the time left is below it")]
    public float DecreaseTime;

    /// <summary>Direction of the push along the ground.</summary>
    [FieldOffset(0x20)]
    [Source("BA3420 stores it with a length of 1, BA34B0 turns it round for the attacker")]
    public Vector4 Direction;

    /// <summary>Speed of the push at its beginning, in m/s.</summary>
    [FieldOffset(0x30)]
    [Source("BA34B0 multiplies it by SpeedScale into Speed")]
    public float StartSpeed;

    /// <summary>Attacker that is pushed back when this character's own push begins; -1 none.</summary>
    [FieldOffset(0x34)]
    [Source("BA3490 stores the attacker of a guarded hit (B6C374)")]
    public int PassOnChrHandle;

    /// <summary>Whole push of the hit in metres. The attacker is pushed the other way by what this character is not pushed.</summary>
    [FieldOffset(0x38)]
    [Source("BA3490 stores the whole push of the hit; BA34B0 takes this character's own push off it")]
    public float PassOnDistance;

    /// <summary>Seconds in which the attacker is pushed.</summary>
    [FieldOffset(0x3C)]
    [Source("BA3490 stores KnockBackPushTime of the attacker; BA34B0 divides the way by it")]
    public float PassOnTime;

    /// <summary>Multiplier of the animation on the speed.</summary>
    [FieldOffset(0x40)]
    [Source("time act event sets it; BA34B0 sets 1 again")]
    public float SpeedScale;

    /// <summary>The push begins with the next update.</summary>
    [FieldOffset(0x44)]
    [Source("HKS act 141 SetDamageAnimType sets it")]
    public bool IsStartRequested;

    /// <summary>Debug: draws the way of the push.</summary>
    [FieldOffset(0x54)]
    [Source("debug menu of the module")]
    public bool ShowPosition;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjChrKnockBackModule+68; points to an object: reads its +0 (Packed128_Float32); add 10h.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjChrKnockBackModule+60; compared with a calculation with NS_SPRJ::SprjChrKnockBackModule+60; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}
