using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::AdhocTextScreen</summary>
[GameClass("NS_SPRJ::AdhocTextScreen", Vtable = 0x2B679F0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AdhocTextScreen
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a NS_SPRJ::AdhocTextScreenDrawEntity</summary>
    [FieldOffset(0x8)]
    public nint AdhocTextScreenDrawEntity;
}
