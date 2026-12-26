using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ComManipulator. Lets the AI control a character.</summary>
[GameClass("NS_SPRJ::ComManipulator", Vtable = 0x29D2FB8, Size = 0x3C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C0)]
public unsafe struct ComManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>The object that runs the AI of the character.</summary>
    [FieldOffset(0x340)]
    [Source("7E5000 takes it from the pool of SprjAiThink")]
    public CSAiThink* AiThink;

    /// <summary>Gives the AI its view of the character: position, rotation, state.</summary>
    [FieldOffset(0x348)]
    [Source("7E5000 sets up the AI with it")]
    public SprjComThinkOwner AiThinkOwner;

    /// <summary>Not named yet. Seen: passed as rdx to A4B740; passed as rdx to A4B7E0; passed as rdx to A4B790.</summary>
    [FieldOffset(0x360)]
    public uint Unk_360;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x368)]
    public nint TargetAccessorBase;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::ChrManipulator+10 MoveInput; copied to NS_SPRJ::ChrManipulator+C0 StickMoveInput; passed as xmm1 to 7DCCE0.</summary>
    [FieldOffset(0x380)]
    public Vector4 Unk_380;

    /// <summary>Where the character stands on the navmesh.</summary>
    [FieldOffset(0x3A0)]
    [Source("7E4010 stores its argument, 7E5000 hands it to 64A960 when it takes a SprjAiThink")]
    public ChrNavimeshFace* Navimesh;

    /// <summary>Map ID the AI is made for.</summary>
    [FieldOffset(0x3A8)]
    [Source("7E4010 stores its argument, 7E5000 makes the AI for it")]
    public int MapId;

    /// <summary>NpcParam row for the AI.</summary>
    [FieldOffset(0x3B0)]
    [Source("7E4010 stores its argument, 7E5000 makes the AI with it")]
    public int NpcParamId;

    /// <summary>NpcThinkParam row for the AI.</summary>
    [FieldOffset(0x3B4)]
    [Source("7E4010 stores its argument, 7E5000 makes the AI with it")]
    public int NpcThinkParamId;
}
