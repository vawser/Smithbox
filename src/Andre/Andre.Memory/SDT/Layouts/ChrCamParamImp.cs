using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrCamParamImp. Camera params in use by the player camera and the two blends between them</summary>
[GameClass("NS_SPRJ::ChrCamParamImp", Vtable = 0x29A7228, Size = 0x400)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x400)]
public unsafe struct ChrCamParamImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>CameraParam row in use, worked out from both blends.</summary>
    [FieldOffset(0x8)]
    [Source("7374E0 writes the blend of 7381D0 here")]
    public fixed byte CurrentCameraParam[480];

    /// <summary>CameraParam values the blend of the action starts from.</summary>
    [FieldOffset(0x1E8)]
    [Source("7374E0 copies CurrentCameraParam here when ActionId changes")]
    public fixed byte BlendSourceParam[480];

    /// <summary>CameraParam row of the current action.</summary>
    [FieldOffset(0x3C8)]
    [Source("7374E0 reads it from the CameraSetParam slot; debug text \"blend destination\"")]
    public int CameraParamId;

    /// <summary>LockCamParam row of the current action.</summary>
    [FieldOffset(0x3CC)]
    [Source("7374E0 reads it from the CameraSetParam slot")]
    public int LockCameraParamId;

    /// <summary>CameraSetParam row the map gives for the place of the player; -1 none.</summary>
    [FieldOffset(0x3D0)]
    [Source("737450 stores the value of the map (734570); debug text \"camera set from MapStudio\"")]
    public int MapCameraSetId;

    /// <summary>CameraSetParam row set by an event, used before MapCameraSetId; -1 none.</summary>
    [FieldOffset(0x3D4)]
    [Source("737440 stores what EMEVD gives (901110); debug text \"camera set from EventMaker\"")]
    public int EventCameraSetId;

    /// <summary>CameraSetParam row the change of the set starts from.</summary>
    [FieldOffset(0x3D8)]
    [Source("7374E0 blends from it")]
    public int SourceCameraSetId;

    /// <summary>CameraSetParam row in use.</summary>
    [FieldOffset(0x3DC)]
    [Source("7374E0 blends to it")]
    public int CameraSetId;

    /// <summary>Length of the change from one set to the next (seconds).</summary>
    [FieldOffset(0x3E0)]
    [Source("7374E0 divides SetBlendTime by it")]
    public float SetBlendDuration;

    /// <summary>Seconds since the set was changed.</summary>
    [FieldOffset(0x3E4)]
    [Source("7374E0 counts it up")]
    public float SetBlendTime;

    /// <summary>Slot of the CameraSetParam row an animation asks for; 1 is the default.</summary>
    [FieldOffset(0x3E8)]
    [Source("animation event B51420 stores it (737430, 1 to 45); 7374E0 sets it back to 1")]
    public int RequestedActionId;

    /// <summary>Slot of the CameraSetParam row in use, starting at 1.</summary>
    [FieldOffset(0x3EC)]
    [Source("7374E0 copies RequestedActionId here when it changes")]
    public int ActionId;

    /// <summary>Length of the change from one action to the next (seconds).</summary>
    [FieldOffset(0x3F0)]
    [Source("7374E0 takes beginTime or endTime of the CameraSetParam slot")]
    public float ActionBlendDuration;

    /// <summary>Seconds since ActionId changed.</summary>
    [FieldOffset(0x3F4)]
    [Source("7374E0 counts it up")]
    public float ActionBlendTime;

    /// <summary>CameraSetParam row forced by a debug menu; -1 none.</summary>
    [FieldOffset(0x3F8)]
    [Source("debug menu 736FC0; 7374E0 takes it first")]
    public int DebugCameraSetId;

    /// <summary>Last slot an animation asked for.</summary>
    [FieldOffset(0x3FC)]
    [Source("7374E0 keeps RequestedActionId here for the debug menu 736FC0")]
    public int LastRequestedActionId;
}
