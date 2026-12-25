using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SmallBaseAttachPointManImp. Its size isn't known: the struct ends at the last field found. Points in the maps where small bases are placed.</summary>
[GameClass("CS::SmallBaseAttachPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SmallBaseAttachPointMan
{
    [FieldOffset(0x0)]
    [Source("first member of the tree at AttachedBaseMap")]
    public nint AttachedBaseMapAllocator;

    /// <summary>Head of a tree map from the entity ID of an attach point to the map placed there.</summary>
    [FieldOffset(0x8)]
    [Source("6581B0 (event test for the attached map) compares the map of an entry with a given one")]
    public nint AttachedBaseMap;

    [FieldOffset(0x18)]
    [Source("first member of the tree at 20 (6578E0)")]
    public nint PointIdMapAllocator;

    /// <summary>Tree of the attach points by number.</summary>
    [FieldOffset(0x20)]
    [Source("658250 looks up the number of each map point of region type 54 in it")]
    public nint PointIdMap;

    [FieldOffset(0x30)]
    [Source("first member of the tree at 38 (6579C0)")]
    public nint OwnedPointsAllocator;

    /// <summary>Attach point objects the manager owns.</summary>
    [FieldOffset(0x38)]
    [Source("destructor 657BB0 goes through it and deletes each object")]
    public nint OwnedPoints;

    [FieldOffset(0x48)]
    [Source("first member of the tree at 50")]
    public nint LoadedPointsAllocator;

    /// <summary>Attach point objects of the loaded maps.</summary>
    [FieldOffset(0x50)]
    [Source("658BB0 fills it for loaded points, 659250 takes an entry out")]
    public nint LoadedPoints;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    [Source("658250 tells it which map was loaded")]
    public CSEzVoidTask_CSEzTask PointHelper;
}
