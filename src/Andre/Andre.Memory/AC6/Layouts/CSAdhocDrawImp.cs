using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAdhocDrawImp. Draws plain text on the screen for tests and debugging</summary>
[GameClass("CS::CSAdhocDrawImp", Vtable = 0x3A9C050, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSAdhocDrawImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The text screen</summary>
    [FieldOffset(0x8)]
    [Source("1394470 makes it; debug displays print through it, as 49D1D0")]
    public CSAdhocTextScreen* TextScreen;
}
