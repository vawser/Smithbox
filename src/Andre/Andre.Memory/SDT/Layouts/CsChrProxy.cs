using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsChrProxy</summary>
[GameClass("NS_SPRJ::CsChrProxy", Vtable = 0x2B825B8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CsChrProxy
{
    [FieldOffset(0x0)]
    public FrpgPhysIns Base;

    /// <summary>Not named yet. Seen: set through 104C590 to the result of 19DE730, by BC1B20; set to argument rcx; set through 104C520 to the result of 19DE730, by 7FB8F0.</summary>
    [FieldOffset(0x20)]
    public CsChrProxy* Unk_20;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or Ch); bits 2 tested; and 1.</summary>
    [FieldOffset(0x32)]
    public ushort Unk_32;

    /// <summary>Collision shape of the character</summary>
    [FieldOffset(0x38)]
    [Source("104E200 stores the shape CSHkShapeRepositoryImp gives it; 104D3D0 makes the Havok proxy with it")]
    public nint Shape;

    /// <summary>The Havok object that moves the character</summary>
    [FieldOffset(0x40)]
    [Source("104D3D0 makes it with 1051A70")]
    public CsHkCharacterProxy* CharacterProxy;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: compared with argument rdx; set to argument rdx.</summary>
    [FieldOffset(0x54)]
    public uint Unk_54;

    /// <summary>Height of the capsule in metres.</summary>
    [FieldOffset(0x58)]
    [Source("104E200 stores the first size it asks the shape repository for; 802DD0 passes CapsuleHeight")]
    public float ShapeHeight;

    /// <summary>Radius of the capsule in metres.</summary>
    [FieldOffset(0x5C)]
    [Source("104E200 stores the second size it asks the shape repository for; 802DD0 passes the capsule radius (BBF740)")]
    public float ShapeRadius;
}
