using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier</summary>
[GameClass("CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier", Vtable = 0x2B71290, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSFD4LocationAnimSkeletonToMdlObjIdxModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
