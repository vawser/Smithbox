using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgLayerDynamicTree</summary>
[GameClass("GXSG::GXSgLayerDynamicTree", Vtable = 0x3248AC8, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXSgLayerDynamicTree
{
    [FieldOffset(0x0)]
    public GXSgObject Base;

    /// <summary>Tree that sorts the entities by place.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 2087A0 sets up an object with the vtable of this class")]
    public GXSgNumTree Tree;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: passed as rcx to 209680; tested for 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: passed as rdx to 209680; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    [Source("start of the table that 208930 frees")]
    public nint EntityListsAllocator;

    [FieldOffset(0x80)]
    [Source("208930 counts up to it when it empties the lists")]
    public ulong EntityListCount;

    /// <summary>Lists of the entities in the tree; the address of an entity decides its list.</summary>
    [FieldOffset(0x88)]
    [Source("208A50 and 208B70 pick a list by the address of the entity modulo 13, 20h bytes each")]
    public nint EntityLists;
}
