using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrTimeActModule. Animations whose time act events are being played</summary>
[GameClass("CS::CSChrTimeActModule", Vtable = 0x2C10678, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSChrTimeActModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time act file of the character.</summary>
    [FieldOffset(0x10)]
    [Source("functions 417850 and 4179B0 look the animation's events up in it (1816C0)")]
    public nint TimeActResource;

    /// <summary>Plays the events of one animation.</summary>
    [FieldOffset(0x18)]
    [Source("functions 417850 and 4179B0 give it the animation and let it play the events")]
    public CSChrTaeAnimEvent* AnimEvent;

    /// <summary>Ring of 10 animations of 20 bytes each: animation ID (int) and three floats, the times before and after the step among them.</summary>
    [FieldOffset(0x20)]
    [Source("function 4179B0 plays the entries from AnimReadIndex to AnimWriteIndex, each 20 bytes from [this+20+index*20]")]
    public fixed byte AnimQueue[200];

    /// <summary>Next free entry of AnimQueue.</summary>
    [FieldOffset(0xE8)]
    [Source("function 4179B0 plays AnimQueue up to it")]
    public int AnimWriteIndex;

    /// <summary>Next entry of AnimQueue to play.</summary>
    [FieldOffset(0xEC)]
    [Source("function 4179B0 moves it up to AnimWriteIndex, round after 10")]
    public int AnimReadIndex;

    /// <summary>Animation ID the behaviour script asked a special blend for.</summary>
    [FieldOffset(0xF0)]
    [Source("behaviour script act 2020, function 417B10")]
    public int SpecialInterpolationAnimId;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xFC)]
    public byte Unk_FC;
}
