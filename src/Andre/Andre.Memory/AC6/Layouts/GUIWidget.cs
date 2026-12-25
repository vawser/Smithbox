using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GuiFramework::GUIWidget</summary>
[GameClass("GuiFramework::GUIWidget", Vtable = 0x3FED2A8, Size = 0x118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct GUIWidget
{
    [FieldOffset(0x0)]
    public GUIWindowBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 279A330.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: copied to GuiFramework::GUIWidget+90; compared with GuiFramework::GUIWidget+90; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with a calculation with GuiFramework::GUIWidget+88; compared with GuiFramework::GUIWidget+88; passed as rdx to 279A330.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt32); points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
