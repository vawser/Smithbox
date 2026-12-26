using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventFlagManImp. Its size isn't known: the struct ends at the last field found. All event flags of the game, in two banks: one for the normal game and one for Reflections of Strength.</summary>
[GameClass("NS_SPRJ::SprjEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A9)]
public unsafe struct CSEventFlagMan
{
    /// <summary>Memory of the normal flags; this is what the save file holds.</summary>
    [FieldOffset(0x0)]
    [Source("6C4EA0 allocates it, 6C4320 saves and 6C42F0 loads it")]
    public nint FlagWords;

    /// <summary>Memory of the flags used during Reflections of Strength; never saved.</summary>
    [FieldOffset(0x8)]
    [Source("6C4EA0 allocates it; A90530 clears it through 6C44A0 when a rematch loads and copies a few normal flags into it")]
    public nint RematchFlagWords;

    /// <summary>Size of FlagWords in bytes.</summary>
    [FieldOffset(0x10)]
    [Source("6C4EA0")]
    public long FlagWordsSize;

    /// <summary>Size of RematchFlagWords in bytes.</summary>
    [FieldOffset(0x18)]
    [Source("6C4EA0")]
    public long RematchFlagWordsSize;

    /// <summary>Groups of 10000 flags.</summary>
    [FieldOffset(0x20)]
    [Source("6C4EA0 allocates the groups of both banks")]
    public EventFlagGroup* FlagGroups;

    /// <summary>The flags of the normal game.</summary>
    [FieldOffset(0x28)]
    [Source("6C4EA0 fills it")]
    public EventFlagBank NormalBank;

    /// <summary>The flags used during Reflections of Strength.</summary>
    [FieldOffset(0x120)]
    [Source("6C4EA0 fills it, A6F060 chooses it during a rematch")]
    public EventFlagBank RematchBank;

    /// <summary>The bank in use.</summary>
    [FieldOffset(0x218)]
    [Source("6C3E60 reads and writes flags through it")]
    public EventFlagBank* CurrentBank;

    /// <summary>0 normal game, 1 Reflections of Strength.</summary>
    [FieldOffset(0x220)]
    [Source("A6F060 changes it")]
    public int CurrentBankIndex;

    [FieldOffset(0x224)]
    [Source("A6F060 keeps the old index here")]
    public int PreviousBankIndex;

    [FieldOffset(0x228)]
    [Source("6C4EA0 sets it when the flags have their memory")]
    public bool IsReady;

    [FieldOffset(0x280)]
    [Source("vector allocator, 6BFBC0")]
    public nint FlagBreaksAllocator;

    /// <summary>Array of entries of 0x30 bytes for the debug breakpoints on event flags: flag ID, then when to stop (0 never, 1 turned on, 2 turned off, 3 any change).</summary>
    [FieldOffset(0x288)]
    [Source("6BFE20 adds a flag, 6BFF60 looks up the flag that changes and stops the event that changed it; debug menu CsDebugEventFlagBreak")]
    public nint FlagBreaksBegin;

    [FieldOffset(0x290)]
    [Source("vector end")]
    public nint FlagBreaksEnd;

    [FieldOffset(0x298)]
    [Source("vector end of storage")]
    public nint FlagBreaksCapacityEnd;

    /// <summary>Debug switch for the breakpoints on event flags.</summary>
    [FieldOffset(0x2A8)]
    [Source("6C4520 looks into the breakpoint list only when it is set")]
    public bool ChecksFlagBreaks;
}
