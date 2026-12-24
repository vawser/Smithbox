using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ComManipulator. Lets the AI control a character.</summary>
[GameClass("CS::ComManipulator", Vtable = 0x2C09558, Size = 0x190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct ComManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>The object that runs the AI of the character.</summary>
    [FieldOffset(0xC0)]
    [Source("3A4110 takes it from AiThinkPool")]
    public CSAiThink* AiThink;

    /// <summary>Gives the AI its view of the character: position, rotation, state.</summary>
    [FieldOffset(0xC8)]
    [Source("3A4110 sets up the AI with it")]
    public CSComThinkOwner AiThinkOwner;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    /// <summary>Map ID the AI is made for.</summary>
    [FieldOffset(0x178)]
    [Source("same use as in ER, function 3A3C60")]
    public int MapId;

    /// <summary>NpcParam row for the AI.</summary>
    [FieldOffset(0x17C)]
    [Source("272C10 looks NpcParam up with it")]
    public int NpcParamId;

    /// <summary>NpcThinkParam row for the AI.</summary>
    [FieldOffset(0x180)]
    [Source("272C10 looks NpcThinkParam up with it")]
    public int NpcThinkParamId;
}
