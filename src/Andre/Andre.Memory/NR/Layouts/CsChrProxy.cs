using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CsChrProxy</summary>
[GameClass("CS::CsChrProxy", Vtable = 0x2C9E6A0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CsChrProxy
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSPhysIns+0 (on CS::CsChrProxy); set through D951A0 to the result of 214E8D0, by 466AA0; set through D951A0 to 0, by 4FC1E0.</summary>
    [FieldOffset(0x60)]
    public CsChrProxy* Unk_60;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or Ch); or 1.</summary>
    [FieldOffset(0x7A)]
    public ushort Unk_7A;

    /// <summary>Collision shape of the character.</summary>
    [FieldOffset(0x80)]
    [Source("D97810 stores the shape CSHkShapeRepositoryImp gives it; D967A0 makes the Havok proxy with it")]
    public nint Shape;

    /// <summary>The Havok object that moves the character.</summary>
    [FieldOffset(0x88)]
    [Source("D967A0 makes it with D9E8A0")]
    public CsHkCharacterProxy* CharacterProxy;

    /// <summary>Collects what the character touches.</summary>
    [FieldOffset(0xA8)]
    [Source("D954A0 makes the first of two with D936C0")]
    public CSCharacterProxyHitsCollector* HitsCollector;

    /// <summary>Second collector of what the character touches.</summary>
    [FieldOffset(0xB0)]
    [Source("D954A0 makes the second of two with D936C0")]
    public CSCharacterProxyHitsCollector* HitsCollector2;

    /// <summary>Not named yet. Seen: passed as rdx to D94F00; tested for 0; set to -1.</summary>
    [FieldOffset(0xB8)]
    public uint Unk_B8;

    /// <summary>Height of the capsule in metres.</summary>
    [FieldOffset(0xBC)]
    [Source("D97810 stores the first size it asks the shape repository for")]
    public float ShapeHeight;

    /// <summary>Radius of the capsule in metres.</summary>
    [FieldOffset(0xC0)]
    [Source("D97810 stores the second size it asks the shape repository for")]
    public float ShapeRadius;
}
