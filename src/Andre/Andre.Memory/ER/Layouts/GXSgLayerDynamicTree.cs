using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgLayerDynamicTree</summary>
[GameClass("GXSG::GXSgLayerDynamicTree", Vtable = 0x2F28018, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXSgLayerDynamicTree
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public GXSgNumTree GXSgNumTree;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: passed as rcx to 1AEAE00; tested for 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: passed as rdx to 1AEAE00; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    [Source("start of the table that 1AEAC90 fills; 1AEB4D0 frees the table")]
    public nint EntityListsAllocator;

    [FieldOffset(0x80)]
    [Source("1AEAF80 asks 1AEAC90 for 13 lists; 1AEB140 counts up to it")]
    public ulong EntityListCount;

    /// <summary>Lists of the entities in the tree; the address of an entity decides its list.</summary>
    [FieldOffset(0x88)]
    [Source("1AEB3E0 and 1AEB590 pick a list by the address of the entity modulo 13, 20h bytes each")]
    public nint EntityLists;
}
