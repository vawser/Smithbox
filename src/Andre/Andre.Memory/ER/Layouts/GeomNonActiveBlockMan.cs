using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GeomNonActiveBlockManagerImp. Keeps the state of assets in map blocks that are not loaded</summary>
[GameClass("CS::GeomNonActiveBlockManagerImp", Vtable = 0x2A8CF58, Size = 0x820)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x820)]
public unsafe struct GeomNonActiveBlockMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Asset states are kept for unloaded blocks.</summary>
    [FieldOffset(0x8)]
    [Source("every function returns when it is 0")]
    public bool IsEnabled;

    /// <summary>Number of blocks with kept states.</summary>
    [FieldOffset(0x818)]
    [Source("counts the array of 0x20 byte entries before it")]
    public long EntryCount;
}
