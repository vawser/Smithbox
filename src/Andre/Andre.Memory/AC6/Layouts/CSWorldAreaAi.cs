using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAreaAi. AI data of a map area with a fixed number of blocks</summary>
[GameClass("CS::CSWorldAreaAi", Vtable = 0x37BD1D8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x28)]
    [Source("663410 goes through as many entries of Blocks")]
    public int BlockCount;

    /// <summary>AI data of the blocks of the area, one after the other</summary>
    [FieldOffset(0x30)]
    [Source("663410 steps through it by B0h, 66336B looks a map ID up in it")]
    public CSWorldBlockAi* Blocks;
}
