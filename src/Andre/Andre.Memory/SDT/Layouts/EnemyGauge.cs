using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MenuMan points to at 0x2354. It has no vtable, so the game doesn't tell its name. Health gauge above an enemy, shown for a while after a hit or while locked on</summary>
[GameClass("NS_SPRJ::MenuMan+2354", Size = 0x2C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct EnemyGauge
{
    /// <summary>Handle of the character, -1 when the entry is free</summary>
    [FieldOffset(0x0)]
    [Source("debug menu 8C8260, handle; -1 in the constructor 8BAE50; E34100 finds the character by it")]
    public int ChrHandle;

    /// <summary>Screen X of the gauge</summary>
    [FieldOffset(0x4)]
    [Source("debug menu 8C8260, \"draw pos x (screen space)\"")]
    public float ScreenX;

    /// <summary>Screen Y of the gauge</summary>
    [FieldOffset(0x8)]
    [Source("debug menu 8C8260, \"draw pos y (screen space)\"")]
    public float ScreenY;

    /// <summary>True when the player is locked on to the enemy; such an entry isn't reused</summary>
    [FieldOffset(0x10)]
    [Source("debug menu 8C8260, \"is lock\"")]
    public bool IsLockedOn;

    /// <summary>True when the gauge can be shown</summary>
    [FieldOffset(0x12)]
    [Source("debug menu 8C8260, \"is visible\"; tested by E34100")]
    public bool IsVisible;

    /// <summary>Damage number shown beside the gauge</summary>
    [FieldOffset(0x14)]
    [Source("debug menu 8C8260, \"damage value\"; 8BAEB0 adds each hit")]
    public int Damage;

    /// <summary>Seconds since the gauge was last asked for</summary>
    [FieldOffset(0x20)]
    [Source("debug menu 8C8260, \"visible timer\"; 8BAEB0 sets 0 at each hit, 8BB210 reuses the entry with the highest")]
    public float ShownTime;

    /// <summary>Meant as the seconds since the damage number appeared</summary>
    [FieldOffset(0x24)]
    [Source("debug menu 8C8260, \"damage visible timer\"; 8BAEB0 and 8BAFA0 set 0 for a new entry, no code was found that counts or reads it")]
    public float DamageShownTime;
}
