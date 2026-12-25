using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrKnockBackModule. Pushes the character back after a hit</summary>
[GameClass("CS::CSChrKnockBackModule", Vtable = 0x2A3CD68, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrKnockBackModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    [Source("state machine 1121 ノックバック距離取得")]
    public float KnockBackDistance;

    /// <summary>Time in seconds left of the knockback.</summary>
    [FieldOffset(0x14)]
    [Source("the update counts it down")]
    public float RemainTime;

    /// <summary>Speed of the push in metres per second.</summary>
    [FieldOffset(0x18)]
    [Source("update 450F00 sets it to the speed worked out by 450B20 times KnockBackRate")]
    public float Speed;

    /// <summary>Part of the time, in seconds, in which the push slows down.</summary>
    [FieldOffset(0x1C)]
    [Source("function 450B20 reads it from KnockBackParam")]
    public float DecelerationTime;

    /// <summary>Direction of the push.</summary>
    [FieldOffset(0x20)]
    [Source("the update multiplies it by Speed for the movement")]
    public Vector4 Direction;

    /// <summary>Speed in metres per second of a push that starts with the next update; 0 is none.</summary>
    [FieldOffset(0x30)]
    [Source("function 450CE0 stores it; update 450F00 takes it over into Speed times KnockBackRate and clears it")]
    public float RequestedSpeed;

    /// <summary>Attacker that is pushed back itself when this character can't be pushed far enough; -1 is none.</summary>
    [FieldOffset(0x38)]
    [Source("function 450EE0 stores it for a hit from 446D90; update 450F00 finds the character with it and pushes it the other way")]
    public ulong AttackerHandle;

    /// <summary>Distance in metres the hit should put between the two characters.</summary>
    [FieldOffset(0x40)]
    [Source("function 450EE0 stores it; update 450F00 gives the attacker what is left of it after this character's own push")]
    public float WantedDistance;

    /// <summary>Time in seconds of the attacker's push.</summary>
    [FieldOffset(0x44)]
    [Source("function 450EE0 stores the KnockBackPushTime of the attacker; update 450F00 divides the distance by it for the speed")]
    public float AttackerPushTime;

    /// <summary>Multiplier the current animation puts on knockback.</summary>
    [FieldOffset(0x48)]
    [Source("time act event 226 sets it in percent; reset to 1 each update")]
    public float KnockBackRate;

    /// <summary>The requested push may start, usually because the damage animation has begun.</summary>
    [FieldOffset(0x4C)]
    [Source("41BDF0 sets it with 4D when the behaviour graph changes state, 446D90 and 450F00 when they give a character a push; update 450F00 starts the push of RequestedSpeed only while it is set, then clears it")]
    public bool IsPushReady;

    /// <summary>The push starts one update later.</summary>
    [FieldOffset(0x4D)]
    [Source("set together with IsPushReady; update 450F00 only clears it and starts nothing in that update")]
    public bool IsPushDelayed;

    /// <summary>Not named yet. Seen: points to an object: reads its +3C (UInt32); points to an object: reads its +28 (UInt32); points to an object: reads its +38 (UInt32).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>KnockBackParam row used instead of the character's own; 0 or less is none.</summary>
    [FieldOffset(0x64)]
    [Source("function 450B20 looks KnockBackParam up with it when it is above 0, else with the ID of the enemy (NpcParam) or armour")]
    public int KnockBackParamIdOverride;
}
