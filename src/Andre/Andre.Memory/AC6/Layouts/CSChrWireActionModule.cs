using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrWireActionModule. Pulls the character to a point with a wire</summary>
[GameClass("CS::CSChrWireActionModule", Vtable = 0x3829E30, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrWireActionModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Point the wire pulls the character to.</summary>
    [FieldOffset(0x10)]
    [Source("90FD10 looks for a hit within TentativePlayerParam.wireMove_MaxDist and stores it; 90ECF0 moves towards it")]
    public Vector4 TargetPosition;

    /// <summary>Point the character is pulled towards, a little off the wire's own point.</summary>
    [FieldOffset(0x20)]
    [Source("90ECF0 stores TargetPosition moved by TentativePlayerParam.wireMove_VerticalOffsetDist and pulls the character towards it")]
    public Vector4 PullPosition;

    /// <summary>Distance in metres to the point the wire pulls to; the character can't get farther away.</summary>
    [FieldOffset(0x30)]
    [Source("90FEE0 stores the distance to TargetPosition; 90F640 keeps the character within it")]
    public float WireLength;

    /// <summary>How strongly the wire holds the character back, from 0 to 1.</summary>
    [FieldOffset(0x34)]
    [Source("90FEE0 raises it by TentativePlayerParam.wireMove_NoAccelAddBrakeRatePerSec or lowers it by wireMove_AccelSubBrakeRatePerSec, between 0 and 1")]
    public float BrakeRate;

    /// <summary>The wire pulled the character in this update.</summary>
    [FieldOffset(0x38)]
    [Source("90ECF0 sets it when it has pulled the character; 90FEE0 lowers BrakeRate for it and clears it")]
    public bool IsAccelerating;

    /// <summary>The wire held the character back in this update.</summary>
    [FieldOffset(0x39)]
    [Source("90F640 sets it when it has held the character back; 90FEE0 raises BrakeRate for it and clears it")]
    public bool IsBraking;

    /// <summary>The wire has a point to pull to.</summary>
    [FieldOffset(0x3A)]
    [Source("90FD10 sets it when it has found a point; 90EA30 and 90F640 check it for 1")]
    public bool HasTarget;

    /// <summary>Not named yet. Seen: compared with 0; set to 100h.</summary>
    [FieldOffset(0x3C)]
    public ushort Unk_3C;
}
