using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsPlayerMenuCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CsPlayerMenuCtrl", Vtable = 0x2B19648)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CsPlayerMenuCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjMagicId, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MagicId;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>vtable of an embedded NS_SPRJ::CsChrMenuFlags, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint CsChrMenuFlags;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public MenuHandle MenuHandle;
}
