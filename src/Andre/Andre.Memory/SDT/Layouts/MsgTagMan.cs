using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MsgTagManImp. Replaces the tags in the texts of the game, such as &lt;?itemName?&gt;, by names and numbers</summary>
[GameClass("NS_SPRJ::MsgTagManImp", Vtable = 0x2B95B50, Size = 0x6C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C8)]
public unsafe struct MsgTagMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Name of tag 0; the other 22 tags follow, 28 bytes (hex) each: name, text, size, length, sum, function</summary>
    [FieldOffset(0x8)]
    [Source("10AAF80 stores the name of tag 0, bmsg, here; 10AC660 compares the tag in the text with the names of all 23 tags")]
    public nint Tag0Name;

    /// <summary>Text put in place of tag 0</summary>
    [FieldOffset(0x10)]
    [Source("10AAF80 allocates it if Tag0TextCapacity is not 0 and points it to an empty text otherwise; 10AC660 returns it when the tag has no function")]
    public nint Tag0Text;

    /// <summary>Letters that Tag0Text can hold; 0 if it has no memory of its own</summary>
    [FieldOffset(0x18)]
    [Source("10AAF80 stores the length from its table and allocates that many letters; 10AB800 frees Tag0Text only if it is over 0")]
    public int Tag0TextCapacity;

    /// <summary>Number of letters in Tag0Name</summary>
    [FieldOffset(0x20)]
    [Source("10AAF80 counts the letters of the name; 10AC660 compares it first")]
    public ushort Tag0NameLength;

    /// <summary>Sum of the letters in Tag0Name, for a quick comparison</summary>
    [FieldOffset(0x22)]
    [Source("10AAF80 adds up the letters of the name; 10AC660 compares it together with Tag0NameLength")]
    public ushort Tag0NameSum;

    /// <summary>Function that makes the text of tag 0; null to use Tag0Text as it is</summary>
    [FieldOffset(0x28)]
    [Source("10AAF80 stores it from its table; 10AC660 calls it with the number of the tag and what follows the @")]
    public nint Tag0Function;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x5A8)]
    public ulong Unk_5A8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x5C0)]
    public ulong Unk_5C0;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x6C0)]
    [Source("10AAF80 stores what 10AAA20 makes; 10AC560 removes it with 25DD590")]
    public FD4DebugMenuItem* DebugMenu;
}
