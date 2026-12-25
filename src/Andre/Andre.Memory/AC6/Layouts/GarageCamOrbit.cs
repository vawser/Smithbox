using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::ChrGarageCam points to at 0x230. It has no vtable, so the game doesn't tell its name. Moves the garage camera along a lane of points around the machine</summary>
[GameClass("CS::ChrGarageCam+230", Size = 0x74)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x74)]
public unsafe struct GarageCamOrbit
{
    /// <summary>Points of the lane the camera moves on</summary>
    [FieldOffset(0x10)]
    [Source("6ECFA0 walks the entries in steps of 30h")]
    public nint LanePoints;

    /// <summary>End of the entries in LanePoints</summary>
    [FieldOffset(0x18)]
    [Source("6ECFA0 takes the difference to LanePoints as the number of points; 6EB860 sets it to LanePoints to empty the list")]
    public nint LanePointsEnd;

    /// <summary>Asset that holds the points and the animation of the lane</summary>
    [FieldOffset(0x28)]
    [Source("6EB860 stores the asset found for the row; 6ED910 finds the asset from it")]
    public ulong LaneAssetHandle;

    /// <summary>Entity ID of the map points that make up the lane</summary>
    [FieldOffset(0x30)]
    [Source("6EDA40 makes it from the map number and laneCamPointIdx of the row; 6EB860 gives it to 15711B0, which goes through the map points with this ID")]
    public uint LaneRegionId;

    /// <summary>Point on the machine the camera moves with</summary>
    [FieldOffset(0x40)]
    [Source("6EB860 starts it with StartPoint; 6EC040 stores the position of the dummy poly baseDmyPolyId of the player's machine here each frame; 634FE90 adds the difference to the camera position")]
    public Vector4 BasePoint;

    /// <summary>Where the point was when the lane began</summary>
    [FieldOffset(0x50)]
    [Source("6EB860 stores the position of a point of the lane asset, or a fixed one; 634FE90 takes it off again")]
    public Vector4 StartPoint;

    /// <summary>Way along the lane</summary>
    [FieldOffset(0x60)]
    [Source("6EBEA0 adds the sideways stick value and keeps it between 0 and LaneLength; 6EB860 clears it")]
    public float LanePosition;

    /// <summary>How far the camera has moved up from the lane</summary>
    [FieldOffset(0x64)]
    [Source("6EBEA0 adds the upward stick value and keeps it between the two limits that 6ECFA0 reads from the lane points; 634FE90 adds it to the Y of the camera position")]
    public float LaneHeight;

    /// <summary>Length of the lane</summary>
    [FieldOffset(0x68)]
    [Source("6EBEA0 limits LanePosition with it; 6EB860 clears it")]
    public float LaneLength;

    /// <summary>Time in the animation of the lane asset, in seconds</summary>
    [FieldOffset(0x6C)]
    [Source("6EB860 stores laneCamStartFrame of the row divided by 30; 6EBEA0 adds the stick and sets it as the time of the asset's animation")]
    public float AnimTime;

    /// <summary>Camera the lane belongs to</summary>
    [FieldOffset(0x70)]
    [Source("6EB860 stores its fourth argument, for which 6EC040 passes the camera number at the end of the animation, endCameraId or beginCameraId when played backwards; a negative one gets no lane asset")]
    public int CameraId;
}
