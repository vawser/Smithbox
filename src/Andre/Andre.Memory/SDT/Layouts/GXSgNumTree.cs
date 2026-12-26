using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgNumTree</summary>
[GameClass("GXSG::GXSgNumTree", Vtable = 0x3248AB0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct GXSgNumTree
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("208590 frees RootNode through it")]
    public nint Allocator;

    /// <summary>Top of the tree.</summary>
    [FieldOffset(0x18)]
    [Source("208A50 adds an entity to it; 208590 frees it")]
    public GXSgNumTreeRootNode* RootNode;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
