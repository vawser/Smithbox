using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEmkEventIns. One running EMEVD event with its slot, instruction position and wait state.</summary>
[GameClass("CS::CSEmkEventIns", Vtable = 0x387CFD0, Size = 0x1D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct CSEmkEventIns
{
    [FieldOffset(0x0)]
    public CSEventIns Base;

    /// <summary>The EMEVD file that holds the event.</summary>
    [FieldOffset(0xC0)]
    [Source("A9BB70 reads the instructions from it")]
    public nint EmevdFile;

    /// <summary>Header of the event in the file.</summary>
    [FieldOffset(0xC8)]
    [Source("A97FA0 takes the instruction count at 8 of it, A979E0 the value at 28")]
    public nint EventHeader;

    /// <summary>Index of the instruction that runs now.</summary>
    [FieldOffset(0xE0)]
    [Source("A9BB70 reads the instruction at it and adds InstructionStep each time")]
    public int InstructionIndex;

    /// <summary>The EMEVD file that the current instruction is read from.</summary>
    [FieldOffset(0xE8)]
    [Source("A9BB70 stores the file beside the instruction header, argument lookup 1536BC0 starts from it")]
    public nint InstructionFile;

    /// <summary>Header of the instruction that runs now.</summary>
    [FieldOffset(0xF0)]
    [Source("A6BDD0 picks the handler by the bank at 0 of it, A7AB20 the instruction by the ID at 4")]
    public nint InstructionHeader;

    /// <summary>Arguments of the current instruction with the event's own parameters filled in.</summary>
    [FieldOffset(0xF8)]
    [Source("the instruction handlers read their arguments from it, null means straight from the file")]
    public nint InstructionArguments;

    /// <summary>How many instructions to move on by next.</summary>
    [FieldOffset(0x100)]
    [Source("A97A90 and A97FA0 write a jump distance, A9BB70 adds it")]
    public int InstructionStep;

    /// <summary>The next instruction runs in the same frame; off once after a restart.</summary>
    [FieldOffset(0x104)]
    [Source("inferred: A9BB70 hands it out when it moves to the next instruction and sets it to 1; A97FA0 clears it when the event restarts")]
    public bool RunNextInstructionNow;

    [FieldOffset(0x108)]
    [Source("A7BE20 (cutscene instructions) sets it, A97A90 clears it when the event moves on")]
    public bool IsWaitingForCutscene;

    [FieldOffset(0x110)]
    [Source("A97150 builds it with the update function of the event")]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask UpdateTask;

    /// <summary>One bit for each of the first 512 instructions: the event stops there.</summary>
    [FieldOffset(0x141)]
    [Source("A97BE0 tests the bit of the current instruction and then sets IsAtBreakpoint")]
    public fixed byte Breakpoints[64];

    /// <summary>The event is held at a breakpoint.</summary>
    [FieldOffset(0x181)]
    [Source("A97BE0 sets it when the current instruction has its bit in Breakpoints; A98850 then changes the mark in the event's debug line")]
    public bool IsAtBreakpoint;

    /// <summary>The next breakpoint test is left out, so that the event can go on from a breakpoint.</summary>
    [FieldOffset(0x182)]
    [Source("A97BE0 does not test Breakpoints while it is set and clears it afterwards")]
    public bool SkipsBreakpoint;

    /// <summary>Run a single instruction.</summary>
    [FieldOffset(0x183)]
    [Source("inferred: A98850 takes the usual mark while it is set even with IsAtBreakpoint; A98290 tests it in the update")]
    public bool RunsOneInstruction;

    /// <summary>One bit for each of the first 512 instructions: it may run.</summary>
    [FieldOffset(0x184)]
    [Source("inferred: A97150 sets the bit of each instruction of the event at the start")]
    public fixed byte EnabledInstructions[64];
}
