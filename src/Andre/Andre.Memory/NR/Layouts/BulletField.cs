using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSBulletManagerImp points to at 0x70. It has no vtable, so the game doesn't tell its name. An area around a bullet that acts on other bullets, made from Bullet.attachEffectType</summary>
[GameClass("CS::CSBulletManagerImp+70")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct BulletField
{
    /// <summary>Next field in the list</summary>
    [FieldOffset(0x0)]
    [Source("same use as in ER, function 3595B0")]
    public BulletField* Next;

    /// <summary>The field is in use</summary>
    [FieldOffset(0x8)]
    [Source("set by 359C80, tested before use")]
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
    [Source("359C80 writes 50 for type 1 and 3 for type 3")]
    public float PushStrength;

    /// <summary>Radius of the field, in metres</summary>
    [FieldOffset(0x34)]
    [Source("361320 compares the distance with it")]
    public float Radius;

    /// <summary>A bullet that enters loses its velocity before it is pushed</summary>
    [FieldOffset(0x38)]
    [Source("function 361320 sets a bullet's velocity to 0 (34EED0) before the push when it is set; 34F130 sets it for types 1, 4 and 5")]
    public bool StopsBullets;

    /// <summary>Bullet.attachEffectType: 1 pushes force-magic bullets, 2 draws flare bullets to it, 3 pushes dark force-magic bullets, 4 and 5 erase bullets with the A or B flag; 34F130 makes no field for other types</summary>
    [FieldOffset(0x39)]
    [Source("Bullet.attachEffectType passed to 359C80")]
    public byte FieldType;

    /// <summary>Height added to the push direction, in metres</summary>
    [FieldOffset(0x3C)]
    [Source("function 34F130 passes -0.5 for type 1 and 4.5 for type 3")]
    public float PushHeightOffset;
}
