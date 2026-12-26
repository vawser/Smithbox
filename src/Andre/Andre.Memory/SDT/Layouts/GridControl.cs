using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::GridControl. List or grid of entries in a menu: how many there are, which one is selected and how far it is scrolled</summary>
[GameClass("AppMenu::GridControl", Vtable = 0x2AA47E8, Size = 0x6D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6D8)]
public unsafe struct GridControl
{
    [FieldOffset(0x0)]
    public SceneObjModifier Base;

    /// <summary>Function called when another entry is selected; null for none</summary>
    [FieldOffset(0x48)]
    [Source("C5B220 and C5B300 call it with SelectedIndex after a change")]
    public nint SelectionChangedCallback;

    /// <summary>Function that tells whether an entry can be selected; null when all can</summary>
    [FieldOffset(0x88)]
    [Source("C5B8D0 asks it for the entry's number before it moves the cursor there")]
    public nint IsEnabledCallback;

    [FieldOffset(0x90)]
    public SceneObjProxy SceneObjProxy;

    /// <summary>Number of entries in the list</summary>
    [FieldOffset(0xF0)]
    [Source("C59480 and C5ABC0 wrap and limit the entry numbers with it")]
    public int ItemCount;

    /// <summary>Number of the selected entry</summary>
    [FieldOffset(0xF4)]
    [Source("C5ABC0 moves it; C5B220 is called with it after a change")]
    public int SelectedIndex;

    /// <summary>Columns the grid shows</summary>
    [FieldOffset(0xF8)]
    [Source("C59480 divides an entry number by it for the row, the rest is the column")]
    public int ColumnCount;

    /// <summary>Rows the grid shows</summary>
    [FieldOffset(0xFC)]
    [Source("C5ABC0 limits the row with it; compared with 1 for a list on one line (C59480)")]
    public int RowCount;

    /// <summary>First column shown when scrolled sideways</summary>
    [FieldOffset(0x100)]
    [Source("C59480 takes it off the column of an entry")]
    public int FirstColumn;

    [FieldOffset(0x128)]
    public SprjScaleformValue ScaleformValue;

    /// <summary>First row shown when scrolled down</summary>
    [FieldOffset(0x338)]
    [Source("C59480 takes it off the row of an entry; C58F80 sets the scroll arrows by it")]
    public int FirstRow;

    [FieldOffset(0x348)]
    public SceneObjProxy SceneObjProxy_348;

    [FieldOffset(0x3B0)]
    public SceneObjProxy SceneObjProxy_3B0;

    [FieldOffset(0x418)]
    public SceneObjProxy SceneObjProxy_418;

    [FieldOffset(0x480)]
    public SceneObjProxy SceneObjProxy_480;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 8 of AppMenu::GridControl; address passed as rcx to virtual 8 of AppMenu::GridControl; address passed as rcx to C5B720.</summary>
    [FieldOffset(0x4E8)]
    public ulong Unk_4E8;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 8 of AppMenu::GridControl; address passed as rcx to virtual 8 of AppMenu::GridControl; address passed as rcx to C5B720.</summary>
    [FieldOffset(0x548)]
    public ulong Unk_548;

    [FieldOffset(0x5A8)]
    public DLReferenceCountObject* DLReferenceCountObject;

    /// <summary>Function called when the visible range changes; null for none</summary>
    [FieldOffset(0x5E8)]
    [Source("C5C0B0 calls it with the visible and the whole size of the grid")]
    public nint ScrollChangedCallback;

    /// <summary>Function called with a scene object when another entry is selected; null for none</summary>
    [FieldOffset(0x628)]
    [Source("C5B220 and C5B300 call it with the Scaleform object at 160 and SelectedIndex")]
    public nint EntryChangedCallback;

    /// <summary>Function that can refuse a change of the selected entry; null for none</summary>
    [FieldOffset(0x668)]
    [Source("C58F80 asks it after a change and goes back to the old entry (C589A0) when it returns true")]
    public nint RevertCallback;

    /// <summary>Not named yet. Seen: passed as xmm0 to C5A8B0.</summary>
    [FieldOffset(0x6B0)]
    public Vector4 Unk_6B0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6C8)]
    public byte Unk_6C8;

    [FieldOffset(0x6CA)]
    public byte Unk_6CA;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6CB)]
    public byte Unk_6CB;

    [FieldOffset(0x6CC)]
    public byte Unk_6CC;

    /// <summary>Not named yet. Seen: compared with AppMenu::GridControl+F8 ColumnCount; set to AppMenu::GridControl+6D0; set to 0.</summary>
    [FieldOffset(0x6D0)]
    public uint Unk_6D0;

    /// <summary>True when the list goes on at the start after its end</summary>
    [FieldOffset(0x6D4)]
    [Source("C5ABC0 wraps the entry number at ItemCount when it is set")]
    public bool IsLooping;

    /// <summary>True to report the visible range again in the next update</summary>
    [FieldOffset(0x6D5)]
    [Source("set by C5B210; C58F80 then calls the function at 5E8 with the visible range (C5C0B0) and clears it")]
    public bool IsScrollUpdateAsked;
}
