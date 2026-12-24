using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEventIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjEventIns", Vtable = 0x2768DD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x71)]
public unsafe struct SprjEventIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEntityIdProxy, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint EntityIdProxy;

    [FieldOffset(0x70)]
    public byte Unk_70;
}
