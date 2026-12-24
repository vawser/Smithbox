using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDamagePriorityCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSDamagePriorityCtrl", Vtable = 0x2A7C4E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSDamagePriorityCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
