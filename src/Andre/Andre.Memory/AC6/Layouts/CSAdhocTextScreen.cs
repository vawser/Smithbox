using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAdhocTextScreen. A screen of plain text for debugging</summary>
[GameClass("CS::CSAdhocTextScreen", Vtable = 0x3A9C1A8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSAdhocTextScreen
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The object that draws the text</summary>
    [FieldOffset(0x8)]
    [Source("constructor 13948A0 makes it, destructor 1394940 frees it")]
    public CSAdhocTextScreenDrawEntity* DrawEntity;

    /// <summary>Not named yet. Seen: set to the result of 2DC810; passed as rdx to 13954F0.</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;
}
