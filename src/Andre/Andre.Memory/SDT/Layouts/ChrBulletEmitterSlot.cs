using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrBulletEmitterSlot. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::ChrBulletEmitterSlot", Vtable = 0x29D0C50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct ChrBulletEmitterSlot
{
    [FieldOffset(0x0)]
    public FD4SlotBase Base;
}
