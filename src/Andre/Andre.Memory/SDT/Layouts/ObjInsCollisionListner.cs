using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ObjInsCollisionListner. Is told when an object hits something and asks for the sound and the SFX of the hit</summary>
[GameClass("NS_SPRJ::ObjInsCollisionListner", Vtable = 0x29E8F50, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct ObjInsCollisionListner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The object it belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 881840 stores its argument")]
    public ObjIns* Object;

    /// <summary>Metres the object dropped between the last two hits; negative when it rose.</summary>
    [FieldOffset(0x10)]
    [Source("881900 takes the height of this hit from the height of LastContactPosition")]
    public float DropSinceContact;

    /// <summary>Material the object landed on.</summary>
    [FieldOffset(0x14)]
    [Source("881900 stores the hit material of what the broken object fell on; 881CB0 picks the SFX with it (870380)")]
    public int LandingMaterialId;

    /// <summary>The object has not hit anything yet.</summary>
    [FieldOffset(0x18)]
    [Source("881840 sets it, 881900 tests it at every hit")]
    public bool IsFirstContact;

    /// <summary>The landing SFX was already asked for.</summary>
    [FieldOffset(0x19)]
    [Source("881900 sets it with IsLandingSfxRequested when an object that is already broken lands on ground that is not steep, and asks for no second one")]
    public bool IsLandingSfxDone;

    /// <summary>The SFX of a broken object that lands is to be shown.</summary>
    [FieldOffset(0x1A)]
    [Source("881CB0 tests and clears it and starts the SFX")]
    public bool IsLandingSfxRequested;

    /// <summary>The contact sound is to be played.</summary>
    [FieldOffset(0x1B)]
    [Source("881900 sets it only for an object that is not broken, 881CB0 tests and clears it and plays the contact sound (8705E0)")]
    public bool IsContactSoundRequested;

    /// <summary>Position of the last hit.</summary>
    [FieldOffset(0x20)]
    [Source("881900 stores it, 881CB0 plays the sound there")]
    public Vector4 LastContactPosition;

    /// <summary>Impulse of the hardest hit.</summary>
    [FieldOffset(0x30)]
    [Source("881900 keeps the largest value")]
    public float StrongestImpulse;

    /// <summary>Position of the hardest hit.</summary>
    [FieldOffset(0x40)]
    [Source("881900 stores it with the largest impulse")]
    public Vector4 StrongestImpulsePosition;

    /// <summary>Speed of the fastest hit.</summary>
    [FieldOffset(0x54)]
    [Source("881900 keeps the largest value")]
    public float StrongestSpeed;

    /// <summary>Position of the fastest hit.</summary>
    [FieldOffset(0x60)]
    [Source("881900 stores it with the largest speed")]
    public Vector4 StrongestSpeedPosition;
}
