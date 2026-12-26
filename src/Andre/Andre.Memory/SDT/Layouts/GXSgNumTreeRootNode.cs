using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgNumTreeRootNode</summary>
[GameClass("GXSG::GXSgNumTreeRootNode", Vtable = 0x32639B8, Size = 0x5E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E0)]
public unsafe struct GXSgNumTreeRootNode
{
    [FieldOffset(0x0)]
    public GXSgNumTreeNode Base;

    [FieldOffset(0x120)]
    public GXSgNumTreeNode* GXSgNumTreeNode;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 132690.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Points to a GXBS::GXFailoverAllocator</summary>
    [FieldOffset(0x5C8)]
    public nint GXFailoverAllocator;

    /// <summary>Not named yet. Seen: compared with 0; address passed as r8 to 1330B0; set to 1.</summary>
    [FieldOffset(0x5D0)]
    public byte Unk_5D0;

    /// <summary>Not named yet. Seen: address passed as rcx to 1E3870; passed as rcx to 123500; passed as rcx to 48E9A0.</summary>
    [FieldOffset(0x5D8)]
    public ulong Unk_5D8;
}
