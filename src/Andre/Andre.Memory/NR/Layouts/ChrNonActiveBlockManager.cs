using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrNonActiveBlockManagerImp. Its size isn't known: the struct ends at the last field found. Keeps character data received for map blocks that aren't loaded yet</summary>
[GameClass("CS::ChrNonActiveBlockManagerImp", Vtable = 0x2C1BE38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x619)]
public unsafe struct ChrNonActiveBlockManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of map blocks with waiting data</summary>
    [FieldOffset(0x610)]
    [Source("function 525A60 walks this many entries and hands the data to the block once it loads")]
    public long BlockCount;

    /// <summary>Data for map blocks that aren't loaded is kept</summary>
    [FieldOffset(0x618)]
    [Source("function 5264F0 sets it and 526500 clears it; 525A60 does nothing when it is off")]
    public bool IsEnabled;
}
