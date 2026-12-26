using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::CSEventListDialogViewModel. Its size isn't known: the struct ends at the last field found. Data of an event list dialog, also used by the Sculptor's Idol menu</summary>
[GameClass("AppMenu::CSEventListDialogViewModel", Vtable = 0x2AF36A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x84)]
public unsafe struct CSEventListDialogViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 123A90.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Number of entries in the list</summary>
    [FieldOffset(0x80)]
    [Source("E1FFE0 counts the entries of 0xC bytes handed over")]
    public int EntryCount;
}
