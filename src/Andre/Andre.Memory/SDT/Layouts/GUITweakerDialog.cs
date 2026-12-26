using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUITweakerDialog</summary>
[GameClass("GuiFramework::GUITweakerDialog", Vtable = 0x3274210, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GUITweakerDialog
{
    [FieldOffset(0x0)]
    public GUIAutoVLayoutScroll Base;

    /// <summary>Not named yet. Seen: copied to GuiFramework::GUITweakerDialog+140; compared with GuiFramework::GUITweakerDialog+140; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: compared with GuiFramework::GUITweakerDialog+138; compared with a calculation with GuiFramework::GUITweakerDialog+138; add 8.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: compared with GuiFramework::GUITweakerDialog+140; sub GuiFramework::GUITweakerDialog+138.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: copied to GuiFramework::GUITweakerDialog+160; compared with GuiFramework::GUITweakerDialog+160; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>Not named yet. Seen: compared with GuiFramework::GUITweakerDialog+158; compared with a calculation with GuiFramework::GUITweakerDialog+158; points to an object: reads its +FFFFFFFFFFFFFFF8 (UInt64).</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: compared with GuiFramework::GUITweakerDialog+160; sub GuiFramework::GUITweakerDialog+158.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;
}
