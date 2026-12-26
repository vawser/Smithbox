using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSCollectNearNaviMeshParts</summary>
[GameClass("NS_SPRJ::CSCollectNearNaviMeshParts", Vtable = 0x2B797C8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSCollectNearNaviMeshParts
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSCollectNearNaviMeshParts Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 101B980.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to the result of 101AA10; points to an object: reads its +0 (UInt64); passed as r9 to 101B980.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 101B2F0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: used in sub with NS_SPRJ::CSCollectNearNaviMeshParts+120; tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::CSCollectNearNaviMeshParts+110; set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;
}
