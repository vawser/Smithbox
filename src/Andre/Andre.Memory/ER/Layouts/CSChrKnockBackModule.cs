using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrKnockBackModule. Its size isn't known: the struct ends at the last field found. Pushes the character back after a hit</summary>
[GameClass("CS::CSChrKnockBackModule", Vtable = 0x2A3CD68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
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

    /// <summary>Multiplier the current animation puts on knockback.</summary>
    [FieldOffset(0x48)]
    [Source("time act event 226 sets it in percent; reset to 1 each update")]
    public float KnockBackRate;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>KnockBackParam row used instead of the character's own; 0 or less is none.</summary>
    [FieldOffset(0x64)]
    [Source("function 450B20 looks KnockBackParam up with it when it is above 0, else with the ID of the enemy (NpcParam) or armour")]
    public int KnockBackParamIdOverride;
}
