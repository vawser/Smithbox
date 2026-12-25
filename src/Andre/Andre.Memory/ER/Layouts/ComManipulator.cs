using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ComManipulator. Lets the AI control a character.</summary>
[GameClass("CS::ComManipulator", Vtable = 0x2A2ED80, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct ComManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>The object that runs the AI of the character.</summary>
    [FieldOffset(0xC0)]
    [Source("3CE000 takes it from AiThinkPool")]
    public CSAiThink* AiThink;

    /// <summary>Gives the AI its view of the character: position, rotation, state.</summary>
    [FieldOffset(0xC8)]
    [Source("3CE000 sets up the AI with it")]
    public CSComThinkOwner AiThinkOwner;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)]
    public nint TargetAccessorBase;

    /// <summary>Handle of the character the AI controls.</summary>
    [FieldOffset(0x150)]
    [Source("constructor 3CDE20 takes it from the character, 3CE000 gives it to 37B3E0 with the AI's map ID")]
    public long CharacterHandle;

    /// <summary>Map ID the AI is made for.</summary>
    [FieldOffset(0x158)]
    [Source("3CE000 passes it to 37B3E0, which fills CSAiThink.MapId")]
    public int MapId;

    /// <summary>NpcParam row for the AI.</summary>
    [FieldOffset(0x15C)]
    [Source("2C2D80 looks NpcParam up with it")]
    public int NpcParamId;

    /// <summary>NpcThinkParam row for the AI.</summary>
    [FieldOffset(0x160)]
    [Source("2C2D80 looks NpcThinkParam up with it")]
    public int NpcThinkParamId;
}
