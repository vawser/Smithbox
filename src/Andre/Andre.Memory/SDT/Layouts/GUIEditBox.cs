using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUIEditBox</summary>
[GameClass("GuiFramework::GUIEditBox", Vtable = 0x32746A0, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GUIEditBox
{
    [FieldOffset(0x0)]
    public GUIWidget Base;

    /// <summary>Points to a GuiFramework::GUITextEditorUtil</summary>
    [FieldOffset(0x118)]
    public nint GUITextEditorUtil;

    /// <summary>Points to a GuiFramework::GUITimer</summary>
    [FieldOffset(0x120)]
    public nint GUITimer;

    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64); address passed as rcx to 4820A0; tested for 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt16); tested for 0; set to 0.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: compared with a calculation with GuiFramework::GUIWindowBase+5C; passed as r9 to 4A2F70; used in sub with a calculation with GuiFramework::GUIEditBox+13C.</summary>
    [FieldOffset(0x138)]
    public ushort Unk_138;

    /// <summary>Not named yet. Seen: compared with a calculation with GuiFramework::GUIWindowBase+5E; used in sub with a calculation with GuiFramework::GUIEditBox+140; used in add with a calculation with GuiFramework::GUIEditBox+140.</summary>
    [FieldOffset(0x13A)]
    public ushort Unk_13A;

    /// <summary>Not named yet. Seen: used in sub with a calculation with GuiFramework::GUIWindowBase+5C; add a calculation with GuiFramework::GUIWindowBase+5C; set to 80008h.</summary>
    [FieldOffset(0x13C)]
    public ushort Unk_13C;

    /// <summary>Not named yet. Seen: used in sub with GuiFramework::GUIEditBox+140; used in sub with a calculation with GuiFramework::GUIWindowBase+5E.</summary>
    [FieldOffset(0x13E)]
    public ushort Unk_13E;

    /// <summary>Not named yet. Seen: used in add with GuiFramework::GUIEditBox+142; sub GuiFramework::GUIEditBox+13E; add GuiFramework::GUIEditBox+142.</summary>
    [FieldOffset(0x140)]
    public ushort Unk_140;

    /// <summary>Not named yet. Seen: add GuiFramework::GUIEditBox+140; used in add with a calculation with GuiFramework::GUIEditBox+140; addss a calculation with GuiFramework::GUIEditBox+140.</summary>
    [FieldOffset(0x142)]
    public ushort Unk_142;

    /// <summary>Not named yet. Seen: bits 2 tested; bits 1 tested; and -4.</summary>
    [FieldOffset(0x144)]
    public uint Unk_144;
}
