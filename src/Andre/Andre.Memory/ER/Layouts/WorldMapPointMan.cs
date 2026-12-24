using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldMapPointManImplement. Its size isn't known: the struct ends at the last field found. Holds the world map points placed in the loaded maps</summary>
[GameClass("CS::CSWorldMapPointManImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct WorldMapPointMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Tree of each loaded map's world map points, by map ID.</summary>
    [FieldOffset(0x8)]
    [Source("every lookup walks this tree by map ID")]
    public nint MapPoints;

    /// <summary>Number of maps in the tree.</summary>
    [FieldOffset(0x10)]
    [Source("grows and shrinks with the tree")]
    public long MapCount;

    [FieldOffset(0x18)]
    public CSFixedList_int_3 FixedList_int_3;

    [FieldOffset(0xB0)]
    public CSFixedList_int_3 FixedList_int_3_B0;

    [FieldOffset(0x148)]
    public uint Unk_148;

    [FieldOffset(0x14C)]
    public uint Unk_14C;

    [FieldOffset(0x158)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x390)]
    public ulong Unk_390;

    [FieldOffset(0x398)]
    public ulong Unk_398;
}
