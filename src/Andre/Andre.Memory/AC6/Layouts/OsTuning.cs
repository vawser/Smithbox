using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerGameData points to at 0x1368. It has no vtable, so the game doesn't tell its name. OS tuning of the player. The points left are the points of all unlocked OsReinforcePoint rows minus the cost of the levels.</summary>
[GameClass("CS::PlayerGameData+1368", Size = 0x54)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct OsTuning
{
    /// <summary>Level of each OS tuning entry.</summary>
    [FieldOffset(0x0)]
    [Source("48A3D0 sets the level of an OsReinforce row, up to its maxLevel; 48AE30 adds up their cost")]
    public fixed int Levels[20];

    /// <summary>True when every entry is at its highest level.</summary>
    [FieldOffset(0x50)]
    [Source("48A3D0 stores the result of 48AD40 after a level reached its maximum")]
    public bool AreAllAtMaximum;
}
