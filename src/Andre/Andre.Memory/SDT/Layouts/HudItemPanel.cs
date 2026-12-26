using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What AppMenu::NewMenuSystem points to at 0x338. It has no vtable, so the game doesn't tell its name. Item slot on the HUD with its icon and text</summary>
[GameClass("AppMenu::NewMenuSystem+338", Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct HudItemPanel
{
    /// <summary>True to show the slot</summary>
    [FieldOffset(0xB0)]
    [Source("debug menu E30BF0, \"show or not\"; E30410 sets it")]
    public bool IsShown;

    /// <summary>True to show the slot as not usable</summary>
    [FieldOffset(0xB1)]
    [Source("debug menu E30BF0, \"greyed out or not\"; E30410")]
    public bool IsGreyedOut;
}
