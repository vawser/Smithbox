using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationBodyScaleModifier. Changes a pose by the body scale of a character</summary>
[GameClass("CS::CSFD4LocationBodyScaleModifier", Vtable = 0x2C8FD20, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSFD4LocationBodyScaleModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt16); points to an object: reads its +8 (UInt64); set to argument rdx.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: passed as rcx to CADE60; passed as rcx to CADC60; set to argument r8.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: passed as rdx to CADC60; set to argument r9; set through C83820 to CS::CSRemoAnimAct+790 (CS::CSRemoAnimAct+790*), by BB1780 virtual CS::CSRemoAnimAct[40].</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Working copy of the pose, one entry per bone.</summary>
    [FieldOffset(0x80)]
    [Source("C83820 sets it to 0, then to the memory it asks an allocator for")]
    public nint BoneTransforms;
}
