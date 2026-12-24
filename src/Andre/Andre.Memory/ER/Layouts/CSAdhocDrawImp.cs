using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAdhocDrawImp. Draws plain text on the screen for tests and debugging</summary>
[GameClass("CS::CSAdhocDrawImp", Vtable = 0x2B825C0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSAdhocDrawImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The text screen</summary>
    [FieldOffset(0x8)]
    [Source("made here; the debug steps print through it")]
    public CSAdhocTextScreen* TextScreen;
}
