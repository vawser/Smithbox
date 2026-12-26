using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjBulletManagerImp points to at 0x70. It has no vtable, so the game doesn't tell its name. An area around a bullet that acts on other bullets, made from Bullet.attachEffectType</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp+70")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct BulletField
{
    /// <summary>Next field in the list</summary>
    [FieldOffset(0x0)]
    [Source("B1A5A0 and B1F020 follow it")]
    public BulletField* Next;

    /// <summary>The field is in use; it lasts one update and the bullet makes it anew</summary>
    [FieldOffset(0x8)]
    [Source("B1A5A0 sets it, B1F020 applies the field and clears it again")]
    public bool IsActive;

    /// <summary>Handle of the bullet the field belongs to</summary>
    [FieldOffset(0xC)]
    [Source("B1A5A0 stores the bullet's handle, B1F020 looks the bullet up with it")]
    public uint BulletHandle;

    /// <summary>Centre of the field</summary>
    [FieldOffset(0x10)]
    [Source("B1A5A0 copies the bullet's position; B1F020 measures the distance from it")]
    public Vector4 Position;

    /// <summary>How hard the field pushes bullets away</summary>
    [FieldOffset(0x20)]
    [Source("B13770 passes 50 for type 1 and 3 for types 2 and 3")]
    public float PushStrength;

    /// <summary>Radius of the field, in metres</summary>
    [FieldOffset(0x24)]
    [Source("B1F020 compares the distance with it")]
    public float Radius;

    /// <summary>A bullet that enters loses its velocity before it is pushed</summary>
    [FieldOffset(0x28)]
    [Source("B1F020 sets the velocity to 0 (B135F0) before the push when it is set; B13770 passes it for types 1, 4 and 5")]
    public bool StopsBullets;

    /// <summary>Bullet.attachEffectType: 1 and 2 push bullets with Bullet.isHitForceMagic, 3 those with isHitDarkForceMagic, 4 and 5 erase bullets with the A or B erase flag</summary>
    [FieldOffset(0x29)]
    [Source("B13770 passes Bullet.attachEffectType; 10B78E0 separates the erasing types, B12320 matches the types with the bullet's hit flags")]
    public byte FieldType;

    /// <summary>Height added to the push direction, in metres</summary>
    [FieldOffset(0x2C)]
    [Source("B1F020 adds it to the height of the push direction; -0.5 for type 1, 4.5 for types 2 and 3")]
    public float PushHeightOffset;
}
