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

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)]
    public nint TargetAccessorBase;

    [FieldOffset(0x150)]
    [Source("vector allocator, constructor 3A3C60")]
    public nint TargetsAllocator;

    /// <summary>Targets for the character's attacks, 0x50 bytes each.</summary>
    [FieldOffset(0x158)]
    [Source("3A4930 empties it and has 271560 fill it from the AI, then hands copies out")]
    public nint TargetsBegin;

    [FieldOffset(0x160)]
    [Source("271560 raises it by 0x50 for each target")]
    public nint TargetsEnd;

    [FieldOffset(0x168)]
    [Source("271560 compares TargetsEnd with it before it adds a target")]
    public nint TargetsCapacityEnd;

    /// <summary>Handle of the character the AI controls.</summary>
    [FieldOffset(0x170)]
    [Source("constructor 3A3C60 takes it from the character, 3A4110 uses it to set up the AI")]
    public long CharacterHandle;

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
