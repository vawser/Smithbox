using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GeomFlagSaveDataManagerImp. Holds the saved asset flags of each map</summary>
[GameClass("CS::GeomFlagSaveDataManagerImp", Vtable = 0x2A8CE38, Size = 0x189D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x189D8)]
public unsafe struct GeomFlagSaveDataMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of maps with saved asset flags.</summary>
    [FieldOffset(0x189D0)]
    [Source("counts the array of map ID and pointer pairs before it")]
    public long EntryCount;
}
