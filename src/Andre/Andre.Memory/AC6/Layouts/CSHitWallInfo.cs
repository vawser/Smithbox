using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHitWallInfo</summary>
[GameClass("CS::CSHitWallInfo", Vtable = 0x3823990, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSHitWallInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 8E08D0 virtual CS::CSHitWallInfo[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 8E0910 virtual CS::CSHitWallInfo[20].</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;
}
