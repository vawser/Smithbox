using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::GameMan points to at 0xDB8. It has no vtable, so the game doesn't tell its name. Settings of the debug menu that draws from item lots many times.</summary>
[GameClass("NS_SPRJ::GameMan+DB8", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ItemLotteryDebug
{
    /// <summary>Digit of the item lot ID that is changed in the debug menu.</summary>
    [FieldOffset(0x0)]
    [Source("9116F0 picks the text that marks this digit; 911100 changes the digit it points to")]
    public int DebugIdCursor;

    /// <summary>Digits of the item lot ID typed in the debug menu, first digit first.</summary>
    [FieldOffset(0x4)]
    [Source("911100 counts each from 0 to 9 and builds the ID from them")]
    public fixed int DebugIdDigits[9];

    /// <summary>Playthrough number used for the test.</summary>
    [FieldOffset(0x28)]
    [Source("debug menu 910CC0, playthrough number")]
    public int Playthrough;

    /// <summary>How many draws the test should make.</summary>
    [FieldOffset(0x2C)]
    [Source("debug menu 910CC0, target number of draws")]
    public int TargetDrawCount;

    /// <summary>ItemLotParam ID the running test draws from.</summary>
    [FieldOffset(0x30)]
    [Source("911100 puts it together from the 9 digits, without the first digit when Playthrough is at least that digit, and passes it to the lottery 913A70")]
    public int ItemLotId;

    /// <summary>How many draws the running test makes.</summary>
    [FieldOffset(0x34)]
    [Source("911100 copies it from TargetDrawCount at the start; 9116F0 prints it as the total")]
    public int RunningTargetCount;

    /// <summary>How many draws were made so far.</summary>
    [FieldOffset(0x38)]
    [Source("911100 raises it with each draw; 9116F0 prints it against the total")]
    public int DrawCount;

    /// <summary>Playthrough number of the running test, -1 for the one of the current game.</summary>
    [FieldOffset(0x3C)]
    [Source("911100 copies it from Playthrough at the start, or sets -1 when the first digit of the ID is higher; passed to 913DF0, which takes GameDataMan ClearCount plus 1 for -1")]
    public int RunningPlaythrough;

    /// <summary>Phase of game progress used for the test, -1 for the current one.</summary>
    [FieldOffset(0x40)]
    [Source("debug menu 910CC0, starts at -1")]
    public int ProgressPhaseId;

    /// <summary>Number of entries in Results.</summary>
    [FieldOffset(0x44)]
    [Source("911100 stores the number of results; 911CA0 walks Results with it")]
    public int ResultCount;

    /// <summary>What the draws gave.</summary>
    [FieldOffset(0x48)]
    [Source("911100 allocates 336 bytes for each entry, 911CA0 frees them")]
    public nint Results;
}
