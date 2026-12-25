using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldAreaChrBase. Characters of one map area</summary>
[GameClass("CS::WorldAreaChrBase", Vtable = 0x2A51270, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct WorldAreaChrBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructors 5162F0 and 5196D0 store their argument, the entry of the area in the world information")]
    public nint AreaInfo;
}
