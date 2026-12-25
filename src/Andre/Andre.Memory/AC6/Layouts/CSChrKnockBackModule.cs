using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrKnockBackModule. Pushes the character back after a hit</summary>
[GameClass("CS::CSChrKnockBackModule", Vtable = 0x381CCE0, Size = 0x420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct CSChrKnockBackModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Speed of the push in metres per second.</summary>
    [FieldOffset(0x10)]
    [Source("8AA970 multiplies Direction with it for the velocity it returns; 8AB170 splits a velocity into both")]
    public float Speed;

    /// <summary>Length of the push in seconds.</summary>
    [FieldOffset(0x14)]
    [Source("8AA7C0 stores the sum of the two times of the push")]
    public float Duration;

    /// <summary>Seconds since the push started.</summary>
    [FieldOffset(0x18)]
    [Source("8AA7C0 sets it to 0 for a new push; 8AB310 compares it with the start of the slowing down")]
    public float ElapsedTime;

    /// <summary>Part of the time, in seconds, in which the push slows down.</summary>
    [FieldOffset(0x1C)]
    [Source("8AA7C0 stores the second time of the push here and adds it to Duration")]
    public float DecelerationTime;

    /// <summary>Direction of the push.</summary>
    [FieldOffset(0x20)]
    [Source("8AA970 multiplies it by Speed for the velocity")]
    public Vector4 Direction;

    /// <summary>Speed at the start of the push.</summary>
    [FieldOffset(0x40)]
    [Source("8AA7C0 stores the speed the push starts with, 8AA8B0 takes one from outside")]
    public float StartSpeed;

    [FieldOffset(0x68)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>The push loses its upward or downward part in this update.</summary>
    [FieldOffset(0x8A)]
    [Source("inferred: movement code 84E4E0 sets it (8AAA90); 8AB170 then takes the vertical part out of the push and clears it")]
    public bool StopsAtGround;

    /// <summary>Multiplier the current animation puts on knockback.</summary>
    [FieldOffset(0xB0)]
    [Source("time act event 226 sets it in percent (8AADC0)")]
    public float KnockBackRate;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); dec.</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;
}
