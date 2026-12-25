using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventCutsceneWarpCtrl. Warps the player to another map after a cutscene (EMEVD 2002[11]).</summary>
[GameClass("CS::CSEventCutsceneWarpCtrl", Vtable = 0x2A773A8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSEventCutsceneWarpCtrl
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventCutsceneWarpCtrl Base;

    /// <summary>A warp waits for the end of the cutscene.</summary>
    [FieldOffset(0xA8)]
    [Source("5FEA60, the step StandBy, goes on to WaitFinishCutscene when it is set")]
    public bool IsRequested;

    /// <summary>Map to warp to.</summary>
    [FieldOffset(0xAC)]
    [Source("STEP_WaitFinishCutscene splits it into the four map numbers for the warp")]
    public int MapId;

    [FieldOffset(0xB0)]
    [Source("STEP_WaitFinishCutscene passes it to the warp beside the map numbers")]
    public int DestinationEntityId;
}
