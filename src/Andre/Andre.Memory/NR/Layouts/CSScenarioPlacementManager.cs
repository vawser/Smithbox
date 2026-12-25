using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScenarioPlacementManagerImp. Decides which map variant stands at which small base place, from ScenarioPlacementParam.</summary>
[GameClass("CS::CSScenarioPlacementManagerImp", Vtable = 0x2CDD778, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSScenarioPlacementManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the tree at PlacementMap")]
    public nint PlacementMapAllocator;

    /// <summary>Head of a tree map from the number of a place to the ScenarioPlacementParam row used there.</summary>
    [FieldOffset(0x10)]
    [Source("FCE0E0 fills it from ScenarioPlacementParam, FCDB80 looks a place up")]
    public nint PlacementMap;

    [FieldOffset(0x18)]
    [Source("element count of the tree at PlacementMap")]
    public ulong PlacementCount;

    /// <summary>Scenario section the placements were made for.</summary>
    [FieldOffset(0x20)]
    [Source("FCD1D0 copies GameDataMan.ScenarioSection; FCE0E0 takes only rows with this number in ScenarioPlacementParam.conditionScenarioId")]
    public ushort ScenarioSection;

    /// <summary>Variant that the rows must have.</summary>
    [FieldOffset(0x22)]
    [Source("FCD1D0 works it out from ScenarioSection; FCE0E0 takes only rows with this ScenarioPlacementParam.conditionScenarioStage")]
    public byte ScenarioVariant;
}
