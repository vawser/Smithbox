using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrBulletEmitterSlot. Gives each emitter of a character a slot, so a new shot can find the ones that still fire</summary>
[GameClass("NS_SPRJ::ChrBulletEmitterSlot", Vtable = 0x29D0C50, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ChrBulletEmitterSlot
{
    [FieldOffset(0x0)]
    public FD4SlotBase Base;

    /// <summary>Character whose emitters it keeps</summary>
    [FieldOffset(0x48)]
    [Source("constructor 7D2CE0 gets it from the character's constructor 9E7A60; 9E58A0 hands it to each new slot")]
    public ChrIns* Owner;
}
