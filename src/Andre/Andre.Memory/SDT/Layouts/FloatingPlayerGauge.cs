using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MenuMan points to at 0x1688. It has no vtable, so the game doesn't tell its name. Health gauge above another player.</summary>
[GameClass("NS_SPRJ::MenuMan+1688", Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct FloatingPlayerGauge
{
    /// <summary>X position of the gauge</summary>
    [FieldOffset(0x0)]
    [Source("debug menu 8C8260, \"Floating PC Gauge\", PosX")]
    public float PositionX;

    /// <summary>Y position of the gauge</summary>
    [FieldOffset(0x4)]
    [Source("debug menu 8C8260, \"Floating PC Gauge\", PosY")]
    public float PositionY;

    /// <summary>Z position of the gauge</summary>
    [FieldOffset(0x8)]
    [Source("debug menu 8C8260, \"Floating PC Gauge\", PosZ")]
    public float PositionZ;

    /// <summary>True to show the gauge</summary>
    [FieldOffset(0xC)]
    [Source("debug menu 8C8260, \"Visible\"")]
    public bool IsVisible;

    /// <summary>True when something hides the player</summary>
    [FieldOffset(0xD)]
    [Source("debug menu 8C8260, is it occluded")]
    public bool IsOccluded;

    /// <summary>True to show the gauge at a fixed place</summary>
    [FieldOffset(0xE)]
    [Source("debug menu 8C8260, fixed display")]
    public bool IsFixed;

    /// <summary>Damage number shown beside the gauge</summary>
    [FieldOffset(0x80)]
    [Source("debug menu 8C8260, damage value")]
    public int Damage;

    /// <summary>Time of the damage number</summary>
    [FieldOffset(0x84)]
    [Source("debug menu 8C8260, damage value display timer")]
    public float DamageTimer;

    /// <summary>Debug: meant to always show the gauge</summary>
    [FieldOffset(0x93)]
    [Source("debug menu 8C8260, \"Force Visible Enable\"; no code was found that reads it")]
    public bool IsForcedVisible;
}
