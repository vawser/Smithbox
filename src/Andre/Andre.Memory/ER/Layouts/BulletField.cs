using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSBulletManagerImp points to at 0x70. It has no vtable, so the game doesn't tell its name. An area around a bullet that acts on other bullets, made from Bullet.attachEffectType</summary>
[GameClass("CS::CSBulletManagerImp+70")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct BulletField
{
    /// <summary>Next field in the list</summary>
    [FieldOffset(0x0)]
    [Source("3A4DF0 follows it")]
    public BulletField* Next;

    /// <summary>The field is in use</summary>
    [FieldOffset(0x8)]
    [Source("set by 3A2860, tested before use")]
    public bool IsActive;

    /// <summary>Handle of the bullet the field belongs to</summary>
    [FieldOffset(0x10)]
    [Source("compared with the bullet's handle")]
    public ulong BulletHandle;

    /// <summary>Centre of the field</summary>
    [FieldOffset(0x20)]
    [Source("copied from the bullet each update")]
    public Vector4 Position;

    /// <summary>How hard the field pushes bullets away</summary>
    [FieldOffset(0x30)]
    [Source("3A2860 writes 50 for type 1 and 3 for type 3")]
    public float PushStrength;

    /// <summary>Radius of the field, in metres</summary>
    [FieldOffset(0x34)]
    [Source("3A92E0 compares the distance with it")]
    public float Radius;

    /// <summary>A bullet that enters loses its velocity before it is pushed</summary>
    [FieldOffset(0x38)]
    [Source("3A92E0 sets the velocity to 0 (399E50) before the push when it is set")]
    public bool StopsBullets;

    /// <summary>Bullet.attachEffectType: 1 pushes force-magic bullets, 2 draws flare bullets to it, 3 pushes dark force-magic bullets, 4 and 5 erase bullets with the A or B flag, 6 detonates remotely</summary>
    [FieldOffset(0x39)]
    [Source("Bullet.attachEffectType passed to 3A2860")]
    public byte FieldType;

    /// <summary>Height added to the push direction, in metres</summary>
    [FieldOffset(0x3C)]
    [Source("added to the height of the push direction; -0.5 for type 1, 4.5 for type 3")]
    public float PushHeightOffset;
}
