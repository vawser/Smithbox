using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAdhocTextScreen. A screen of plain text for debugging</summary>
[GameClass("CS::CSAdhocTextScreen", Vtable = 0x2B826E0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSAdhocTextScreen
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The object that draws the text</summary>
    [FieldOffset(0x8)]
    [Source("made here")]
    public CSAdhocTextScreenDrawEntity* DrawEntity;
}
