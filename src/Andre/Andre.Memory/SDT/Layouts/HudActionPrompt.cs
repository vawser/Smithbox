using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What AppMenu::NewMenuSystem points to at 0x32B0. It has no vtable, so the game doesn't tell its name. Action button prompt on the HUD</summary>
[GameClass("AppMenu::NewMenuSystem+32B0", Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct HudActionPrompt
{
    /// <summary>True to show the prompt</summary>
    [FieldOffset(0x0)]
    [Source("E337A0 sets it for a spot with a score, only with MenuMan.ShowActionButton; E36510 clears it")]
    public bool IsShown;

    /// <summary>Screen X of the prompt</summary>
    [FieldOffset(0x4)]
    [Source("E337A0 copies ScreenX of the action spot")]
    public float ScreenX;

    /// <summary>Screen Y of the prompt</summary>
    [FieldOffset(0x8)]
    [Source("E337A0 copies ScreenY of the action spot")]
    public float ScreenY;
}
