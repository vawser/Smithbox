using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CsChrProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CsChrProxy")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9C)]
public unsafe struct CsChrProxy
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rcx to 2509A89.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CsChrProxy+0.</summary>
    [FieldOffset(0x20)]
    public CsChrProxy* Unk_20;

    /// <summary>Collision shape of the character</summary>
    [FieldOffset(0x40)]
    [Source("14767B0 asks CSHkShapeRepositoryImp for a shape of a given height and radius and stores it")]
    public nint Shape;

    /// <summary>The Havok object that moves the character</summary>
    [FieldOffset(0x48)]
    [Source("14746B0 reads the place of the character from it")]
    public CsHkCharacterProxy* CharacterProxy;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +18 (UInt32); points to an object: reads its +28 (UInt64).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to a new object of D0h bytes.</summary>
    [FieldOffset(0x68)]
    public nint Unk_68;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes.</summary>
    [FieldOffset(0x70)]
    public nint Unk_70;

    /// <summary>Collects what the character touches</summary>
    [FieldOffset(0x78)]
    [Source("14755E0 makes the first of two with 1470E40")]
    public CSCharacterProxyHitsCollector* HitsCollector;

    /// <summary>Second collector of what the character touches</summary>
    [FieldOffset(0x80)]
    [Source("14755E0 makes the second of two with 1470E40")]
    public CSCharacterProxyHitsCollector* HitsCollector2;

    /// <summary>Height of the capsule in metres.</summary>
    [FieldOffset(0x94)]
    [Source("14767B0 stores the first size it asks the shape repository for")]
    public float ShapeHeight;

    /// <summary>Radius of the capsule in metres.</summary>
    [FieldOffset(0x98)]
    [Source("14767B0 stores the second size it asks the shape repository for")]
    public float ShapeRadius;
}
