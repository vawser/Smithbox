using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldBlockTalk</summary>
[GameClass("CS::CSWorldBlockTalk", Vtable = 0x2CDF010, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSWorldBlockTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The area this map block belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor FE54D0 stores the area that makes the block")]
    public CSWorldAreaTalkBase* Area;

    /// <summary>Not named yet. Seen: address passed as rcx to 27F3D70; address passed as rcx to 27F3C70; address passed as rcx to 27F3710.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to F61390; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; sub 1.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: passed as rcx to FD2E90; passed as rcx to F61390; add 2Ch.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA8)]
    public uint Unk_A8;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
