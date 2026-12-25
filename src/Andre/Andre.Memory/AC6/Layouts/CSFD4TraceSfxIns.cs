using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4TraceSfxIns. A visual effect drawn along a line of points, such as a trail.</summary>
[GameClass("CS::CSFD4TraceSfxIns", Vtable = 0x3B106D8, Size = 0x380)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x380)]
public unsafe struct CSFD4TraceSfxIns
{
    [FieldOffset(0x0)]
    public CSFD4SingleSfxIns Base;

    [FieldOffset(0x370)]
    public uint Unk_370;

    /// <summary>Points of the line, a 3x4 matrix each.</summary>
    [FieldOffset(0x378)]
    [Source("161EED0 allocates 30h bytes for each; 161FE20 reads the first and the last")]
    public nint Points;
}
