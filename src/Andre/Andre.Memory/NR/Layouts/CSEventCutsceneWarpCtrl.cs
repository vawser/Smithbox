using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventCutsceneWarpCtrl. Warps the player to another map after a cutscene (EMEVD 2002[11]).</summary>
[GameClass("CS::CSEventCutsceneWarpCtrl", Vtable = 0x2C2B8F0, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSEventCutsceneWarpCtrl
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventCutsceneWarpCtrl Base;

    /// <summary>A warp waits for the end of the cutscene.</summary>
    [FieldOffset(0xA8)]
    [Source("60FED0 sets it with the two members below")]
    public bool IsRequested;

    /// <summary>Map to warp to.</summary>
    [FieldOffset(0xAC)]
    [Source("60FED0 stores it, called by the cutscene instruction 596E50")]
    public int MapId;

    /// <summary>Where in the map to warp to.</summary>
    [FieldOffset(0xB0)]
    [Source("60FED0 stores it beside MapId")]
    public int DestinationEntityId;
}
