using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletTargetingSystemOwner. Stands for a bullet in its own target search</summary>
[GameClass("NS_SPRJ::SprjBulletTargetingSystemOwner", Vtable = 0x2A707D0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBulletTargetingSystemOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The bullet that searches</summary>
    [FieldOffset(0x8)]
    [Source("B21250 stores the bullet; B21340 and B21350 read its state and hit radius")]
    public CSBulletIns* Bullet;

    /// <summary>Character whose place, facing and team the search uses, or -1</summary>
    [FieldOffset(0x10)]
    [Source("B212E0 and six more virtual functions find a character with it through A4A050 and answer with that character's data")]
    public uint CharacterHandle;
}
