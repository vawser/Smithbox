using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ActPntManImp points to at 0x10. It has no vtable, so the game doesn't tell its name. One point the player can lock on to</summary>
[GameClass("NS_SPRJ::ActPntManImp+10", Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct LockOnPoint
{
    /// <summary>World position in metres</summary>
    [FieldOffset(0x0)]
    [Source("9D3470 copies the dummy poly's position here; 9C5FE0 measures distance and angle to it")]
    public Vector4 Position;

    /// <summary>Orientation of the character, three axes of four numbers</summary>
    [FieldOffset(0x10)]
    [Source("9D3470 copies the character's three axes here")]
    public fixed float ChrAxes[12];

    /// <summary>Corner with the smallest coordinates of the box around the character's model</summary>
    [FieldOffset(0x40)]
    [Source("9D3470 copies the character's box (9F3DE0, from the model's bone boxes in F57A30, which takes the minimum)")]
    public Vector4 ModelBoxMin;

    /// <summary>Corner with the largest coordinates of the box around the character's model</summary>
    [FieldOffset(0x50)]
    [Source("9D3470 copies the character's box (9F3DE0, F57A30 takes the maximum)")]
    public Vector4 ModelBoxMax;

    /// <summary>Position the camera and the screen checks use for a switch-only point: the matching normal lock-on point</summary>
    [FieldOffset(0x60)]
    [Source("9D3470 copies the position of the dummy poly 50 below the point's own here; 9C3930 uses it for a switch-only point")]
    public Vector4 CameraPosition;

    /// <summary>Metres added to the lock-on range for this point</summary>
    [FieldOffset(0x70)]
    [Source("9D3470 copies NpcParam.lockDist here; 9C5FE0 adds it to the lock-on range")]
    public byte RangeBonus;

    /// <summary>Number of the point: dummy poly 220 is 0; stays -1 for switch-only points and the camera point</summary>
    [FieldOffset(0x71)]
    [Source("9D3470 stores the dummy poly number less 220, only for 220 to 227; 9C3150 starts it at -1")]
    public sbyte PointIndex;

    /// <summary>
    /// Bit 0: IsLockable. Can be locked on to; off for switch-only points, which have IsSwitchOnly instead (9D3470 sets it for dummy polys 220 to 227 while the point is shown; 9C5FE0 takes such points as targets)<br/>
    /// Bit 1: IsSwitchOnly. Can only be switched to while already locked on, like the body parts of a large enemy (9D3470 sets it for dummy polys 270 to 277 while the point is shown; 9C5FE0 picks such points only while IsLockedOn is set)<br/>
    /// Bit 2: PushesCamera. Not a target: RangeBonus is the radius that keeps the camera out of the character (9D3470 sets it for dummy poly 228, with NpcParam.pushOutCamRegionRadius as its radius; the camera code 73C260 tests it)<br/>
    /// Bit 3: NoNewLock. The point can't be newly locked on to (9D3470 sets it when the character or its mask turns the point off; 9C5FE0 then keeps the point only when it is the locked one)<br/>
    /// </summary>
    [FieldOffset(0x72)]
    public byte Flags_72;
    public readonly bool IsLockable => (Flags_72 >> 0 & 1) != 0;
    public readonly bool IsSwitchOnly => (Flags_72 >> 1 & 1) != 0;
    public readonly bool PushesCamera => (Flags_72 >> 2 & 1) != 0;
    public readonly bool NoNewLock => (Flags_72 >> 3 & 1) != 0;

    /// <summary>Number of users that keep the point alive</summary>
    [FieldOffset(0x74)]
    [Source("9C5FE0 adds one per candidate; 9C3610 frees the point once nobody uses it")]
    public short UserCount;

    /// <summary>Handle of the character the point belongs to; FFFFFFFF once released</summary>
    [FieldOffset(0x78)]
    [Source("9C31F0 looks the character up with it; the assertion in 9C3610 calls it m_ownerHandle")]
    public uint OwnerHandle;

    /// <summary>Next lock-on point; 0 at the end</summary>
    [FieldOffset(0x80)]
    [Source("9C5FE0 walks the points through it")]
    public LockOnPoint* Next;
}
