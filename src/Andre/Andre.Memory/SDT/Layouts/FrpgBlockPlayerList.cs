using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgBlockPlayerList. Players the user has blocked on the platform</summary>
[GameClass("NS_SPRJ::FrpgBlockPlayerList", Vtable = 0x29F8378, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FrpgBlockPlayerList
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the vector at 10, constructor 8D2F10")]
    public nint PlayersAllocator;

    /// <summary>Blocked players.</summary>
    [FieldOffset(0x10)]
    [Source("8D3500 reads the list from the platform now and then")]
    public nint PlayersBegin;

    [FieldOffset(0x18)]
    [Source("end of the same vector")]
    public nint PlayersEnd;

    [FieldOffset(0x20)]
    [Source("vector end of storage")]
    public nint PlayersCapacityEnd;

    /// <summary>Most blocked players that are read</summary>
    [FieldOffset(0x28)]
    [Source("8D3500 limits the number of entries to it; set to 1000")]
    public uint MaxPlayers;

    /// <summary>Seconds since the list was asked for last</summary>
    [FieldOffset(0x2C)]
    [Source("8D3500 adds the frame time and clears it when the interval is over; debug menu text Next Update Time")]
    public float ElapsedTime;

    /// <summary>Seconds between two reads of the list</summary>
    [FieldOffset(0x30)]
    [Source("8D3500 compares ElapsedTime with it; set to 300; debug menu text Check Interval Time")]
    public float UpdateInterval;

    /// <summary>True until the list has been read again</summary>
    [FieldOffset(0x34)]
    [Source("8D3500 reads the list while it is set; 8E4DC0 sets it as well")]
    public bool IsUpdateRequested;

    /// <summary>True to stop reading the list</summary>
    [FieldOffset(0x35)]
    [Source("debug menu text Debug Stop in 8D3200; 8D3500 does nothing while it is set")]
    public bool IsStoppedForDebug;
}
