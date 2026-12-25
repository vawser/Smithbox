using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAreaTalk. Talk data of a map area with a fixed number of blocks</summary>
[GameClass("CS::CSWorldAreaTalk", Vtable = 0x2C05248, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSWorldAreaTalk
{
    [FieldOffset(0x0)]
    public CSWorldAreaTalkBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x78)]
    [Source("constructor EAC8F0 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x80)]
    [Source("constructor EAC8F0 stores it; EACA90 walks that many blocks")]
    public int BlockCount;

    /// <summary>Talk data of the blocks of the area, one after the other</summary>
    [FieldOffset(0x88)]
    [Source("constructor EAC8F0 stores it; EACA90 walks it in steps of A8h")]
    public CSWorldBlockTalk* Blocks;
}
