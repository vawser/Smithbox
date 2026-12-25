using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSBulletState. One phase of a bullet's life: waiting, flying, shooting as a funnel or exploding</summary>
[GameClass("CS::CSBulletState", Vtable = 0x37C0970, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBulletState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>BulletParam row used in this state</summary>
    [FieldOffset(0x10)]
    [Source("6B5710 and 6B5800 read Bullet members from it")]
    public nint BulletParamRow;

    /// <summary>BulletParam ID of the row used in this state</summary>
    [FieldOffset(0x18)]
    [Source("6B5060 sets it to -1, 1593820 looks the row up")]
    public int BulletId;

    /// <summary>inferred: Which table BulletParamRow is from; 10 and up is Bullet_Npc</summary>
    [FieldOffset(0x1C)]
    [Source("680690 and 680810 take the members of a Bullet_Npc row when it is 10 or more")]
    public int RowKind;

    /// <summary>Time until the hitbox is made again, in seconds</summary>
    [FieldOffset(0x20)]
    [Source("6B5060 and 680690 set it to 1/6, 680810 counts it down and refreshes the attack at 0")]
    public float UpdateTimer;

    /// <summary>Time since the state began, in seconds</summary>
    [FieldOffset(0x24)]
    [Source("680690 clears it, 680810 compares it with the row's time at 5C")]
    public float Age;

    /// <summary>The size of the hitbox was set at least once in this phase</summary>
    [FieldOffset(0x28)]
    [Source("680690 clears it, 680810 sizes the hitbox only until it is set")]
    public bool HasUpdatedRadius;
}
