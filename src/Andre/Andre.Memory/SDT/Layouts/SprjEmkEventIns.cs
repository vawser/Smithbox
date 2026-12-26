using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEmkEventIns. One running EMEVD event with its slot, instruction position and wait state.</summary>
[GameClass("NS_SPRJ::SprjEmkEventIns", Vtable = 0x296E0A0, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct SprjEmkEventIns
{
    [FieldOffset(0x0)]
    public SprjEventIns Base;

    /// <summary>The EMEVD file that holds the event.</summary>
    [FieldOffset(0x80)]
    [Source("constructor 65D560 stores it")]
    public nint EmevdFile;

    /// <summary>Header of the event in the file.</summary>
    [FieldOffset(0x88)]
    [Source("constructor 65D560 stores it, the instruction count is at 8 of it")]
    public nint EventHeader;

    /// <summary>Size of Arguments in bytes.</summary>
    [FieldOffset(0x90)]
    [Source("65FA30 stores it, 65FB40 hands it out with Arguments")]
    public int ArgumentSize;

    /// <summary>Arguments that InitializeEvent was given.</summary>
    [FieldOffset(0x98)]
    [Source("65FA30 copies them, 65FC30 fills them into the arguments of each instruction")]
    public nint Arguments;

    /// <summary>Index of the instruction that runs now.</summary>
    [FieldOffset(0xA0)]
    [Source("65FC30 reads the instruction at it and adds InstructionStep each time")]
    public int InstructionIndex;

    /// <summary>The EMEVD file that the current instruction is read from.</summary>
    [FieldOffset(0xA8)]
    [Source("65FC30 stores the file beside the instruction header")]
    public nint InstructionFile;

    /// <summary>Header of the instruction that runs now.</summary>
    [FieldOffset(0xB0)]
    [Source("65FC30; instruction bank is at 0 and its ID at 4")]
    public nint InstructionHeader;

    /// <summary>Arguments of the current instruction with the event's own parameters filled in.</summary>
    [FieldOffset(0xB8)]
    [Source("65FC30 stores it, null means straight from the file")]
    public nint InstructionArguments;

    /// <summary>How many instructions to move on by next.</summary>
    [FieldOffset(0xC0)]
    [Source("65FC30 adds it and sets it to 1 again, skip and restart write the jump distance")]
    public int InstructionStep;

    /// <summary>The next instruction runs in the same frame; off once after a restart.</summary>
    [FieldOffset(0xC4)]
    [Source("65FC30 hands it to the update loop and sets it again, a restart clears it")]
    public bool RunNextInstructionNow;

    /// <summary>Map whose event layer decides which instructions are skipped, the same as MapId.</summary>
    [FieldOffset(0xC8)]
    [Source("65D560 hands it the map of the event; 65FD80 looks up the event layer of that map in CSEventLayerManagerImp")]
    public int LayerMapId;

    [FieldOffset(0xD0)]
    [Source("the cutscene instructions 908540, 90B150, 90D5C0 and 90DFC0 set it when they wait")]
    public bool IsWaitingForCutscene;

    /// <summary>Page of the event in the debug menu.</summary>
    [FieldOffset(0xD8)]
    [Source("65D920 makes it, 65D690 removes it")]
    public nint DebugMenu;

    /// <summary>One bit for each of the first 512 instructions.</summary>
    [FieldOffset(0xE0)]
    [Source("65F980 tests the bit of an instruction")]
    public fixed byte Breakpoints[64];

    /// <summary>The event is held at a breakpoint.</summary>
    [FieldOffset(0x120)]
    [Source("65DA70 sets it at a breakpoint; 65DD20 runs no instruction while it is set")]
    public bool IsAtBreakpoint;

    /// <summary>Go on from the breakpoint the event is held at.</summary>
    [FieldOffset(0x121)]
    [Source("65DD20 leaves out the breakpoint test when set, then clears it")]
    public bool SkipsBreakpoint;

    /// <summary>Run a single instruction.</summary>
    [FieldOffset(0x122)]
    [Source("65DD20 runs an instruction in spite of IsAtBreakpoint when set, then clears it")]
    public bool RunsOneInstruction;

    /// <summary>One bit for each of the first 512 instructions; a cleared one is not run.</summary>
    [FieldOffset(0x123)]
    [Source("constructor 65D560 sets the bit of every instruction of the event, 65F980 tests it")]
    public fixed byte EnabledInstructions[64];
}
