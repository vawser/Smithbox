using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SmallBaseAttachPointManImp. Its size isn't known: the struct ends at the last field found. Points in the maps where small bases are placed.</summary>
[GameClass("CS::SmallBaseAttachPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SmallBaseAttachPointMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Head of a tree map from the entity ID of an attach point to the map placed there.</summary>
    [FieldOffset(0x8)]
    [Source("6581B0 (event test for the attached map) compares the map of an entry with a given one")]
    public nint AttachedBaseMap;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    [Source("658250 tells it which map was loaded")]
    public CSEzVoidTask_CSEzTask PointHelper;
}
