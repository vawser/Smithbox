using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaAi. AI data of a map area with a fixed number of blocks</summary>
[GameClass("CS::CSWorldAreaAi", Vtable = 0x2C07050, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSWorldAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x20)]
    [Source("constructor 3378D0 stores it; 337B20 walks that many blocks")]
    public int BlockCount;

    /// <summary>AI data of the blocks of the area, one after the other</summary>
    [FieldOffset(0x28)]
    [Source("constructor 3378D0 stores it; 337B20 walks it in steps of 40h and compares the map ID")]
    public CSWorldBlockAi* Blocks;
}
