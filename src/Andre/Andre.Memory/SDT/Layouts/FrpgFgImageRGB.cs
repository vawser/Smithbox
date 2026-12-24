using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgFgImageRGB. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::FrpgFgImageRGB", Vtable = 0x2A161A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FrpgFgImageRGB
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
