using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPcKeyConfigImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPcKeyConfigImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x889)]
public unsafe struct CSPcKeyConfigImp
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x4)]
    public byte Unk_4;

    /// <summary>Default keys of the 54 actions, 5 numbers each.</summary>
    [FieldOffset(0x8)]
    [Source("filled from KeyAssignParam; copied over the bindings on a reset")]
    public fixed int DefaultKeyBindings[270];

    /// <summary>Keys of the 54 actions in use, 5 numbers each.</summary>
    [FieldOffset(0x440)]
    [Source("written by the key settings menu and the save load")]
    public fixed int KeyBindings[270];

    [FieldOffset(0x878)]
    public ulong Unk_878;

    /// <summary>Mouse camera speed.</summary>
    [FieldOffset(0x880)]
    [Source("multiplies the mouse camera movement; 10 for old saves; first entry of the mouse settings menu")]
    public sbyte MouseSensitivity;

    /// <summary>True inverts the horizontal mouse camera.</summary>
    [FieldOffset(0x881)]
    [Source("the horizontal mouse camera movement is multiplied by -1 when set")]
    public bool IsMouseXInverted;

    /// <summary>True inverts the vertical mouse camera.</summary>
    [FieldOffset(0x882)]
    [Source("the vertical mouse camera movement is multiplied by -1 when set")]
    public bool IsMouseYInverted;

    /// <summary>True lets the mouse move the cursor of the world map and of its marker dialog.</summary>
    [FieldOffset(0x883)]
    [Source("on/off entry of the mouse settings menu; the map cursor and the marker dialog follow the mouse position only when set; 0 for old saves")]
    public bool IsMouseMapCursorEnabled;

    /// <summary>How far the mouse must move to switch the locked-on target, 0 to 10; higher needs a longer movement.</summary>
    [FieldOffset(0x884)]
    [Source("read only by the lock-on target switch; a tenth of it goes from the lower limit 0.5 to the upper limit 5.5, and the mouse movement must be above 50 times the result; 1 for old saves")]
    public sbyte TargetSwitchThreshold;

    /// <summary>Kind of keyboard, used to show the right key names.</summary>
    [FieldOffset(0x888)]
    [Source("looked up from the Windows keyboard layout number; picks the table that names the keys")]
    public byte KeyboardLayout;
}
