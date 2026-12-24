using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrToughnessModule</summary>
[GameClass("NS_SPRJ::CSChrToughnessModule", Vtable = 0x2A8F2D8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSChrToughnessModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::CSToughnessDurability, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint ToughnessDurability;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x32)]
    public byte Unk_32;
}
