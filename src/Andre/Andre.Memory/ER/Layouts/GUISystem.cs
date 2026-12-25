using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GuiFramework::GUISystem</summary>
[GameClass("GuiFramework::GUISystem", Vtable = 0x3077FF0, Size = 0x828)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x828)]
public unsafe struct GUISystem
{
    [FieldOffset(0x0)]
    public GUIMsgReceiver Base;

    /// <summary>Not named yet. Seen: passed as rcx to 1D8ED20; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; passed as rcx to 1D95230; passed as rcx to 1D94FE0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to 1DAD8B0; passed as rcx to 1DAD160; passed as rcx to 1DADCD0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +FFFFFFFFFFFFFFF8 (UInt64); points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 11B190.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>vtable of an embedded GuiFramework::TGUIStringStorage&lt;wchar_t&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint TGUIStringStorage_wchar_t;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x820)]
    public ulong Unk_820;
}
