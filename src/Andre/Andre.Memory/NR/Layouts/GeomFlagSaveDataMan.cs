using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GeomFlagSaveDataManagerImp. Holds the saved asset flags of each map</summary>
[GameClass("CS::GeomFlagSaveDataManagerImp", Vtable = 0x2C347A8, Size = 0x189D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x189D8)]
public unsafe struct GeomFlagSaveDataMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of maps with saved asset flags.</summary>
    [FieldOffset(0x189D0)]
    [Source("constructor 726070 clears it, place after the entries as in ER")]
    public long EntryCount;
}
