using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldBlockTalk</summary>
[GameClass("CS::CSWorldBlockTalk", Vtable = 0x2C05980, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSWorldBlockTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The area this map block belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor EAD8D0 stores the area that makes the block")]
    public CSWorldAreaTalkBase* Area;

    /// <summary>Not named yet. Seen: address passed as rcx to 266FC40; address passed as rcx to 26703B0; address passed as rcx to 2670060.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; sub 1.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
