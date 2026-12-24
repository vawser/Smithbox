using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier</summary>
[GameClass("CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier", Vtable = 0x2C8FC70, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSFD4LocationAnimSkeletonToMdlObjIdxModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    [FieldOffset(0x90)]
    public ulong Unk_90;
}
