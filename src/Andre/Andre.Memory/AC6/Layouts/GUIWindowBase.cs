using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GuiFramework::GUIWindowBase</summary>
[GameClass("GuiFramework::GUIWindowBase", Vtable = 0x3FEC818, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GUIWindowBase
{
    [FieldOffset(0x0)]
    public GUIMsgReceiver Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +58 (Int16); points to an object: calls its virtual 18.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 18; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 48; points to an object: calls its virtual 78.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: is an index into a table; used in sub with GuiFramework::GUIWindowBase+5C; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;
}
