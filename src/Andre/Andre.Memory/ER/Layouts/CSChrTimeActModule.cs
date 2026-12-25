using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrTimeActModule. Animations whose time act events are being played</summary>
[GameClass("CS::CSChrTimeActModule", Vtable = 0x2A39680, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSChrTimeActModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time act file of the character.</summary>
    [FieldOffset(0x10)]
    [Source("function 430A70 sets it, 430B80 reads it")]
    public nint TimeActResource;

    /// <summary>Plays the events of one animation.</summary>
    [FieldOffset(0x18)]
    [Source("functions 430F40 and 4310B0 give it the animation and let it play the events")]
    public CSChrTaeAnimEvent* AnimEvent;

    /// <summary>Ring of 10 animations of 16 bytes each: animation ID (int), time of the frame before, current time and length of the animation (floats, seconds). The entry before AnimWriteIndex is the latest one.</summary>
    [FieldOffset(0x20)]
    [Source("function 430F40 writes entry AnimWriteIndex, 4310B0 plays the entries up to it, 42DB80 compares the two times and wraps them at the length")]
    public fixed byte AnimQueue[160];

    /// <summary>Next free entry of AnimQueue.</summary>
    [FieldOffset(0xC0)]
    [Source("function 430F40 adds an animation there")]
    public int AnimWriteIndex;

    /// <summary>Next entry of AnimQueue to play.</summary>
    [FieldOffset(0xC4)]
    [Source("function 4310B0 moves it up to AnimWriteIndex")]
    public int AnimReadIndex;

    /// <summary>Animation ID the behaviour script asked a special blend for; -1 is none.</summary>
    [FieldOffset(0xC8)]
    [Source("behaviour script act 2020, function 431200")]
    public int SpecialInterpolationAnimId;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD4)]
    public ushort Unk_D4;
}
