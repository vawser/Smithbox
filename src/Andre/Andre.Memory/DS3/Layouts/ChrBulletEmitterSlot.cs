using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ChrBulletEmitterSlot. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::ChrBulletEmitterSlot", Vtable = 0x27C95B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct ChrBulletEmitterSlot
{
    [FieldOffset(0x0)]
    public FD4SlotBase Base;
}
