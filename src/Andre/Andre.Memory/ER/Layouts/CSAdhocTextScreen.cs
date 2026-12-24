using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAdhocTextScreen</summary>
[GameClass("CS::CSAdhocTextScreen", Vtable = 0x2B826E0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSAdhocTextScreen
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>Points to a CS::CSAdhocTextScreenDrawEntity</summary>
    [FieldOffset(0x8)] public nint AdhocTextScreenDrawEntity;
}
