using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GuiFramework::GUIListView</summary>
[GameClass("GuiFramework::GUIListView", Vtable = 0x3FF04F8, Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct GUIListView
{
    [FieldOffset(0x0)]
    public GUIWidget Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: set to the result of 27B23A0; points to a table of 8-byte steps (UInt64); compared with argument rdx.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: compared with GuiFramework::GUIListView+130; compared with argument rdx; passed as rdx to 27ACD70.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;
}
