using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrNonActiveBlockManagerImp. Keeps character data received for map blocks that aren't loaded yet</summary>
[GameClass("CS::ChrNonActiveBlockManagerImp", Vtable = 0x2A510D0, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct ChrNonActiveBlockManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of map blocks with waiting data</summary>
    [FieldOffset(0x310)]
    [Source("function 514940 walks this many entries and hands the data to the block once it loads")]
    public long BlockCount;

    /// <summary>Data for map blocks that aren't loaded is kept</summary>
    [FieldOffset(0x318)]
    [Source("functions 515130 and 515140 switch it with the world's characters; 514940 does nothing when it is off")]
    public bool IsEnabled;
}
