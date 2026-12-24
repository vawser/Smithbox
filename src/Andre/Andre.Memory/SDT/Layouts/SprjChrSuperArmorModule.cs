using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrSuperArmorModule</summary>
[GameClass("NS_SPRJ::SprjChrSuperArmorModule", Vtable = 0x2A8D610, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjChrSuperArmorModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::CSSuperArmorDurability, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint SuperArmorDurability;

    [FieldOffset(0x38)]
    public byte Unk_38;
}
