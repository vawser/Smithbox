using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier</summary>
[GameClass("CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier", Vtable = 0x2C8FC70, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSFD4LocationAnimSkeletonToMdlObjIdxModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +4 (UInt32); points to an object: reads its +8 (UInt64); set to argument r9.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt8); add 4; tested for 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
