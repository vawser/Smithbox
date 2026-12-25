using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMissionMan. Runs the mission: time and results.</summary>
[GameClass("CS::CSMissionMan", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSMissionMan
{
    /// <summary>The mission time that the HUD shows is running.</summary>
    [FieldOffset(0x8)]
    [Source("10D5F50 counts MissionRecord +94 up by the frame time while it is set, except in cutscenes; the HUD asks for it through AF9850")]
    public bool IsTimeRunning;

    /// <summary>The time spent in the mission is being counted.</summary>
    [FieldOffset(0x9)]
    [Source("10D5F50 counts MissionRecord +98 up while it is set; the map load step sets it at the end, the finish step clears it")]
    public bool IsPlayTimeRunning;

    /// <summary>The menu stopped the count of the time spent in the mission.</summary>
    [FieldOffset(0xA)]
    [Source("10D5F50 does not count MissionRecord +98 while it is set; the menu job A61F70 sets it")]
    public bool IsPlayTimeStopped;
}
