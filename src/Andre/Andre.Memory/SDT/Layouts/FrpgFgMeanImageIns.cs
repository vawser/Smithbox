using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgFgMeanImageIns</summary>
[GameClass("NS_SPRJ::FrpgFgMeanImageIns", Vtable = 0x2A161B8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FrpgFgMeanImageIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public FrpgFgImageRGB FgImageRGB;
}
