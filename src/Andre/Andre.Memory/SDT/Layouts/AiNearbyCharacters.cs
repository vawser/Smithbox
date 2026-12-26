using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x8DF0. It has no vtable, so the game doesn't tell its name. Characters that stand in the way.</summary>
[GameClass("NS_SPRJ::SprjAiThink+8DF0", Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct AiNearbyCharacters
{
    [FieldOffset(0x0)]
    [Source("constructor 5AB9D0")]
    public CSAiThink* AiThink;

    /// <summary>Characters found by the last search.</summary>
    [FieldOffset(0x10)]
    [Source("5AC0E0 copies it from a search in which 5B3060 counts up to 8")]
    public int Count;

    /// <summary>First of the characters.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 5AB9D0 clears 8 entries of 0x40 bytes, 5AC0E0 copies them from a search that 5B3060 fills")]
    public AiNearbyCharacter First;

    /// <summary>The list was made in this frame.</summary>
    [FieldOffset(0x220)]
    [Source("5AC0E0 sets it after a search, 5ABCC0 clears it in every update without one; 5ABBC0 searches again when it is off")]
    public bool IsUpToDate;

    /// <summary>Seconds until the next search.</summary>
    [FieldOffset(0x224)]
    [Source("5ABCC0 counts it down, 5AC0E0 starts it again with 0.2 and up to 0.4 more by chance")]
    public float TimeUntilSearch;
}
