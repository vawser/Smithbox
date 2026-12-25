using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldBlockAi. Its size isn't known: the struct ends at the last field found. AI data of one map block</summary>
[GameClass("CS::CSWorldBlockAi", Vtable = 0x2C07260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct CSWorldBlockAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block</summary>
    [FieldOffset(0x8)]
    [Source("constructor 338220 stores its argument; the map ID is read from it")]
    public nint BlockInfo;

    /// <summary>Map area the block belongs to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 338220 stores its argument")]
    public CSWorldAreaAiBase* Area;

    /// <summary>Map ID of the block</summary>
    [FieldOffset(0x18)]
    [Source("constructor 338220 copies it from BlockInfo; 337B20 compares it")]
    public int MapId;
}
