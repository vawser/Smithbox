using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPcKeyConfigImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPcKeyConfigImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x69)]
public unsafe struct CSPcKeyConfigImp
{
    /// <summary>Default of ButtonPromptKind.</summary>
    [FieldOffset(0x0)]
    [Source("1EBCE0 copies it to ButtonPromptKind on a reset, right after the default mouse settings; same as in ER")]
    public sbyte DefaultButtonPromptKind;

    /// <summary>Which buttons prompts show: 0 = controller, 1 = keyboard and mouse, -1 = the device in use.</summary>
    [FieldOffset(0x4)]
    [Source("1EAB80 picks the key of an action by it: 0 and 1 choose the device, -1 asks FC1CF0 for the one in use")]
    public sbyte ButtonPromptKind;

    [FieldOffset(0x8)]
    [Source("first member of the map at 10")]
    public nint DefaultBindingsAllocator;

    /// <summary>Map from an action to its default keys.</summary>
    [FieldOffset(0x10)]
    [Source("1EBCE0 copies the bindings here, 1EAD10 falls back to it")]
    public nint DefaultBindings;

    [FieldOffset(0x18)]
    [Source("element count of the map at DefaultBindings")]
    public long DefaultBindingCount;

    [FieldOffset(0x20)]
    [Source("first member of the map at 28")]
    public nint KeyBindingsAllocator;

    /// <summary>Map from an action to its keys.</summary>
    [FieldOffset(0x28)]
    [Source("1EAD10 looks up the keys of an action here first, 1EBEA0 writes it to the save")]
    public nint KeyBindings;

    [FieldOffset(0x30)]
    [Source("element count of the map at KeyBindings")]
    public long KeyBindingCount;

    /// <summary>Default mouse settings, in the order of the settings from MouseSensitivity on.</summary>
    [FieldOffset(0x38)]
    [Source("the mouse settings page A23580 takes the defaults from here and the current values from MouseSensitivity on")]
    public fixed byte DefaultMouseSettings[8];

    /// <summary>Mouse speed, 10 is normal.</summary>
    [FieldOffset(0x40)]
    [Source("F66C50 multiplies the mouse movement by it and 0.1")]
    public sbyte MouseSensitivity;

    /// <summary>True when the vertical mouse movement is turned round.</summary>
    [FieldOffset(0x42)]
    [Source("F6FF00 turns the vertical mouse movement round by it; F6FE10 is the horizontal one")]
    public bool IsMouseYInverted;

    /// <summary>Speed of the mouse wheel, 10 is normal.</summary>
    [FieldOffset(0x43)]
    [Source("inferred: F66DD0 multiplies the wheel movement by it and 0.1")]
    public sbyte MouseWheelSensitivity;

    /// <summary>Mouse speed while the aim camera is in use, 10 is normal.</summary>
    [FieldOffset(0x44)]
    [Source("F66D50 multiplies the mouse movement by it and 0.1, for the inputs F70DD0 and F70F20; 36EAA0 takes those when the camera mode is 2, the aim camera")]
    public sbyte AimMouseSensitivity;

    /// <summary>Mouse speed while the AnalyzeCam is in use, 10 is normal.</summary>
    [FieldOffset(0x45)]
    [Source("F66CD0 multiplies the mouse movement by it and 0.1, for the inputs F70D60 and F70EB0; 36EAA0 takes those when the camera mode is 8, AnalyzeCam; the settings page A23580 shows the row only when CSDlcImp says so")]
    public sbyte AnalyzeMouseSensitivity;

    /// <summary>Kind of keyboard, used to show the right key names.</summary>
    [FieldOffset(0x49)]
    [Source("79D100 and four more pick the key name table by it")]
    public byte KeyboardLayout;

    [FieldOffset(0x50)]
    [Source("first member of the map at 58")]
    public nint InputInfoMapAllocator;

    /// <summary>Map from an input to its two numbers and its direction.</summary>
    [FieldOffset(0x58)]
    [Source("1EADA0, 1EB1C0 and 1EB210 read three values of an input from it")]
    public nint InputInfoMap;

    [FieldOffset(0x60)]
    [Source("element count of the map at InputInfoMap")]
    public long InputInfoCount;

    /// <summary>Kind of controller button pictures; 0 follows the connected controller.</summary>
    [FieldOffset(0x68)]
    [Source("1EAE30 returns it, or asks for the connected controller when it is 0; the button pictures of 8 menus follow it")]
    public byte PadIconKind;
}
