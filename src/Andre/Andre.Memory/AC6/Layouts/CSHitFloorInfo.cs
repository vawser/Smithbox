using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHitFloorInfo</summary>
[GameClass("CS::CSHitFloorInfo", Vtable = 0x3823780, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSHitFloorInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 8E00E0 virtual CS::CSHitFloorInfo[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 8E0130 virtual CS::CSHitFloorInfo[20].</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;
}
