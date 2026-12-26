using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgFgImageRGB</summary>
[GameClass("NS_SPRJ::FrpgFgImageRGB", Vtable = 0x2A161A8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FrpgFgImageRGB
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
