using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FdpChrGenderMapper</summary>
[GameClass("NS_SPRJ::FdpChrGenderMapper", Vtable = 0x2A82678, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct FdpChrGenderMapper
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjFD4MdlMtx MdlMtx;

    /// <summary>Not named yet. Seen: set to argument r8.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to the result of 15FC520 sets up or destroys hkaSkeletonMapper; passed as rcx to 16556D0; passed as rcx to 15FD5D0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
