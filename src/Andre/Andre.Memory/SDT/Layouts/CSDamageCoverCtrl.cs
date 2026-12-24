using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDamageCoverCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSDamageCoverCtrl", Vtable = 0x2A7C300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSDamageCoverCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
