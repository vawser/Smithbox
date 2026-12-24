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

    [FieldOffset(0x120)]
    public byte Unk_120;

    [FieldOffset(0x121)]
    public byte Unk_121;

    [FieldOffset(0x164)]
    public byte Unk_164;

    [FieldOffset(0x165)]
    public byte Unk_165;

    [FieldOffset(0x166)]
    public byte Unk_166;
}
