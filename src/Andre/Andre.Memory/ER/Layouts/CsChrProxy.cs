using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CsChrProxy</summary>
[GameClass("CS::CsChrProxy", Vtable = 0x2B96BB0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CsChrProxy
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSPhysIns+0 (on CS::CsChrProxy); set through C5BB50 to the result of 1EBD430, by 45F000; set through C5BB50 to the result of 1EBD430, by 4EFA00.</summary>
    [FieldOffset(0x60)]
    public CsChrProxy* Unk_60;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or Ch); bits 2 tested; and 1.</summary>
    [FieldOffset(0x7A)]
    public ushort Unk_7A;

    /// <summary>Collision shape of the character</summary>
    [FieldOffset(0x80)]
    [Source("C5E010 stores the shape CSHkShapeRepositoryImp gives it; C5D050 makes the Havok proxy with it")]
    public nint Shape;

    /// <summary>The Havok object that moves the character</summary>
    [FieldOffset(0x88)]
    [Source("C5D050 makes it with C64850")]
    public CsHkCharacterProxy* CharacterProxy;

    /// <summary>Collects what the character touches</summary>
    [FieldOffset(0xA8)]
    [Source("C5BFD0 makes the first of two with C5A370")]
    public CSCharacterProxyHitsCollector* HitsCollector;

    /// <summary>Second collector of what the character touches</summary>
    [FieldOffset(0xB0)]
    [Source("C5BFD0 makes the second of two with C5A370")]
    public CSCharacterProxyHitsCollector* HitsCollector2;

    /// <summary>Not named yet. Seen: passed as rdx to C5B8C0; tested for 0; set to -1.</summary>
    [FieldOffset(0xB8)]
    public uint Unk_B8;

    /// <summary>Height of the capsule in metres.</summary>
    [FieldOffset(0xBC)]
    [Source("C5E010 stores the first size it asks the shape repository for")]
    public float ShapeHeight;

    /// <summary>Radius of the capsule in metres.</summary>
    [FieldOffset(0xC0)]
    [Source("C5E010 stores the second size it asks the shape repository for")]
    public float ShapeRadius;
}
