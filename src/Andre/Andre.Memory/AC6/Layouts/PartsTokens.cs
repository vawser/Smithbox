using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0x68. It has no vtable, so the game doesn't tell its name. Tokens the player earned in missions, kept when the mission is cleared.</summary>
[GameClass("CS::GameDataMan+68", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct PartsTokens
{
    [FieldOffset(0x0)]
    [Source("constructor 479B90, first member of the map at 8")]
    public nint StatesAllocator;

    /// <summary>Map from the PartsTokenParam ID to its state: 0 not obtained, 1 obtained in the running mission, 2 kept.</summary>
    [FieldOffset(0x8)]
    [Source("1198520 finds a token by its number in it and returns its state; the debug menu 1199B60 shows 0, 1 and 2 with different marks, 119A400 confirms them after a cleared mission or drops them after a failed one")]
    public nint States;

    /// <summary>Number of tokens in the map.</summary>
    [FieldOffset(0x10)]
    [Source("size of the map at States")]
    public long StateCount;
}
