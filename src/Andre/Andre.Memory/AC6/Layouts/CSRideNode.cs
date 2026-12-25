using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRideNode. One character's half of riding on another character</summary>
[GameClass("CS::CSRideNode", Vtable = 0x3825058, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct CSRideNode
{
    [FieldOffset(0x0)]
    public CSPairAnimNode Base;

    /// <summary>Step of the ride: 0 none, 1 and 2 lining up, 3 and 4 getting on, 5 and 6 riding; odd for the rider, even for the mount</summary>
    [FieldOffset(0x50)]
    [Source("8E79F0 sets 1 in the rider and 2 in the mount when a ride starts, 8E7D80 3 and 4 once both are in place, 8E6660 5 and 6 after that, 8E7090 and 8E79B0 0; 8E7E10 also handles 7 and 8, but nothing found sets them")]
    public int RideState;

    /// <summary>Dummy polygon of the mount the rider is held at, -1 for none</summary>
    [FieldOffset(0xB8)]
    [Source("8E7AD0 reads it from the mount's node and looks the dummy poly up on the mount to hold the rider there; -1 leaves the rider free")]
    public int RiderDummyPolyId;

    /// <summary>The character's body is held at a dummy poly of the mount</summary>
    [FieldOffset(0xC0)]
    [Source("8E7AD0 sets it when the mount has a dummy poly for the rider and hands that point to the character's model (12E2F50); 8E7090 clears it")]
    public bool IsHeldByMount;
}
