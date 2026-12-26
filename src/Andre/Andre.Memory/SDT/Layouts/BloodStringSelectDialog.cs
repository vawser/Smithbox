using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::BloodStringSelectDialog. List to choose from, opened over another menu window</summary>
[GameClass("AppMenu::BloodStringSelectDialog", Vtable = 0x2AB6B90, Size = 0x12A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12A0)]
public unsafe struct BloodStringSelectDialog
{
    [FieldOffset(0x0)]
    public GenericListSelectDialogT_MenuBloodStringList Base;

    /// <summary>Window the dialog was opened from</summary>
    [FieldOffset(0x1228)]
    [Source("C98650 shows or hides the scene of this window along with its own")]
    public MenuWindow* ParentWindow;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x1230)]
    public ulong Unk_1230;

    /// <summary>First entry of the list</summary>
    [FieldOffset(0x1238)]
    [Source("C98050 fills the vector and hands it to the list; C912F0 frees it")]
    public nint Entries;

    /// <summary>End of the entries</summary>
    [FieldOffset(0x1240)]
    [Source("end of the same vector (C98050)")]
    public nint EntriesEnd;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x1288)]
    public ulong Unk_1288;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; add 170h.</summary>
    [FieldOffset(0x1290)]
    public ulong Unk_1290;

    /// <summary>True when cancelling only sets the result and leaves the closing to someone else</summary>
    [FieldOffset(0x1298)]
    [Source("C97EF0 then sets Result on cancel without closing the window itself")]
    public bool IsOnlyResultSet;
}
