using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp+4AC10 points to at 0x100. It has no vtable, so the game doesn't tell its name. One character of a swarm.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+4AC10+100", Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct BoidsUnit
{
    [FieldOffset(0x0)]
    [Source("AI Lua RegisterBoidsUnit (5E71B0) stores the character's handle, 5A4AA0 finds the character with it")]
    public int CharacterHandle;

    /// <summary>Number the script gave the character.</summary>
    [FieldOffset(0x4)]
    [Source("AI Lua RegisterBoidsUnit stores its number, RemoveBoidsUnit searches it")]
    public int UnitId;

    /// <summary>Clan the character belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("5A5500 finds the clan with it")]
    public int ClanId;

    /// <summary>The place in the swarm, as a target the AI can move to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5A43F0 builds it with 612660")]
    public SprjBoidsTarget Target;

    /// <summary>Place the character should move to.</summary>
    [FieldOffset(0x30)]
    [Source("5A4AA0 stores the average of the places the neighbours call for, or the own position when that is less than 1 metre away")]
    public Vector4 Position;

    /// <summary>Place around the target for this character.</summary>
    [FieldOffset(0x40)]
    [Source("5A2C50 spreads the members over 300 degrees around the target of the leader when the leader is within 6 metres of it; 5A4AA0 goes there")]
    public Vector4 SurroundPosition;

    /// <summary>Neighbour on one side of the chain, null for none.</summary>
    [FieldOffset(0x50)]
    [Source("5A4AA0 averages the places of the neighbours, its assertion calls it m_leftConnectParts.unit")]
    public nint LeftUnit;

    /// <summary>0 not connected, 1 found an end of another clan to connect to, 2 connected.</summary>
    [FieldOffset(0x58)]
    [Source("5A4AA0 and 5A23F0 use LeftUnit for 2")]
    public int LeftConnectState;

    /// <summary>Neighbour on the other side of the chain, null for none.</summary>
    [FieldOffset(0x60)]
    [Source("the assertion of 5A4AA0 calls it m_rightConnectParts.unit")]
    public nint RightUnit;

    /// <summary>0 not connected, 1 found an end of another clan to connect to, 2 connected.</summary>
    [FieldOffset(0x68)]
    [Source("5A2710 follows RightUnit from member to member while it is 2")]
    public int RightConnectState;

    [FieldOffset(0x70)]
    [Source("5A2C50 sets it with SurroundPosition; 5A3910 clears it each frame")]
    public bool HasSurroundPosition;
}
