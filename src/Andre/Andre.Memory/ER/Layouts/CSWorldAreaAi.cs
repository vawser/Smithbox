using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAreaAi. AI data of a map area with a fixed number of blocks</summary>
[GameClass("CS::CSWorldAreaAi", Vtable = 0x2A28C38, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x20)]
    [Source("constructor 3826F0 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x28)]
    [Source("constructor 3826F0 stores it; 382A90 and 382810 walk that many blocks")]
    public int BlockCount;

    /// <summary>AI data of the blocks of the area, one after the other</summary>
    [FieldOffset(0x30)]
    [Source("constructor 3826F0 stores it; 382A90 walks it in steps of 80h")]
    public CSWorldBlockAi* Blocks;
}
