using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmkEventIns. One running EMEVD event with its slot, instruction position and wait state.</summary>
[GameClass("CS::CSEmkEventIns", Vtable = 0x2A62D40, Size = 0x1B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B0)]
public unsafe struct CSEmkEventIns
{
    [FieldOffset(0x0)]
    public CSEventIns Base;

    /// <summary>The EMEVD file that holds the event.</summary>
    [FieldOffset(0xA0)]
    [Source("instruction lookup CE3A10 takes it with the event header")]
    public nint EmevdFile;

    /// <summary>Header of the event in the file.</summary>
    [FieldOffset(0xA8)]
    [Source("instruction count is at 8 of it")]
    public nint EventHeader;

    [FieldOffset(0xB0)]
    [Source("5845D0 copies that many bytes of the arguments")]
    public int ArgumentSize;

    /// <summary>Arguments that InitializeEvent was given.</summary>
    [FieldOffset(0xB8)]
    [Source("5845D0 copies them for a finished event")]
    public nint Arguments;

    /// <summary>Index of the instruction that runs now.</summary>
    [FieldOffset(0xC0)]
    [Source("586280 reads the instruction at it and adds InstructionStep each time")]
    public int InstructionIndex;

    /// <summary>The EMEVD file that the current instruction is read from.</summary>
    [FieldOffset(0xC8)]
    [Source("586280 stores the file beside the instruction header, argument lookup CE3A30 starts from it")]
    public nint InstructionFile;

    /// <summary>Header of the instruction that runs now.</summary>
    [FieldOffset(0xD0)]
    [Source("instruction bank is at 0 and its ID at 4")]
    public nint InstructionHeader;

    /// <summary>Arguments of the current instruction with the event's own parameters filled in.</summary>
    [FieldOffset(0xD8)]
    [Source("the instruction handlers read their arguments from it, null means straight from the file")]
    public nint InstructionArguments;

    /// <summary>How many instructions to move on by next.</summary>
    [FieldOffset(0xE0)]
    [Source("1 after each instruction, skip and restart write the jump distance, 586280 adds it")]
    public int InstructionStep;

    /// <summary>The next instruction runs in the same frame; off once after a restart.</summary>
    [FieldOffset(0xE4)]
    [Source("586280 hands it to the update loop and sets it again, a restart clears it")]
    public bool RunNextInstructionNow;

    [FieldOffset(0xE8)]
    [Source("the cutscene instructions 2002 set it when they wait")]
    public bool IsWaitingForCutscene;

    [FieldOffset(0xF0)]
    [Source("constructor builds it with the update function of the event")]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask UpdateTask;

    /// <summary>How much the event writes to the debug log, 0 for nothing.</summary>
    [FieldOffset(0x120)]
    [Source("the event's function 583F60 returns it; from 1 on 584050 logs the end of a wait, from 3 on each change of the conditions (585380)")]
    public byte LogLevel;

    [FieldOffset(0x121)]
    public byte Unk_121;

    /// <summary>How many times the event restarted; wraps around at 256.</summary>
    [FieldOffset(0x123)]
    [Source("5843C0 adds 1 at each restart of the event, 583FE0 too")]
    public byte RestartCount;

    /// <summary>One bit for each of the first 512 instructions.</summary>
    [FieldOffset(0x124)]
    [Source("584050 tests the bit of InstructionIndex through 585E30 and stops the event there")]
    public fixed byte Breakpoints[64];

    /// <summary>The event is held at a breakpoint.</summary>
    [FieldOffset(0x164)]
    [Source("584050 sets it at a breakpoint and runs no instruction while it is set")]
    public bool IsAtBreakpoint;

    /// <summary>Go on from the breakpoint the event is held at.</summary>
    [FieldOffset(0x165)]
    [Source("584050 leaves out the breakpoint test when set, then clears it")]
    public bool SkipsBreakpoint;

    /// <summary>Run a single instruction.</summary>
    [FieldOffset(0x166)]
    [Source("584050 runs an instruction in spite of IsAtBreakpoint when set, then clears it")]
    public bool RunsOneInstruction;

    /// <summary>One bit for each of the first 512 instructions.</summary>
    [FieldOffset(0x167)]
    [Source("584050 leaves out an instruction whose bit is clear (585E30)")]
    public fixed byte EnabledInstructions[64];
}
