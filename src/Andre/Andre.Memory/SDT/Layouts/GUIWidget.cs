using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUIWidget</summary>
[GameClass("GuiFramework::GUIWidget", Vtable = 0x3273F58, Size = 0x118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct GUIWidget
{
    [FieldOffset(0x0)]
    public GUIWindowBase Base;

    /// <summary>Not named yet. Seen: copied to GuiFramework::GUIWidget+90; compared with GuiFramework::GUIWidget+90; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with a calculation with GuiFramework::GUIWidget+88; compared with GuiFramework::GUIWidget+88; set to GuiFramework::GUIWidget+88.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: points to an object: reads its +14 (UInt32); points to an object: reads its +24 (UInt32); points to an object: reads its +20 (UInt32).</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
