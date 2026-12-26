using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAdhocDrawImp. Draws plain text on the screen for tests and debugging</summary>
[GameClass("NS_SPRJ::SprjAdhocDrawImp", Vtable = 0x2B678D8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjAdhocDrawImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The text screen</summary>
    [FieldOffset(0x8)]
    [Source("FB3520 makes it; the test steps such as A9DCA0 print through it")]
    public AdhocTextScreen* TextScreen;
}
