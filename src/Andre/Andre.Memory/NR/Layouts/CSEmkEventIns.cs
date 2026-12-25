using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmkEventIns. One running EMEVD event with its slot, instruction position and wait state.</summary>
[GameClass("CS::CSEmkEventIns", Vtable = 0x2C24DF8, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSEmkEventIns
{
    [FieldOffset(0x0)]
    public CSEventIns Base;

    /// <summary>Not named yet. Seen: used in EMEVD 2000[00] Initialize Event; passed as r9 to 5AB8A0; copied to another object.</summary>
    [FieldOffset(0x8C)]
    public byte Unk_8C;

    /// <summary>The EMEVD file that holds the event.</summary>
    [FieldOffset(0x90)]
    [Source("same use as in ER, function 599040")]
    public nint EmevdFile;

    /// <summary>Header of the event in the file.</summary>
    [FieldOffset(0x98)]
    [Source("5AB3B0 reads the instruction count at 8 of it")]
    public nint EventHeader;

    /// <summary>Size of Arguments in bytes.</summary>
    [FieldOffset(0xA0)]
    [Source("5AD230 returns it, 5AB3B0 copies that many bytes of the arguments")]
    public int ArgumentSize;

    /// <summary>Arguments that InitializeEvent was given.</summary>
    [FieldOffset(0xA8)]
    [Source("5AD230 returns it, 5AB3B0 copies them for a finished event")]
    public nint Arguments;

    /// <summary>Index of the instruction that runs now.</summary>
    [FieldOffset(0xB0)]
    [Source("5AD2B0 adds InstructionStep to it and reads the instruction there")]
    public int InstructionIndex;

    /// <summary>The EMEVD file that the current instruction is read from.</summary>
    [FieldOffset(0xB8)]
    [Source("5AD2B0 stores the file beside the instruction header, argument lookup E2A470 starts from it")]
    public nint InstructionFile;

    /// <summary>Header of the instruction that runs now.</summary>
    [FieldOffset(0xC0)]
    [Source("instruction bank is at 0 and its ID at 4")]
    public nint InstructionHeader;

    /// <summary>Arguments of the current instruction with the event's own parameters filled in.</summary>
    [FieldOffset(0xC8)]
    [Source("the instruction handlers read their arguments from it, null means straight from the file")]
    public nint InstructionArguments;

    /// <summary>How many instructions to move on by next.</summary>
    [FieldOffset(0xD0)]
    [Source("5AD2B0 adds it to InstructionIndex and sets it back to 1, a restart writes the jump distance")]
    public int InstructionStep;

    /// <summary>The next instruction runs in the same frame; off once after a restart.</summary>
    [FieldOffset(0xD4)]
    [Source("5AB3B0 clears it on a restart, 5AD2B0 sets it")]
    public bool RunNextInstructionNow;

    [FieldOffset(0xD8)]
    [Source("596E50 of the cutscene instructions sets it, 5AB010 clears it when the wait is over")]
    public bool IsWaitingForCutscene;

    /// <summary>Not named yet. Seen: returned by 5AAF80 virtual CS::CSEmkEventIns[60]; set to argument rdx; set to 0.</summary>
    [FieldOffset(0xD9)]
    public byte Unk_D9;

    /// <summary>How much the event writes to the debug log, 0 for nothing.</summary>
    [FieldOffset(0xDA)]
    [Source("the event's function 5AAF70 returns it and 5AB000 sets it; from 1 on 5AB010 logs the end of a wait")]
    public byte LogLevel;

    [FieldOffset(0xDB)]
    public byte Unk_DB;

    /// <summary>How many times the event restarted; wraps around at 256.</summary>
    [FieldOffset(0xDD)]
    [Source("5AB3B0 adds 1 at each restart")]
    public byte RestartCount;

    /// <summary>How many of the event's waits ended; wraps around at 256.</summary>
    [FieldOffset(0xDE)]
    [Source("5AB010 adds 1 when 5AC0A0 says so after a wait has ended")]
    public byte FinishedWaitCount;

    /// <summary>One bit for each of the first 512 instructions, for debugging: the event stops at those that are set.</summary>
    [FieldOffset(0xDF)]
    [Source("5AB010 tests the bit of InstructionIndex and stops the event there")]
    public fixed byte Breakpoints[64];

    /// <summary>The event is held at a breakpoint.</summary>
    [FieldOffset(0x11F)]
    [Source("5AB010 sets it at a breakpoint and runs no instruction while it is set")]
    public bool IsAtBreakpoint;

    /// <summary>Go on from the breakpoint the event is held at.</summary>
    [FieldOffset(0x120)]
    [Source("5AB010 leaves out the breakpoint test when set, then clears it")]
    public bool SkipsBreakpoint;

    /// <summary>Run a single instruction while the event is held.</summary>
    [FieldOffset(0x121)]
    [Source("5AB010 runs an instruction in spite of IsAtBreakpoint when set, then clears it")]
    public bool RunsOneInstruction;

    /// <summary>One bit for each of the first 512 instructions, for debugging: those with a cleared bit don't run.</summary>
    [FieldOffset(0x122)]
    [Source("constructor 5AAAA0 sets the bits, 5AB010 leaves out an instruction with a cleared bit")]
    public fixed byte EnabledInstructions[64];

    /// <summary>Record of the event in CSEmkSystem.DebugInfosHead; null otherwise.</summary>
    [FieldOffset(0x168)]
    [Source("constructor 5AAAA0 stores the record that 5AEC10 makes, only when a debug setting is on")]
    public nint DebugInfo;
}
