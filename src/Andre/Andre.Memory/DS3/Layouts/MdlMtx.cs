using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::MdlMtx. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::MdlMtx", Vtable = 0x2809E70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct MdlMtx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>vtable of an embedded NS_SPRJ::MdlMtx, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint MdlMtx_18;
}
