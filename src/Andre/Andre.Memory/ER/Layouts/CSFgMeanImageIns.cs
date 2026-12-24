using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFgMeanImageIns</summary>
[GameClass("CS::CSFgMeanImageIns", Vtable = 0x29D3640, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSFgMeanImageIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSFgImageRGB FgImageRGB;
}
