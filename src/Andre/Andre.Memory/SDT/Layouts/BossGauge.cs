using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MenuMan points to at 0x2C08. It has no vtable, so the game doesn't tell its name. Health bar of a boss at the edge of the screen</summary>
[GameClass("NS_SPRJ::MenuMan+2C08", Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct BossGauge
{
    /// <summary>Message ID of the boss name</summary>
    [FieldOffset(0x0)]
    [Source("debug menu 8C8260, \"Boss Name Id\"")]
    public int NameId;

    /// <summary>Handle of the boss character</summary>
    [FieldOffset(0x4)]
    [Source("handle of the character used by E339E0")]
    public int ChrHandle;

    /// <summary>Damage number shown beside the bar</summary>
    [FieldOffset(0x8)]
    [Source("debug menu 8C8260, \"My Damage\"; 8C6D60 and 8C6D90 take it off the last known health of the boss")]
    public int Damage;

    /// <summary>Damage done by others than the player</summary>
    [FieldOffset(0xC)]
    [Source("debug menu 8C8260, \"Net Damage\"; 8CBA10 adds the loss of health that the player's own hits don't explain")]
    public int NetDamage;

    /// <summary>True when damage was added since the last update</summary>
    [FieldOffset(0x10)]
    [Source("set with new damage, handled by 8B36D0")]
    public bool IsDamageNew;

    /// <summary>Seconds since the last damage</summary>
    [FieldOffset(0x14)]
    [Source("8B36D0 clears the damage number after 2.3")]
    public float DamageTime;
}
