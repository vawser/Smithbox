using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier</summary>
[GameClass("CS::CSFD4LocationAnimSkeletonToMdlObjIdxModifier", Vtable = 0x2B71290, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSFD4LocationAnimSkeletonToMdlObjIdxModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +4 (UInt32); points to an object: reads its +8 (UInt64); set through B45820 to CS::CSRemoAnimAct+410, by A8D4C0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
