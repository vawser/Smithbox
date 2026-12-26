using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp+4AC10 points to at 0x1210. It has no vtable, so the game doesn't tell its name. A chain of connected characters in a swarm.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+4AC10+1210", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct BoidsClan
{
    [FieldOffset(0x0)]
    [Source("5A4020 searches the clans by it")]
    public int ClanId;

    /// <summary>Left end of the chain.</summary>
    [FieldOffset(0x20)]
    [Source("5A23F0 tries to connect it, its assertion calls it m_leftUnit")]
    public nint LeftmostUnit;

    /// <summary>Right end of the chain.</summary>
    [FieldOffset(0x28)]
    [Source("5A23F0 tries to connect it, its assertion calls it m_rightUnit")]
    public nint RightmostUnit;

    /// <summary>The character the others follow.</summary>
    [FieldOffset(0x30)]
    [Source("5A2F60 takes the unit in the middle of the chain; 5A1F90 draws it as the leader")]
    public nint Leader;

    /// <summary>Number of characters in the chain.</summary>
    [FieldOffset(0x38)]
    [Source("5A4350 removes the clan when it is 0")]
    public int MemberCount;
}
