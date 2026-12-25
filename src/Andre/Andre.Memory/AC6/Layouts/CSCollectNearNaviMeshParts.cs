using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCollectNearNaviMeshParts</summary>
[GameClass("CS::CSCollectNearNaviMeshParts", Vtable = 0x3AB51B8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSCollectNearNaviMeshParts
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSCollectNearNaviMeshParts Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B61760.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to the result of B5FDC0; points to an object: reads its +0 (UInt64); passed as r9 to B61760.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 14221F0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: used in sub with CS::CSCollectNearNaviMeshParts+120; tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: sub CS::CSCollectNearNaviMeshParts+110; set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;
}
