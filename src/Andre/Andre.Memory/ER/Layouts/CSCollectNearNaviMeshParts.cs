using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCollectNearNaviMeshParts</summary>
[GameClass("CS::CSCollectNearNaviMeshParts", Vtable = 0x2B91008, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSCollectNearNaviMeshParts
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSCollectNearNaviMeshParts Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 650B10.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to the result of 64F6C0; points to an object: reads its +0 (UInt64); passed as r9 to 650B10.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to C2C930.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: used in sub with CS::CSCollectNearNaviMeshParts+120; tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: sub CS::CSCollectNearNaviMeshParts+110; set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;
}
