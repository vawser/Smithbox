using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrFallModule. Fall height and fall damage</summary>
[GameClass("NS_SPRJ::SprjChrFallModule", Vtable = 0x2A81F08, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjChrFallModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Landing does no damage.</summary>
    [FieldOffset(0x10)]
    [Source("B97B30 does no damage while it is set")]
    public bool IsFallDamageDisabled;

    /// <summary>Metres fallen before the last landing that did damage. It does not count up during a fall.</summary>
    [FieldOffset(0x14)]
    [Source("B97B30 stores it only when a landing does damage; debug text \"落下距離\" (A151D0)")]
    public float FallHeight;

    /// <summary>Damage of the last landing that did any.</summary>
    [FieldOffset(0x1C)]
    [Source("B97B30 stores it only when a landing does damage; debug text \"落下ダメージ\" (A151D0)")]
    public int FallDamage;

    /// <summary>Damage of the last landing that did any, as a part of the maximum HP.</summary>
    [FieldOffset(0x20)]
    [Source("B97B30 multiplies the maximum HP by it and stores it with FallDamage; debug text \"落下ダメージ倍率\" (A151D0)")]
    public float FallDamageRate;

    /// <summary>The animation takes the damage out of the landing.</summary>
    [FieldOffset(0x24)]
    [Source("time act event 0 type 149 sets it")]
    public bool IsNoDamageByAnim;

    /// <summary>The player has fallen too deep and is about to be brought back.</summary>
    [FieldOffset(0x25)]
    [Source("B975F0 and B97B30 set it and take a part of the HP when a fall would kill and the player has more HP than that part; CSFallDeadStep brings the player back")]
    public bool IsFallWarpPending;
}
