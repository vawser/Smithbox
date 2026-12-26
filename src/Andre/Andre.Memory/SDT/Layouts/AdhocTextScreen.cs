using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::AdhocTextScreen. A screen of plain text for debugging</summary>
[GameClass("NS_SPRJ::AdhocTextScreen", Vtable = 0x2B679F0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AdhocTextScreen
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The object that draws the text</summary>
    [FieldOffset(0x8)]
    [Source("FB38B0 makes it (50h bytes)")]
    public AdhocTextScreenDrawEntity* DrawEntity;
}
