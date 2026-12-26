using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What AppMenu::NewMenuSystem points to at 0x3A08. It has no vtable, so the game doesn't tell its name. Gauge of a status build-up on the HUD</summary>
[GameClass("AppMenu::NewMenuSystem+3A08", Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct HudResistGauge
{
    /// <summary>Entry of the status gauge manager this gauge shows</summary>
    [FieldOffset(0x0)]
    [Source("E359D0 stores the entry of ResistGaugeMenuManImpl; debug menu E30BF0 shows it as RESIST_INFO_HANDLE")]
    public nint Source;

    /// <summary>True while the status effect is in force</summary>
    [FieldOffset(0x80)]
    [Source("debug menu E30BF0, \"in effect or not\"")]
    public bool IsActive;

    /// <summary>True to show the gauge</summary>
    [FieldOffset(0x81)]
    [Source("debug menu E30BF0, \"show or not\"")]
    public bool IsShown;

    /// <summary>How far the gauge is filled</summary>
    [FieldOffset(0x84)]
    [Source("debug menu E30BF0, current value")]
    public int Value;

    /// <summary>Value of a full gauge</summary>
    [FieldOffset(0x88)]
    [Source("debug menu E30BF0, maximum value; E359D0 writes 1920")]
    public int MaxValue;

    /// <summary>How far the base part of the gauge is filled</summary>
    [FieldOffset(0x9C)]
    [Source("debug menu E30BF0, base part, current value")]
    public int BaseValue;

    /// <summary>Value of a full base part</summary>
    [FieldOffset(0xA0)]
    [Source("debug menu E30BF0, base part, maximum value; E359D0 writes 1920")]
    public int MaxBaseValue;
}
