using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSBulletManagerImp points to at 0xC0. It has no vtable, so the game doesn't tell its name. An area around a bullet that acts on other bullets, made from Bullet.attachEffectType2</summary>
[GameClass("CS::CSBulletManagerImp+C0", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct BulletField
{
    /// <summary>Next field in the list</summary>
    [FieldOffset(0x0)]
    [Source("6A6F80 links the new field in front")]
    public BulletField* Next;

    /// <summary>The field is in use</summary>
    [FieldOffset(0x8)]
    [Source("set by 6A6F80, tested by 6AD1A0")]
    public bool IsActive;

    /// <summary>Bullet the field belongs to</summary>
    [FieldOffset(0x10)]
    [Source("690D80 passes the bullet's handle, 6AD1A0 looks the bullet up with it")]
    public ulong BulletHandle;

    /// <summary>Centre of the field</summary>
    [FieldOffset(0x20)]
    [Source("690D80 passes the bullet's position")]
    public Vector4 Position;

    /// <summary>How strongly bullets are pushed</summary>
    [FieldOffset(0x30)]
    [Source("690D80 passes 3 for the pushing kinds and 50 for kind 1, 6AD1A0 pushes bullets by it")]
    public float PushStrength;

    /// <summary>Radius of the field, in metres</summary>
    [FieldOffset(0x34)]
    [Source("690D80 passes the current hit radius of the state (6B5800), 6AD1A0 compares the distance with it")]
    public float Radius;

    /// <summary>Cosine of the angle of the area that the field acts in</summary>
    [FieldOffset(0x38)]
    [Source("690D80 passes what 6B5710 returns: the cosine of the angle from Bullet.activeAngle_forForce and activeMaxAngle_forForce; 6AD1A0 compares it with the cosine of a bullet's direction")]
    public float ForceAngleCos;

    /// <summary>What the field does to bullets</summary>
    [FieldOffset(0x3C)]
    [Source("690D80 passes 1 to 3 by Bullet.attachEffectType2, 6AD1A0 picks the effect by it")]
    public byte FieldType;

    /// <summary>Height added to the direction of the push, in metres</summary>
    [FieldOffset(0x40)]
    [Source("690D80 passes 4.5 for the kinds with strength 3 and -0.5 for the other")]
    public float PushHeightOffset;

    /// <summary>SFX played when the field takes a bullet, or -1</summary>
    [FieldOffset(0x44)]
    [Source("690D80 passes Bullet.sfxId_Hit or -1")]
    public int HitSfxId;

    /// <summary>SFX played when the field turns a bullet away, or -1</summary>
    [FieldOffset(0x48)]
    [Source("690D80 passes Bullet.sfxId_Flick or -1")]
    public int FlickSfxId;
}
