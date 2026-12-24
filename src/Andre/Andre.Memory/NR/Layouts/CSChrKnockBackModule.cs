using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrKnockBackModule. Its size isn't known: the struct ends at the last field found. Pushes the character back after a hit</summary>
[GameClass("CS::CSChrKnockBackModule", Vtable = 0x2C127F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSChrKnockBackModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    [Source("state machine 1121 ノックバック距離取得")]
    public float KnockBackDistance;

    /// <summary>Time in seconds left of the push.</summary>
    [FieldOffset(0x14)]
    [Source("function 453EB0 stores KnockBackParam's continue time plus deceleration time in it, update 4540C0 counts it down")]
    public float RemainTime;

    /// <summary>Speed of the push in metres per second.</summary>
    [FieldOffset(0x18)]
    [Source("update 4540C0 sets it to RequestedSpeed times KnockBackRate")]
    public float Speed;

    /// <summary>Time in seconds at the end of the push in which it slows down to nothing.</summary>
    [FieldOffset(0x1C)]
    [Source("function 453CE0 passes KnockBackParam.damage_Min_DecTime, update 4540C0 scales the movement by RemainTime divided by it once less is left")]
    public float DecelerationTime;

    /// <summary>Direction of the push.</summary>
    [FieldOffset(0x20)]
    [Source("the update multiplies it by Speed for the movement")]
    public Vector4 Direction;

    /// <summary>Speed in metres per second of a push that starts with the next update; 0 is none.</summary>
    [FieldOffset(0x30)]
    [Source("function 453EB0 stores the speed worked out by 453CE0, update 4540C0 takes it over into Speed and clears it")]
    public float RequestedSpeed;

    /// <summary>Multiplier the current animation puts on knockback.</summary>
    [FieldOffset(0x48)]
    [Source("time act event 226 sets it in percent; reset to 1 each update")]
    public float KnockBackRate;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>KnockBackParam row used instead of the character's own; 0 or less is none.</summary>
    [FieldOffset(0x64)]
    [Source("function 453CE0 looks KnockBackParam up with it when it is above 0, else with the ID of the enemy (NpcParam) or armour")]
    public int KnockBackParamIdOverride;
}
