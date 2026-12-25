using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNpcBotManImpl. Its size isn't known: the struct ends at the last field found. Computer players that fill the party; an event asks for them.</summary>
[GameClass("CS::CSNpcBotManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSNpcBotMan
{
    /// <summary>Param row the bots were made from, -1 for none.</summary>
    [FieldOffset(0x0)]
    [Source("38CF70 stores the number given by EMEVD 2003[97]; 38D110 sets -1")]
    public int BotGroupId;

    /// <summary>The bots still have to be created.</summary>
    [FieldOffset(0x4)]
    [Source("38CF70 sets it, 38D280 creates the bots and clears it")]
    public bool SpawnRequest;

    /// <summary>Setup of the first bot.</summary>
    [FieldOffset(0x8)]
    [Source("38CF70 fills it, 38E980 creates the first bot from it")]
    public NpcBotSetup FirstBotSetup;

    /// <summary>Setup of the second bot.</summary>
    [FieldOffset(0x14)]
    [Source("38CF70 fills it, 38E980 creates the second bot from it")]
    public NpcBotSetup SecondBotSetup;

    [FieldOffset(0x20)]
    [Source("first member of the vector at BotsBegin")]
    public nint BotsAllocator;

    /// <summary>The two places for bots, 16 bytes each: the handle, then at 9 whether the bot is to be removed.</summary>
    [FieldOffset(0x28)]
    [Source("38E980 stores the handle of each bot; 38D8D0 goes through it")]
    public nint BotsBegin;

    [FieldOffset(0x30)]
    [Source("end of the vector that starts at BotsBegin")]
    public nint BotsEnd;

    [FieldOffset(0x38)]
    [Source("vector end of storage")]
    public nint BotsCapacityEnd;

    /// <summary>Seconds until the next try to create the bots.</summary>
    [FieldOffset(0x40)]
    [Source("38D280 counts it down, sets 1 when no free place was found and tries again below 0")]
    public float SpawnRetryTimer;

    /// <summary>Debug menu of the bots.</summary>
    [FieldOffset(0x48)]
    [Source("38CED0 stores the address of a fixed object that many classes share; 38E730 adds a line for each bot")]
    public nint DebugMenu;
}
