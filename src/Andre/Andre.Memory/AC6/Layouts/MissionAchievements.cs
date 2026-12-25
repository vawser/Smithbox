using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0x50. It has no vtable, so the game doesn't tell its name. Best results of the missions, in three lists by the kind of mission.</summary>
[GameClass("CS::GameDataMan+50", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct MissionAchievements
{
    /// <summary>Results of the story missions.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 43C5D0 creates the first list from the table 4CAA298: name \"Normal\", mission type 0")]
    public MissionResultList* NormalMissions;

    /// <summary>Results of the story missions in hard mode.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 43C5D0 creates the second list from the table 4CAA298: name \"Hard\", mission type 0 with the hard mark")]
    public MissionResultList* HardMissions;

    /// <summary>Results of the training missions.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 43C5D0 creates the third list from the table 4CAA298: name \"Training\", mission type 3")]
    public MissionResultList* TrainingMissions;
}
