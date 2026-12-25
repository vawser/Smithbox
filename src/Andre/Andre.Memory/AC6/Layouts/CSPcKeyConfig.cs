using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPcKeyConfig. Its size isn't known: the struct ends at the last field found. Keyboard and mouse settings: key assignments, mouse speed and button pictures</summary>
[GameClass("CSPcKeyConfig")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x277D)]
public unsafe struct CSPcKeyConfig
{
    /// <summary>Not named yet. Seen: copied to CSPcKeyConfig+4; set to 1; set to 0.</summary>
    [FieldOffset(0x0)]
    public byte Unk_0;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to D383A0; passed as rdx to D37F90.</summary>
    [FieldOffset(0x4)]
    public byte Unk_4;

    /// <summary>Mouse speed chosen in the options, in tenths; becomes MouseSensitivity when the options are applied</summary>
    [FieldOffset(0x276C)]
    [Source("4497D0 copies the 8 bytes here to 0x2774")]
    public sbyte ChosenMouseSensitivity;

    /// <summary>Left and right mouse reversal chosen in the options</summary>
    [FieldOffset(0x276D)]
    [Source("second of the 8 bytes 4497D0 copies to 0x2774")]
    public bool ChosenIsMouseXReversed;

    /// <summary>Up and down mouse reversal chosen in the options</summary>
    [FieldOffset(0x276E)]
    [Source("third of the 8 bytes 4497D0 copies to 0x2774")]
    public bool ChosenIsMouseYReversed;

    /// <summary>Mouse speed in tenths; 10 is normal speed</summary>
    [FieldOffset(0x2774)]
    [Source("1196480 multiplies it by 0.1 and by TentativePlayerParam.mouseBaseCoefficient")]
    public sbyte MouseSensitivity;

    /// <summary>True when left and right are reversed for the mouse</summary>
    [FieldOffset(0x2775)]
    [Source("11949F0 reads mouse axis 8 and reverses its sign when set")]
    public bool IsMouseXReversed;

    /// <summary>True when up and down are reversed for the mouse</summary>
    [FieldOffset(0x2776)]
    [Source("1194AC0 reads mouse axis 9 and reverses its sign when set")]
    public bool IsMouseYReversed;

    /// <summary>Not named yet. Seen: sub 1; tested for 0.</summary>
    [FieldOffset(0x277C)]
    public byte Unk_277C;
}
