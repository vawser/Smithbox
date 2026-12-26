using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUIWindowBase</summary>
[GameClass("GuiFramework::GUIWindowBase", Vtable = 0x32738E0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GUIWindowBase
{
    [FieldOffset(0x0)]
    public GUIMsgReceiver Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 18; points to an object: reads its +5A (Int16).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 18; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: copied to GuiFramework::GUILayouter+20; points to an object: reads its +28 (UInt64); points to an object: reads its +30 (UInt64).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 58; points to an object: calls its virtual 48.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and F8FFFFFFh); bits 2 tested; bits 1 tested.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Not named yet. Seen: is an index into a table; compared with a calculation with GuiFramework::GUIWindowBase+58; used in sub with GuiFramework::GUIWindowBase+5C.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: bits 1 tested; and FEh; or 1.</summary>
    [FieldOffset(0x78)]
    public byte Unk_78;
}
