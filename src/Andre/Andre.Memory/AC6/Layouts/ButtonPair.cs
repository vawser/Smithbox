using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PadManipulator points to at 0x310. It has no vtable, so the game doesn't tell its name. Two buttons that mean something else when they are held together</summary>
[GameClass("CS::PadManipulator+310", Size = 0x9)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9)]
public unsafe struct ButtonPair
{
    /// <summary>True if the first button was down in the last update</summary>
    [FieldOffset(0x0)]
    [Source("7213C0 stores the first button at its end")]
    public bool IsFirstDown;

    /// <summary>True if the second button was down in the last update</summary>
    [FieldOffset(0x1)]
    [Source("7213C0 stores the second button at its end")]
    public bool IsSecondDown;

    /// <summary>True while both are held and the first one was pressed last</summary>
    [FieldOffset(0x2)]
    [Source("7213C0 sets it when both are down and the first one was not down before; cleared when one is let go")]
    public bool IsFirstPressedLast;

    /// <summary>True while both are held and the second one was pressed last</summary>
    [FieldOffset(0x3)]
    [Source("7213C0 sets it when both are down and the first one was down before the second; cleared when one is let go")]
    public bool IsSecondPressedLast;

    /// <summary>True while the first button is down and the two were not held together since both were last up</summary>
    [FieldOffset(0x4)]
    [Source("7213C0 stores the first button while IsPairFree is set and no pair is held, else 0")]
    public bool IsFirstDownAlone;

    /// <summary>True while the second button is down and the two were not held together since both were last up</summary>
    [FieldOffset(0x5)]
    [Source("7213C0 stores the second button while IsPairFree is set and no pair is held, else 0")]
    public bool IsSecondDownAlone;

    /// <summary>True if the two were not held together since both were last up</summary>
    [FieldOffset(0x6)]
    [Source("7213C0 clears it when both are held and sets it again when none is; the constructor of the owner starts with true")]
    public bool IsPairFree;

    /// <summary>True from the moment both are held until the first button is let go</summary>
    [FieldOffset(0x7)]
    [Source("7213C0 stores the first button while a pair is held; without a pair it only stays set until the button is let go")]
    public bool IsFirstDownFromPair;

    /// <summary>True from the moment both are held until the second button is let go</summary>
    [FieldOffset(0x8)]
    [Source("7213C0 stores the second button while a pair is held; without a pair it only stays set until the button is let go")]
    public bool IsSecondDownFromPair;
}
