using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuBookmarksSaveData. Map bookmarks of the player, kept in the save slot</summary>
[GameClass("CS::CSMenuBookmarksSaveData", Vtable = 0x2AC70A0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMenuBookmarksSaveData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of the bookmarks in the save slot, 16 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("8183A0 looks through it for a free place, one with a negative first value")]
    public nint Bookmarks;

    /// <summary>Number of places in Bookmarks</summary>
    [FieldOffset(0x10)]
    [Source("8183A0 adds nothing once as many are in use")]
    public ulong BookmarkCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 818DA0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to the result of 81B550; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Number of bookmarks the player has made</summary>
    [FieldOffset(0x40)]
    [Source("8183A0 compares it with BookmarkCount before it adds a bookmark")]
    public ulong UsedBookmarkCount;

    /// <summary>Number given to the newest bookmark, used to sort them by age</summary>
    [FieldOffset(0x48)]
    [Source("8183A0 adds one and stores it in the new bookmark")]
    public int LastBookmarkOrder;
}
